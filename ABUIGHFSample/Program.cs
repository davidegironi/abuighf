using System;
using System.Linq;
using System.Collections.Generic;
using System.Configuration;
using System.Windows.Forms;
using AB.UI.GHF;
using System.Drawing;

namespace AB.UIGHFSample
{
    static class Program
    {
        public static ABUIGHFApplication uighfApplication = new ABUIGHFApplication(
            new ABUIGHFApplication.ABUIGHFApplicationConfig
            {
                licenseLevel = ABUIGHFApplication.ABUIGHFApplicationConfig.LicenseLevel.Block,
                permissionsLevel = ABUIGHFApplication.ABUIGHFApplicationConfig.PermissionsLevel.FormTab,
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
                isStackTracerEnabled = true,
                isStackTracerSenderEnabled = true,
                stackTracerSenderMail =  "support@aviobrain.com",
                stackTracerSenderURI = "http://aviobrain.com/services/stacktracer/stacktracerservice.php",
                stackTracerSenderSignSeed = "cxWsjHqu79N8",
                stackTracerSenderFrom = ConfigurationManager.AppSettings["stacktracerSenderFrom"],
                appWeblink = "http://www.aviobrain.com",
                aboutLogo = new Bitmap(System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("AB.UIGHFSample.about_logoimg.png")),
                splashScreenLogo = new Bitmap(System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("AB.UIGHFSample.splashscreen_logo.png")),
                isLoggerEventsEnabled = true,
                loggerEventsConnectionString = ConfigurationManager.AppSettings["loggerEventsConnectionString"],
                isLoggerSQLEnabled = true,
                loggerSQLConnectionString = ConfigurationManager.AppSettings["loggerSQLConnectionString"],
                loggerExpirationDate = DateTime.Now.AddMonths(6)
            });
        public static IList<AB.Permissions.ABPermissionsClient.PermissionsSchema.Permission> GetPermissionsSchema()
        {
            return new ABUIGHFFormPermissionsSchemaBuilder().BuildAndGetPermissionsSchema();
        }
        public static IList<AB.Settings.ABSettingsClient.SettingsSchema.Setting> GetSettingsSchema()
        {
            return new ABUIGHFFormSettingsSchemaBuilder().BuildAndGetSettingsSchema();
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ABUIGHFApplication.Run(Program.uighfApplication);
        }
    }
}
