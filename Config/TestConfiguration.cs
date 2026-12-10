using System;

namespace TMM_AutomationTests.Config
{
    public static class TestConfiguration
    {
        /// <summary>
        /// TankMaster Administrator application path
        /// </summary>
        public static string TankMasterAdminPath => 
            GetConfigValue("TANKMASTER_ADMIN_PATH", 
                @"C:\Rosemount\TankMaster\Server\StmAdministrator.exe");

        /// <summary>
        /// OPC UA Connector application path
        /// </summary>
        public static string OpcUaConnectorPath => 
            GetConfigValue("OPC_UA_CONNECTOR_PATH", 
                @"C:\Program Files\Rosemount\OPCUAConnector\OPCUAConnectorTrayApplication\OpcUaConnector.SysTrayApplication.exe");

        /// <summary>
        /// Default wait timeout in milliseconds
        /// </summary>
        public static int DefaultTimeout => 
            GetConfigIntValue("DEFAULT_TIMEOUT", 10000);

        /// <summary>
        /// Screenshot directory
        /// </summary>
        public static string ScreenshotDirectory => 
            GetConfigValue("SCREENSHOT_DIR", "Screenshots");

        /// <summary>
        /// Test report directory
        /// </summary>
        public static string ReportDirectory => 
            GetConfigValue("REPORT_DIR", "Reports");

        /// <summary>
        /// Enable detailed logging
        /// </summary>
        public static bool EnableDetailedLogging => 
            GetConfigBoolValue("ENABLE_LOGGING", true);

        /// <summary>
        /// Run headless (not applicable for desktop apps, but good for config)
        /// </summary>
        public static bool HighlightElements => 
            GetConfigBoolValue("HIGHLIGHT_ELEMENTS", false);

        /// <summary>
        /// Get string configuration value
        /// </summary>
        private static string GetConfigValue(string key, string defaultValue)
        {
            var value = Environment.GetEnvironmentVariable(key);
            return !string.IsNullOrEmpty(value) ? value : defaultValue;
        }

        /// <summary>
        /// Get integer configuration value
        /// </summary>
        private static int GetConfigIntValue(string key, int defaultValue)
        {
            var value = Environment.GetEnvironmentVariable(key);
            return int.TryParse(value, out var result) ? result : defaultValue;
        }

        /// <summary>
        /// Get boolean configuration value
        /// </summary>
        private static bool GetConfigBoolValue(string key, bool defaultValue)
        {
            var value = Environment.GetEnvironmentVariable(key);
            return bool.TryParse(value, out var result) ? result : defaultValue;
        }

        /// <summary>
        /// Ensure directories exist
        /// </summary>
        public static void EnsureDirectoriesExist()
        {
            Directory.CreateDirectory(ScreenshotDirectory);
            Directory.CreateDirectory(ReportDirectory);
        }
    }
}
