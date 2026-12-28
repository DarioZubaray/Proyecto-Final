using System;
using System.Configuration;
using System.IO;
using System.Text;
using Microsoft.Data.SqlClient;

using DAL;
using MPP.Interfaces;

namespace MPP
{
    public class BackupMPP : IBackupMPP
    {
        #region Propiedades
        private readonly string _connectionString;
        private readonly string _databaseName;
        #endregion

        #region Constructor
        public BackupMPP() : this(null)
        {
        }

        public BackupMPP(string connectionString)
        {
            if (connectionString == null)
            {
                connectionString = ConfigurationManager
                    .ConnectionStrings["cadenaConexion"].ConnectionString;
            }

            _connectionString = connectionString;
            _databaseName = new SqlConnectionStringBuilder(connectionString).InitialCatalog;
        }
        #endregion

        #region Métodos Públicos
        public bool CreateBackup(string filePath)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(
                    $"BACKUP DATABASE [{_databaseName}] TO DISK = @filePath WITH INIT, FORMAT", connection))
                {
                    command.Parameters.AddWithValue("@filePath", filePath);
                    command.CommandTimeout = 300;
                    command.ExecuteNonQuery();
                    return true;
                }
            }
        }

        public bool RestoreBackup(string filePath)
        {
            using (var masterConnection = new SqlConnection(GetMasterConnectionString()))
            {
                masterConnection.Open();

                // Si la base no existe (arranque de primera instalacion),
                // RESTORE la crea; el SINGLE_USER solo aplica si ya existe.
                bool databaseExists;
                using (var command = new SqlCommand(
                    "SELECT CASE WHEN DB_ID(@db) IS NULL THEN 0 ELSE 1 END",
                    masterConnection))
                {
                    command.Parameters.AddWithValue("@db", _databaseName);
                    databaseExists = Convert.ToInt32(command.ExecuteScalar()) == 1;
                }

                if (databaseExists)
                {
                    using (var command = new SqlCommand(
                        $"ALTER DATABASE [{_databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE", masterConnection))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                try
                {
                    // MOVE: el respaldo conserva las rutas fisicas originales;
                    // si se restaura con otro nombre (o la origen sigue viva),
                    // hay que reubicar los archivos bajo el nombre destino.
                    string moveClauses = BuildRestoreMoveClauses(
                        masterConnection, filePath);

                    using (var command = new SqlCommand(
                        $"RESTORE DATABASE [{_databaseName}] FROM DISK = @filePath " +
                        $"WITH REPLACE{moveClauses}", masterConnection))
                    {
                        command.Parameters.AddWithValue("@filePath", filePath);
                        command.CommandTimeout = 300;
                        command.ExecuteNonQuery();
                    }
                }
                finally
                {
                    if (databaseExists)
                    {
                        using (var command = new SqlCommand(
                            $"ALTER DATABASE [{_databaseName}] SET MULTI_USER", masterConnection))
                        {
                            command.ExecuteNonQuery();
                        }
                    }
                }

                return true;
            }
        }

        public bool RestoreFromScript(string scriptPath)
        {
            var runner = new SqlScriptRunner(_connectionString);
            runner.EnsureDatabase();
            runner.RunFile(scriptPath);
            return true;
        }

        public string GetDefaultBackupDirectory()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(
                    "SELECT COALESCE(CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS NVARCHAR(512)), " +
                    "CAST(SERVERPROPERTY('BackupDirectory') AS NVARCHAR(512)))", connection))
                {
                    string directory = command.ExecuteScalar() as string;

                    if (string.IsNullOrWhiteSpace(directory))
                    {
                        return ".";
                    }

                    return directory.TrimEnd('\\');
                }
            }
        }
        #endregion

        #region Métodos Privados
        /// <summary>
        /// Armas las cláusulas ", MOVE 'logica' TO 'ruta'" a partir de los
        /// archivos lógicos del respaldo, reubicándolos en el directorio de
        /// datos por defecto con el nombre de la base destino.
        /// </summary>
        private string BuildRestoreMoveClauses(SqlConnection connection, string filePath)
        {
            var builder = new StringBuilder();
            string dataDirectory = GetDefaultDataDirectory(connection);

            int dataCount = 0;
            int logCount = 0;

            using (var command = new SqlCommand(
                "RESTORE FILELISTONLY FROM DISK = @filePath", connection))
            {
                command.Parameters.AddWithValue("@filePath", filePath);
                command.CommandTimeout = 300;

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string logicalName = reader.GetString(0);
                        string physicalName = reader.GetString(1);
                        string fileType = reader.GetString(2);

                        string extension = Path.GetExtension(physicalName);
                        string targetName;

                        if (string.Equals(fileType, "L", StringComparison.OrdinalIgnoreCase))
                        {
                            logCount++;
                            targetName = logCount == 1
                                ? _databaseName + "_log" + extension
                                : $"{_databaseName}_log_{logCount}{extension}";
                        }
                        else
                        {
                            dataCount++;
                            targetName = dataCount == 1
                                ? _databaseName + extension
                                : $"{_databaseName}_{dataCount}{extension}";
                        }

                        string targetPath = Path.Combine(dataDirectory, targetName);

                        builder.Append(", MOVE '")
                            .Append(logicalName.Replace("'", "''"))
                            .Append("' TO '")
                            .Append(targetPath.Replace("'", "''"))
                            .Append("'");
                    }
                }
            }

            return builder.ToString();
        }

        private static string GetDefaultDataDirectory(SqlConnection connection)
        {
            using (var command = new SqlCommand(
                "SELECT COALESCE(CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS NVARCHAR(512)), " +
                "(SELECT LEFT(physical_name, LEN(physical_name) - CHARINDEX('\\', REVERSE(physical_name))) " +
                "FROM sys.master_files WHERE database_id = 1 AND file_id = 1))",
                connection))
            {
                string directory = command.ExecuteScalar() as string;

                if (string.IsNullOrWhiteSpace(directory))
                {
                    throw new InvalidOperationException(
                        "No se pudo determinar el directorio de datos de SQL Server.");
                }

                return directory.TrimEnd('\\');
            }
        }
        private string GetMasterConnectionString()
        {
            var builder = new SqlConnectionStringBuilder(_connectionString)
            {
                InitialCatalog = "master"
            };

            return builder.ConnectionString;
        }
        #endregion
    }
}
