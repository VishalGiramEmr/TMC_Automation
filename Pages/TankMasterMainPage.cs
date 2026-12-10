using FlaUI.Core.AutomationElements;
using TMM_AutomationTests.Core;
using TMM_AutomationTests.Utils;

namespace TMM_AutomationTests.Pages
{
    public class TankMasterMainPage : BasePage
    {
        // Element Locators
        private const string ApplicationsHeaderXPath = "//*[@Name='TankMaster Applications']";
        private const string TankServerCheckboxXPath = "//CheckBox[@Name='Tank Server']";
        private const string BatchServerCheckboxXPath = "//CheckBox[@Name='Batch Server']";
        private const string EventLogXPath = "//*[@Name='Event log:']";
        private const string ProcessesButtonXPath = "//Button[@Name='Processes...']";
        private const string StopTMButtonXPath = "//Button[@Name='Stop TM']";
        private const string RestartTMButtonXPath = "//Button[@Name='Restart TM']";
        private const string BackupRestoreButtonXPath = "//Button[@Name='Backup/Restore...']";
        private const string LogOnButtonXPath = "//Button[@Name='Log on...']";
        private const string LogOffButtonXPath = "//Button[@Name='Log off']";
        private const string CloseButtonXPath = "//Button[@Name='Close']";
        private const string MoreOptionsButtonXPath = "//Button[@Name='More Options >>']";

        public TankMasterMainPage(AutomationElement window) : base(window)
        {
        }

        /// <summary>
        /// Check if main page is loaded
        /// </summary>
        public bool IsPageLoaded()
        {
            try
            {
                return ElementHelper.ElementExists(Window, ApplicationsHeaderXPath);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Get Tank Server checkbox
        /// </summary>
        public AutomationElement GetTankServerCheckbox()
        {
            return FindByXPath(TankServerCheckboxXPath);
        }

        /// <summary>
        /// Check if Tank Server is checked
        /// </summary>
        public bool IsTankServerChecked()
        {
            var checkbox = GetTankServerCheckbox();
            return checkbox.AsCheckBox().IsChecked ?? false;
        }

        /// <summary>
        /// Click Tank Server checkbox
        /// </summary>
        public void ClickTankServerCheckbox()
        {
            Click(GetTankServerCheckbox());
        }

        /// <summary>
        /// Get Batch Server checkbox
        /// </summary>
        public AutomationElement GetBatchServerCheckbox()
        {
            return FindByXPath(BatchServerCheckboxXPath);
        }

        /// <summary>
        /// Check if Batch Server is checked
        /// </summary>
        public bool IsBatchServerChecked()
        {
            var checkbox = GetBatchServerCheckbox();
            return checkbox.AsCheckBox().IsChecked ?? false;
        }

        /// <summary>
        /// Click Batch Server checkbox
        /// </summary>
        public void ClickBatchServerCheckbox()
        {
            Click(GetBatchServerCheckbox());
        }

        /// <summary>
        /// Click Processes button
        /// </summary>
        public void ClickProcessesButton()
        {
            var button = FindByXPath(ProcessesButtonXPath);
            Click(button);
        }

        /// <summary>
        /// Click Stop TM button
        /// </summary>
        public void ClickStopTMButton()
        {
            var button = FindByXPath(StopTMButtonXPath);
            Click(button);
        }

        /// <summary>
        /// Click Restart TM button
        /// </summary>
        public void ClickRestartTMButton()
        {
            var button = FindByXPath(RestartTMButtonXPath);
            Click(button);
        }

        /// <summary>
        /// Click Backup/Restore button
        /// </summary>
        public void ClickBackupRestoreButton()
        {
            var button = FindByXPath(BackupRestoreButtonXPath);
            Click(button);
        }

        /// <summary>
        /// Click Log On button
        /// </summary>
        public void ClickLogOnButton()
        {
            var button = FindByXPath(LogOnButtonXPath);
            Click(button);
        }

        /// <summary>
        /// Click Log Off button
        /// </summary>
        public void ClickLogOffButton()
        {
            var button = FindByXPath(LogOffButtonXPath);
            Click(button);
        }

        /// <summary>
        /// Click Close button
        /// </summary>
        public void ClickCloseButton()
        {
            var button = FindByXPath(CloseButtonXPath);
            Click(button);
        }

        /// <summary>
        /// Get WinSetup checkbox
        /// </summary>
        public AutomationElement GetWinSetupCheckbox()
        {
            return FindByXPath("//CheckBox[@Name='WinSetup']");
        }

        /// <summary>
        /// Check if WinSetup is checked
        /// </summary>
        public bool IsWinSetupChecked()
        {
            try
            {
                var checkbox = GetWinSetupCheckbox();
                return checkbox.AsCheckBox().IsChecked ?? false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Click WinSetup checkbox (handles admin and TankMaster login dialogs if needed)
        /// </summary>
        public void ClickWinSetupCheckbox()
        {
            var checkbox = GetWinSetupCheckbox();
            Click(checkbox);

            // Handle login dialogs that may appear
            System.Threading.Thread.Sleep(300);
            LoginDialogHandler.HandleAdminLoginDialog(timeoutMs: 5000);
            System.Threading.Thread.Sleep(500);
            LoginDialogHandler.HandleTankMasterLoginDialog(timeoutMs: 5000);
        }

        /// <summary>
        /// Get WinOpi checkbox
        /// </summary>
        public AutomationElement GetWinOpiCheckbox()
        {
            return FindByXPath("//CheckBox[@Name='WinOpi']");
        }

        /// <summary>
        /// Check if WinOpi is checked
        /// </summary>
        public bool IsWinOpiChecked()
        {
            try
            {
                var checkbox = GetWinOpiCheckbox();
                return checkbox.AsCheckBox().IsChecked ?? false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Click WinOpi checkbox (handles admin and TankMaster login dialogs if needed)
        /// </summary>
        public void ClickWinOpiCheckbox()
        {
            var checkbox = GetWinOpiCheckbox();
            Click(checkbox);

            // Handle login dialogs that may appear
            System.Threading.Thread.Sleep(300);
            LoginDialogHandler.HandleAdminLoginDialog(timeoutMs: 5000);
            System.Threading.Thread.Sleep(500);
            LoginDialogHandler.HandleTankMasterLoginDialog(timeoutMs: 5000);
        }

        /// <summary>
        /// Get all event log entries
        /// </summary>
        public string GetEventLogContent()
        {
            var eventLog = FindByXPath(EventLogXPath);
            return GetText(eventLog);
        }

        /// <summary>
        /// Verify all servers are listed
        /// </summary>
        public bool AreAllServersListed()
        {
            var servers = new[] { "Tank Server", "Batch Server", "Modbus Slave Protocol Server", "WinSetup", "WinOpi" };
            return servers.All(server => ElementHelper.ElementExists(Window, $"//*[@Name='{server}']"));
        }

        /// <summary>
        /// Wait for Tank Server status to be RUNNING
        /// </summary>
        public bool WaitForTankServerRunning(int timeoutMs = 30000)
        {
            return WaitHelper.WaitForTextChange(GetTankServerCheckbox(), "[RUNNING]", timeoutMs);
        }

        /// <summary>
        /// Get window title
        /// </summary>
        public string GetWindowTitle()
        {
            try
            {
                return Window.Name ?? string.Empty;
            }
            catch (Exception ex)
            {
                // Handle COM exceptions that may occur when window is being destroyed
                System.Diagnostics.Debug.WriteLine($"Error getting window title: {ex.Message}");
                return string.Empty;
            }
        }

        protected override void WaitForPageLoad()
        {
            try
            {
                WaitForElement(
                    () => FindByXPath(ApplicationsHeaderXPath),
                    DefaultTimeout);
            }
            catch (Exception ex)
            {
                // Log but don't fail if element not found - may be a different UI layout
                System.Diagnostics.Debug.WriteLine($"[TankMasterMainPage] Warning: Expected element not found: {ex.Message}");
                // Try to verify at least the window is there
                if (Window == null)
                    throw;
            }
        }
    }
}

