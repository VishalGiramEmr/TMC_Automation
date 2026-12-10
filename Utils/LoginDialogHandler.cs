using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using System;
using System.Threading;

namespace TMM_AutomationTests.Utils
{
    /// <summary>
    /// Helper class to handle admin login dialogs that appear when modifying protected settings
    /// </summary>
    public static class LoginDialogHandler
    {
        // Admin credentials (for Logon to Administrator Program dialog)
        private const string AdminPassword = "admin";

        // TankMaster supervisor credentials (for Logon to TankMaster dialog)
        private const string SupervisorUsername = "supervisor";
        private const string SupervisorPassword = "super";

        /// <summary>
        /// Wait for and handle the admin login dialog by entering password and clicking OK
        /// </summary>
        /// <param name="timeoutMs">Timeout in milliseconds to wait for dialog</param>
        /// <returns>True if dialog was handled, False if dialog didn't appear</returns>
        public static bool HandleAdminLoginDialog(int timeoutMs = 5000)
        {
            try
            {
                Console.WriteLine("[LoginDialogHandler] Waiting for admin login dialog...");

                // Wait for the password dialog to appear
                var dialog = WaitForDialog("Logon to Administrator Program", timeoutMs);

                if (dialog == null)
                {
                    Console.WriteLine("[LoginDialogHandler] No admin login dialog found within timeout");
                    return false;
                }

                Console.WriteLine("[LoginDialogHandler] Admin login dialog detected, entering password...");

                // Find password field
                var passwordField = FindPasswordField(dialog);

                if (passwordField == null)
                {
                    Console.WriteLine("[LoginDialogHandler] ERROR: Could not find password field");
                    return false;
                }

                // Enter password
                passwordField.Focus();
                passwordField.AsTextBox().Text = AdminPassword;
                Thread.Sleep(300);

                Console.WriteLine("[LoginDialogHandler] Password entered, clicking OK button...");

                // Find and click OK button
                var okButton = dialog.FindFirstByXPath("//Button[@Name='OK']");

                if (okButton == null)
                {
                    Console.WriteLine("[LoginDialogHandler] ERROR: Could not find OK button");
                    return false;
                }

                okButton.Click();
                Thread.Sleep(500);

                Console.WriteLine("[LoginDialogHandler] ✅ Admin login dialog handled successfully");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LoginDialogHandler] ERROR: {ex.GetType().Name} - {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Wait for and handle the TankMaster login dialog by entering supervisor credentials
        /// </summary>
        /// <param name="timeoutMs">Timeout in milliseconds to wait for dialog</param>
        /// <returns>True if dialog was handled, False if dialog didn't appear</returns>
        public static bool HandleTankMasterLoginDialog(int timeoutMs = 5000)
        {
            try
            {
                Console.WriteLine("[LoginDialogHandler] Waiting for TankMaster login dialog...");

                // Wait for the TankMaster login dialog to appear
                var dialog = WaitForDialog("Logon to TankMaster", timeoutMs);

                if (dialog == null)
                {
                    Console.WriteLine("[LoginDialogHandler] No TankMaster login dialog found within timeout");
                    return false;
                }

                Console.WriteLine("[LoginDialogHandler] TankMaster login dialog detected, entering supervisor credentials...");

                // Find username field
                var usernameField = dialog.FindFirstByXPath("//Edit[1] | //TextBox[1]");

                if (usernameField == null)
                {
                    Console.WriteLine("[LoginDialogHandler] ERROR: Could not find username field");
                    return false;
                }

                // Enter username
                usernameField.Focus();
                usernameField.AsTextBox().Text = SupervisorUsername;
                Thread.Sleep(300);

                // Find password field (usually the second Edit/TextBox)
                var passwordField = dialog.FindFirstByXPath("//Edit[2] | //TextBox[2]");

                if (passwordField == null)
                {
                    Console.WriteLine("[LoginDialogHandler] ERROR: Could not find password field");
                    return false;
                }

                // Enter password
                passwordField.Focus();
                passwordField.AsTextBox().Text = SupervisorPassword;
                Thread.Sleep(300);

                Console.WriteLine("[LoginDialogHandler] Credentials entered, clicking OK button...");

                // Find and click OK button
                var okButton = dialog.FindFirstByXPath("//Button[@Name='OK']");

                if (okButton == null)
                {
                    Console.WriteLine("[LoginDialogHandler] ERROR: Could not find OK button");
                    return false;
                }

                okButton.Click();
                Thread.Sleep(500);

                Console.WriteLine("[LoginDialogHandler] ✅ TankMaster login dialog handled successfully");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LoginDialogHandler] ERROR: {ex.GetType().Name} - {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// For backward compatibility - tries to handle any login dialog
        /// </summary>
        public static bool HandleLoginDialog(int timeoutMs = 5000)
        {
            // Try admin dialog first
            if (HandleAdminLoginDialog(timeoutMs))
                return true;

            // Then try TankMaster dialog
            return HandleTankMasterLoginDialog(timeoutMs);
        }

        /// <summary>
        /// Wait for a login dialog window to appear by title
        /// </summary>
        private static AutomationElement WaitForDialog(string dialogTitle, int timeoutMs)
        {
            var startTime = DateTime.Now;

            while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
            {
                try
                {
                    // Get the automation instance
                    var automation = new UIA3Automation();
                    var rootElement = automation.GetDesktop();

                    // Look for the dialog window by title
                    var dialog = rootElement.FindFirstByXPath($"//Window[@Name='{dialogTitle}']");

                    if (dialog != null)
                    {
                        return dialog;
                    }
                }
                catch
                {
                    // Window not found yet, keep waiting
                }

                Thread.Sleep(100);
            }

            return null;
        }

        /// <summary>
        /// Find the password field in a dialog
        /// </summary>
        private static AutomationElement FindPasswordField(AutomationElement dialog)
        {
            try
            {
                // Try to find Edit or TextBox controls
                var field = dialog.FindFirstByXPath("//Edit | //TextBox | //PasswordBox");
                return field;
            }
            catch
            {
                return null;
            }
        }
    }
}
