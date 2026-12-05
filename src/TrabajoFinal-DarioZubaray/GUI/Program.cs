using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

using BE.Properties;
using BLL.Helpers;
using DAL;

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
            /// <summary>Servidor caido, base inexistente o fallo al instalar.</summary>
            Unavailable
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

            while (true)
            {
                Form startupForm = RunStartupWithSplash();

                if (startupForm != null)
                {
                    Application.Run(startupForm);
                    return ExitOk;
                }

                // Verificacion fallida (servidor caido, instancia inexistente,
                // base inexistente o fallo al instalar el esquema).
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
        /// verificacion fallo.
        /// </summary>
        private static Form RunStartupWithSplash()
        {
            Form startupForm = null;
            DateTime startedAt = DateTime.MinValue;

            using (var splash = new SplashForm())
            {
                splash.Shown += async (sender, e) =>
                {
                    startedAt = DateTime.Now;

                    try
                    {
                        ProbeOutcome outcome =
                            await Task.Run(() => ProbeDatabase(splash));

                        // Se construye en el hilo de UI: los constructores
                        // tocan controles e inician verificaciones async.
                        switch (outcome)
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
                if (!new AccessDAL().TestConnection())
                {
                    return ProbeOutcome.Unavailable;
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
                // Conexion caida, instancia inexistente, base inexistente
                // o fallo al instalar el esquema: se trata como DB-001.
                return ProbeOutcome.Unavailable;
            }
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
