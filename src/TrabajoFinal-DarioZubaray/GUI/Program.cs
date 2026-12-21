using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

using BE.Properties;
using BLL.Helpers;
using DAL;
using Microsoft.Data.SqlClient;

namespace TrabajoFinal_DarioZubaray
{
    static class Program
    {
        private const int ExitOk = 0;
        private const int ExitUsage = 1;
        private const int ExitConnectionFailed = 2;
        private const int ExitBootstrapFailed = 3;

        private enum ProbeOutcome
        {
            /// <summary>Hay usuarios registrados: LoginForm.</summary>
            Ready,
            /// <summary>Solo existe el admin por defecto: RegisterForm.</summary>
            NeedRegister,
            /// <summary>Servidor caido o fallo al instalar el esquema.</summary>
            Unavailable,
            /// <summary>El servidor responde pero la base configurada no existe.</summary>
            DatabaseMissing
        }

        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            if (args != null && args.Length > 0)
            {
                return RunCommandLine(args);
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            CultureHelperBLL.SetCulture(AppPreferencesBLL.LastLanguage);

            bool missingDatabasePrompted = false;

            while (true)
            {
                ProbeOutcome outcome;
                Form startupForm = RunStartupWithSplash(out outcome);

                if (startupForm != null)
                {
                    Application.Run(startupForm);
                    return ExitOk;
                }

                // Base inexistente: se ofrece crearla desde los scripts o
                // restaurarla desde un respaldo .bak, sin salir del arranque.
                if (outcome == ProbeOutcome.DatabaseMissing && !missingDatabasePrompted)
                {
                    missingDatabasePrompted = true;

                    if (HandleMissingDatabase())
                    {
                        // Se creo o restauro: se vuelve a sondear con splash
                        // hasta llegar a Login/Register.
                        continue;
                    }
                }

                // Verificacion fallida (servidor caido, instancia inexistente
                // o fallo al instalar el esquema).
                string dbError = string.Format(
                    Resources.Auth_DbUnavailable,
                    ErrorCodesBLL.Database.Unavailable);

                DialogResult decision = MessageBox.Show(
                    string.Format(
                        Resources.Auth_DbUnavailableConfigure,
                        ErrorCodesBLL.Database.Unavailable),
                    Resources.Main_Title,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Error);

                if (decision != DialogResult.Yes)
                {
                    return ExitConnectionFailed;
                }

                using (var configForm = new ConnectionConfigForm())
                {
                    configForm.SetInitialMessage(dbError);

                    if (configForm.ShowDialog() != DialogResult.OK)
                    {
                        return ExitConnectionFailed;
                    }
                }

                // La cadena cambio: se descartan las instancias cacheadas
                // para que la proxima sonda lea la configuracion vigente.
                ServiceLocatorBLL.Reset();
            }
        }

        /// <summary>
        /// Muestra el splash y verifica la base de datos en segundo plano,
        /// con el bucle de mensajes activo (la barra de progreso anima).
        /// Devuelve la primera pantalla (Login/Register) o null si la
        /// verificacion fallo; en outcome informa el resultado de la sonda.
        /// </summary>
        private static Form RunStartupWithSplash(out ProbeOutcome outcome)
        {
            ProbeOutcome probed = ProbeOutcome.Unavailable;
            Form startupForm = null;
            DateTime startedAt = DateTime.MinValue;

            using (var splash = new SplashForm())
            {
                splash.Shown += async (sender, e) =>
                {
                    startedAt = DateTime.Now;

                    try
                    {
                        ProbeOutcome result =
                            await Task.Run(() => ProbeDatabase(splash));

                        probed = result;

                        // Se construye en el hilo de UI: los constructores
                        // tocan controles e inician verificaciones async.
                        switch (result)
                        {
                            case ProbeOutcome.Ready:
                                startupForm = new LoginForm();
                                break;
                            case ProbeOutcome.NeedRegister:
                                startupForm = new RegisterForm();
                                break;
                            default:
                                startupForm = null;
                                break;
                        }
                    }
                    catch
                    {
                        probed = ProbeOutcome.Unavailable;
                        startupForm = null;
                    }
                    finally
                    {
                        await EnsureMinimumSplashTimeAsync(startedAt);
                        splash.RequestClose();
                    }
                };

                Application.Run(splash);
            }

            outcome = probed;
            return startupForm;
        }

        /// <summary>
        /// Sonda de arranque (corre en un hilo de fondo): conexion,
        /// esquema (instala los scripts si falta) y usuarios registrados.
        /// </summary>
        private static ProbeOutcome ProbeDatabase(SplashForm splash)
        {
            try
            {
                // AccessDAL relea la configuracion en cada intento.
                // Open() lanza SqlException si la base no existe o el
                // servidor no responde: se trata como "sin conexion".
                bool connected;
                try
                {
                    connected = new AccessDAL().TestConnection();
                }
                catch
                {
                    connected = false;
                }

                if (!connected)
                {
                    // Servidor responde pero la base no existe: caso
                    // tipico de primera instalacion (dialogo de creacion).
                    return IsDatabaseMissing()
                        ? ProbeOutcome.DatabaseMissing
                        : ProbeOutcome.Unavailable;
                }

                int tables = new AccessDAL().ReadScalar(
                    "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES " +
                    "WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_SCHEMA = 'dbo'");

                if (tables == 0 || IsSchemaOutdated())
                {
                    splash.SetStatus(Resources.Db_InstallingSchema);

                    string sqlDir = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory, "sql");

                    new SqlScriptRunner().RunDirectory(sqlDir);
                }

                return ServiceLocatorBLL.CreateUserBLL().HasRegisteredUsers()
                    ? ProbeOutcome.Ready
                    : ProbeOutcome.NeedRegister;
            }
            catch
            {
                // Conexion caida, instancia inexistente o fallo al
                // instalar el esquema: se trata como DB-001.
                return ProbeOutcome.Unavailable;
            }
        }

        /// <summary>
        /// Detecta el caso "servidor responde pero la base configurada
        /// no existe". Si el servidor esta caido o la configuracion esta
        /// vacia devuelve false (no es creacion, es DB-001).
        /// </summary>
        private static bool IsDatabaseMissing()
        {
            try
            {
                string server;
                string database;
                ConnectionConfigDAL.GetCurrent(out server, out database);

                if (string.IsNullOrWhiteSpace(server) ||
                    string.IsNullOrWhiteSpace(database))
                {
                    return false;
                }

                var builder = new SqlConnectionStringBuilder(
                    ConnectionConfigDAL.Build(server, "master"))
                {
                    ConnectTimeout = 4
                };

                using (var connection = new SqlConnection(builder.ConnectionString))
                {
                    connection.Open();

                    using (var command = new SqlCommand(
                        "SELECT CASE WHEN DB_ID(@db) IS NULL THEN 1 ELSE 0 END",
                        connection))
                    {
                        command.Parameters.AddWithValue("@db", database);
                        return Convert.ToInt32(command.ExecuteScalar()) == 1;
                    }
                }
            }
            catch
            {
                // Servidor caido o sin permisos: no es "base inexistente".
                return false;
            }
        }

        private enum MissingDatabaseAction
        {
            Create,
            Restore,
            Cancel
        }

        /// <summary>
        /// Ofrece crear la base desde los scripts o restaurarla desde un
        /// respaldo .bak. Devuelve true si se ejecuto una accion que puede
        /// dejar la base disponible (se reintenta el arranque); false si
        /// el usuario cancelo (sigue el flujo DB-001 de reconfiguracion).
        /// </summary>
        private static bool HandleMissingDatabase()
        {
            string server;
            string database;
            ConnectionConfigDAL.GetCurrent(out server, out database);

            MissingDatabaseAction action =
                ShowMissingDatabaseDialog(server, database);

            if (action == MissingDatabaseAction.Create)
            {
                try
                {
                    Cursor.Current = Cursors.WaitCursor;

                    string sqlDir = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory, "sql");

                    new SqlScriptRunner().RunDirectory(sqlDir);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ErrorFormatter.WithCode(
                            string.Format(Resources.Db_CreateFailed, ex.Message),
                            ErrorCodesBLL.Database.Unavailable),
                        Resources.Main_Title,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return false;
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }

            if (action == MissingDatabaseAction.Restore)
            {
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Title = Resources.Db_RestoreSelectFile;
                    dialog.Filter = Resources.Db_RestoreFilter;

                    if (dialog.ShowDialog() != DialogResult.OK)
                    {
                        return false;
                    }

                    try
                    {
                        Cursor.Current = Cursors.WaitCursor;
                        ServiceLocatorBLL.CreateBackupBLL()
                            .RestoreBackup(dialog.FileName);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            ErrorFormatter.WithCode(
                                string.Format(Resources.Db_RestoreFailed, ex.Message),
                                ErrorCodesBLL.Database.Unavailable),
                            Resources.Main_Title,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return false;
                    }
                    finally
                    {
                        Cursor.Current = Cursors.Default;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Dialogo "La base X no existe en Y" con las tres acciones:
        /// crear desde scripts, restaurar desde .bak o cancelar.
        /// </summary>
        private static MissingDatabaseAction ShowMissingDatabaseDialog(
            string server, string database)
        {
            var createButton = new TaskDialogButton(Resources.Db_ButtonCreate);
            var restoreButton = new TaskDialogButton(Resources.Db_ButtonRestore);
            var cancelButton = new TaskDialogButton(Resources.Db_ButtonCancel);

            var page = new TaskDialogPage
            {
                Caption = Resources.Main_Title,
                Heading = Resources.Db_MissingHeading,
                Text = string.Format(Resources.Db_MissingText, database, server),
                AllowCancel = true,
                SizeToContent = true
            };

            page.Buttons.Add(createButton);
            page.Buttons.Add(restoreButton);
            page.Buttons.Add(cancelButton);

            TaskDialogButton result = TaskDialog.ShowDialog(page);

            if (result == createButton)
            {
                return MissingDatabaseAction.Create;
            }

            if (result == restoreButton)
            {
                return MissingDatabaseAction.Restore;
            }

            return MissingDatabaseAction.Cancel;
        }

        /// <summary>
        /// Detecta bases creadas con un esquema anterior al actual
        /// (columnas que el script 01 garantiza). El 01 es idempotente
        /// y al correrlo se agregan las columnas faltantes y se
        /// recalcula el DVH; una vez aplicado, no vuelve a ejecutarse.
        /// </summary>
        private static bool IsSchemaOutdated()
        {
            int outdated = new AccessDAL().ReadScalar(
                "SELECT CASE " +
                "WHEN COL_LENGTH('dbo.users', 'is_blocked') IS NULL THEN 1 " +
                "WHEN COL_LENGTH('dbo.users', 'dvh') IS NULL THEN 1 " +
                "WHEN COL_LENGTH('dbo.evaluations', 'dvh') IS NULL THEN 1 " +
                "WHEN COL_LENGTH('dbo.grades', 'dvh') IS NULL THEN 1 " +
                "ELSE 0 END");

            return outdated == 1;
        }

        private static async Task EnsureMinimumSplashTimeAsync(DateTime startedAt)
        {
            const int MinimumSplashMilliseconds = 700;
            int elapsed = (int)(DateTime.Now - startedAt).TotalMilliseconds;

            if (elapsed < MinimumSplashMilliseconds)
            {
                await Task.Delay(MinimumSplashMilliseconds - elapsed);
            }
        }

        #region Modo consola (instalador)
        private static int RunCommandLine(string[] args)
        {
            string command = args[0];

            if (string.Equals(command, "--test-connection", StringComparison.OrdinalIgnoreCase))
            {
                return CliTestConnection();
            }

            if (string.Equals(command, "--bootstrap", StringComparison.OrdinalIgnoreCase))
            {
                return CliBootstrap(GetOption(args, "--sql-dir"));
            }

            CliLog("Argumento desconocido: " + command);
            return ExitUsage;
        }

        private static string GetOption(string[] args, string name)
        {
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    return args[i + 1];
                }
            }

            return null;
        }

        private static int CliTestConnection()
        {
            try
            {
                bool ok = new AccessDAL().TestConnection();
                CliLog("--test-connection: " + (ok ? "OK" : "FAIL"));
                return ok ? ExitOk : ExitConnectionFailed;
            }
            catch (Exception ex)
            {
                CliLog("--test-connection: FAIL - " + ex.Message);
                return ExitConnectionFailed;
            }
        }

        private static int CliBootstrap(string sqlDir)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sqlDir))
                {
                    sqlDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sql");
                }

                var runner = new SqlScriptRunner();
                runner.RunDirectory(sqlDir, message => CliLog("--bootstrap: " + message));
                return ExitOk;
            }
            catch (Exception ex)
            {
                CliLog("--bootstrap: FAIL - " + ex.Message);
                return ExitBootstrapFailed;
            }
        }

        private static void CliLog(string message)
        {
            try
            {
                string path = Path.Combine(
                    Path.GetTempPath(),
                    "TrabajoFinal-DarioZubaray_bootstrap.log");

                File.AppendAllText(path,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " +
                    message + Environment.NewLine);
            }
            catch
            {
            }
        }
        #endregion

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            ShowUnhandledError(e.Exception);
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ShowUnhandledError(e.ExceptionObject as Exception);
        }

        private static void ShowUnhandledError(Exception exception)
        {
            string message = ErrorFormatter.WithCode(
                Resources.Global_UnhandledError,
                ErrorCodesBLL.General.Unhandled);

            MessageBox.Show(message,
                Resources.Main_Title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
