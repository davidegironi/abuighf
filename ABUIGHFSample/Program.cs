using AB.Logger;
using AB.UI.GHF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AB.UIGHFSample
{
    static class Program
    {
        public static ABUIGHFApplication uighfApplication = new ABUIGHFApplication(
            new ABUIGHFApplication.ABUIGHFApplicationConfig
            {
                licenseLevel = ABUIGHFApplication.ABUIGHFApplicationConfig.LicenseLevel.Block,
                permissionsLevel = ABUIGHFApplication.ABUIGHFApplicationConfig.PermissionsLevel.Disabled,
                permissionsConnectionString = ConfigurationManager.AppSettings["permissionsConnectionString"],
                isSettingsEnabled = true,
                settingsConnectionString = ConfigurationManager.AppSettings["settingsConnectionString"],
                isConcurrecyHelperEnabled = true,
                defaultConcurrecyHelperEnabled = false,
                defaultConcurrecyHelperIsBlocking = false,
                concurrecyHelperConnectionString = ConfigurationManager.AppSettings["concurrencyHelperConnectionString"],
                defaultConsistencyCheckOnSave = false,
                userLoginPath = ConfigurationManager.AppSettings["userLoginPath"],
                userLoginArgs = ConfigurationManager.AppSettings.AllKeys.Where(key => key.StartsWith("userLoginArgs")).Select(key => ConfigurationManager.AppSettings[key]).ToArray(),
                entryFormType = typeof(FormMain),
                entryFormParameters = null,
                displaySplashScreen = true,
                isEditingBlockEnabled = true,
                isStackTracerEnabled = true,
                isStackTracerSenderEnabled = true,
                stackTracerSenderMail = "support@aviobrain.com",
                stackTracerSenderURI = "http://aviobrain.com/services/stacktracer/stacktracerservice.php",
                stackTracerSenderSignSeed = "cxWsjHqu79N8",
                stackTracerSenderFrom = ConfigurationManager.AppSettings["stacktracerSenderFrom"],
                appWeblink = "http://www.aviobrain.com",
                languageFolder = "lang",
                language = ConfigurationManager.AppSettings["language"],
                aboutLogo = new Bitmap(System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("AB.UIGHFSample.about_logoimg.png")),
                splashScreenLogo = new Bitmap(System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("AB.UIGHFSample.splashscreen_logo.png")),
                isLoggerEventsEnabled = true,
                loggerEventsConnectionString = ConfigurationManager.AppSettings["loggerEventsConnectionString"],
                loggerEventsExpirationDays = ABLoggerEvents.DefaultExpirationDays,
                isLoggerSQLEnabled = true,
                loggerSQLConnectionString = ConfigurationManager.AppSettings["loggerSQLConnectionString"],
                loggerSQLExpirationDays = ABLoggerSQL.DefaultExpirationDays,
                loggerSQLRecordsExpiresOnRemove = true

            });
        public static IList<AB.Permissions.ABPermissionsClient.PermissionsSchema.Permission> GetPermissionsSchema()
        {
            return new ABUIGHFFormPermissionsSchemaBuilder().BuildAndGetPermissionsSchema();
        }
        public static IList<AB.Settings.ABSettingsClient.SettingsSchema.Setting> GetSettingsSchema()
        {
            return new ABUIGHFFormSettingsSchemaBuilder().BuildAndGetSettingsSchema();
        }

        // Defines native methods for command out
        [DllImport("kernel32.dll")]
        static extern bool AttachConsole(int dwProcessId);
        private const int ATTACH_PARENT_PROCESS = -1;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {//attach the console
            if (args.Length > 0)
            {
                AttachConsole(ATTACH_PARENT_PROCESS);

                bool defaultlanguagerebuild = false;
                bool languagerebuild = false;

                if (args[0] == "-l")
                    languagerebuild = true;
                else if (args[0] == "-r")
                    defaultlanguagerebuild = true;

                Console.WriteLine();

                if (defaultlanguagerebuild)
                {
                    //rebuilt the default language
                    Console.WriteLine("Rebuilding the default language file \"" + ABUIGHFLanguageHelper.DefaultLanguageFilename + "\"...");
                    if (ABUIGHFLanguageHelper.RebuiltDefaultLanguage(ABUIGHFLanguageHelper.DefaultLanguageFilename))
                        Console.WriteLine("File successfully rebuilt.");
                    else
                        Console.WriteLine("Rebuild ends with errors.");
                }
                else if (languagerebuild)
                {
                    //rebuilt the loaded language
                    string[] messages = new string[] { };
                    Console.WriteLine("Rebuilt the language file \"" + Program.uighfApplication.LanguageFilename + "\"...");
                    if (ABUIGHFLanguageHelper.RebuiltLanguage(Program.uighfApplication.LanguageFilename, false, ref messages))
                    {
                        foreach (string message in messages)
                            Console.WriteLine("  " + message);
                        Console.WriteLine("File successfully rebuilt.");
                    }
                    else
                    {
                        Console.WriteLine("Rebuild ends with errors.");
                    }
                }

                Console.WriteLine();
                SendKeys.SendWait("{ENTER}");
                Application.Exit();
            }
            else
            {
                //show main form
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                ABUIGHFApplication.Run(Program.uighfApplication);
            }
        }
    }
}
