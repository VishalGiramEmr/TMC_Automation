using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using System;
using System.Threading;

namespace TMM_AutomationTests.Utils
{
    /// <summary>
    /// Helper class to handle common dialog types in TankMaster
    /// </summary>
    public static class DialogHandler
    {
        /// <summary>
        /// Handle confirmation dialog with Yes/No buttons
        /// </summary>
        public static bool HandleConfirmationDialog(string expectedTitle = "", string clickButton = "Yes", int timeoutMs = 5000)
        {
            try
            {
                Console.WriteLine($"[DialogHandler] Waiting for confirmation dialog to click '{clickButton}'...");

                // Wait for dialog window
                var dialog = WaitForDialog(timeoutMs);

                if (dialog == null)
                {
                    Console.WriteLine($"[DialogHandler] No dialog found within {timeoutMs}ms");
                    return false;
                }

                Console.WriteLine($"[DialogHandler] Dialog detected: {dialog.Name}");

                // Try multiple ways to find and click the button
                AutomationElement button = null;

                // Method 1: Find by exact Name
                try
                {
                    button = dialog.FindFirstByXPath($"//Button[@Name='{clickButton}']");
                    if (button != null)
                    {
                        Console.WriteLine($"[DialogHandler] Found button by Name: '{clickButton}'");
                    }
                }
                catch { }

                // Method 2: Find by text content if name didn't work
                if (button == null)
                {
                    try
                    {
                        button = dialog.FindFirstByXPath($"//Button[contains(text(), '{clickButton}')]");
                        if (button != null)
                        {
                            Console.WriteLine($"[DialogHandler] Found button by text content");
                        }
                    }
                    catch { }
                }

                // Method 3: Look for all buttons and find the one with matching name
                if (button == null)
                {
                    try
                    {
                        var allButtons = dialog.FindAllByXPath("//Button");
                        Console.WriteLine($"[DialogHandler] Found {allButtons.Length} buttons in dialog");

                        foreach (var btn in allButtons)
                        {
                            var btnName = btn.Name ?? "";
                            Console.WriteLine($"[DialogHandler]   Button: '{btnName}'");

                            if (btnName == clickButton)
                            {
                                button = btn;
                                Console.WriteLine($"[DialogHandler] Matched button: '{clickButton}'");
                                break;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[DialogHandler] Error searching buttons: {ex.Message}");
                    }
                }

                if (button == null)
                {
                    Console.WriteLine($"[DialogHandler] ERROR: Could not find '{clickButton}' button in dialog");
                    return false;
                }

                // Click the button
                Console.WriteLine($"[DialogHandler] Clicking '{clickButton}' button...");
                button.Focus();
                Thread.Sleep(200);
                button.Click();
                Thread.Sleep(500);

                Console.WriteLine($"[DialogHandler] ✅ Clicked '{clickButton}' on confirmation dialog");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DialogHandler] ERROR: {ex.GetType().Name} - {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Handle information dialog with OK button
        /// </summary>
        public static bool HandleInformationDialog(int timeoutMs = 5000)
        {
            try
            {
                Console.WriteLine($"[DialogHandler] Waiting for information dialog...");

                var dialog = WaitForDialog(timeoutMs);

                if (dialog == null)
                {
                    Console.WriteLine($"[DialogHandler] No information dialog found within {timeoutMs}ms");
                    return false;
                }

                Console.WriteLine($"[DialogHandler] Dialog detected: {dialog.Name}");

                // Find and click OK button
                AutomationElement okButton = null;

                // Method 1: Find by exact Name
                try
                {
                    okButton = dialog.FindFirstByXPath("//Button[@Name='OK']");
                    if (okButton != null)
                    {
                        Console.WriteLine($"[DialogHandler] Found OK button by Name");
                    }
                }
                catch { }

                // Method 2: Look for all buttons and find OK
                if (okButton == null)
                {
                    try
                    {
                        var allButtons = dialog.FindAllByXPath("//Button");
                        Console.WriteLine($"[DialogHandler] Found {allButtons.Length} buttons in dialog");

                        foreach (var btn in allButtons)
                        {
                            var btnName = btn.Name ?? "";
                            Console.WriteLine($"[DialogHandler]   Button: '{btnName}'");

                            if (btnName == "OK")
                            {
                                okButton = btn;
                                Console.WriteLine($"[DialogHandler] Matched OK button");
                                break;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[DialogHandler] Error searching buttons: {ex.Message}");
                    }
                }

                if (okButton == null)
                {
                    Console.WriteLine($"[DialogHandler] ERROR: Could not find OK button");
                    return false;
                }

                Console.WriteLine($"[DialogHandler] Clicking OK button...");
                okButton.Focus();
                Thread.Sleep(200);
                okButton.Click();
                Thread.Sleep(500);

                Console.WriteLine($"[DialogHandler] ✅ Clicked OK on information dialog");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DialogHandler] ERROR: {ex.GetType().Name} - {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Wait for a dialog window to appear
        /// </summary>
        private static AutomationElement WaitForDialog(int timeoutMs)
        {
            var startTime = DateTime.Now;

            while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
            {
                try
                {
                    var automation = new UIA3Automation();
                    var rootElement = automation.GetDesktop();

                    // Look for dialog windows (usually titled windows that are not the main app window)
                    var windows = rootElement.FindAllByXPath("//Window");

                    foreach (var window in windows)
                    {
                        var windowName = window.Name ?? "";

                        // Skip main application window, look for dialogs
                        if (!windowName.Contains("WinSetup") && !windowName.Contains("TankMaster") && windowName.Length > 0)
                        {
                            Console.WriteLine($"[DialogHandler] Found potential dialog: '{windowName}'");
                            return window;
                        }

                        // Also accept windows with common dialog titles
                        if (windowName.Contains("Rosemount") || windowName.Contains("confirm") || windowName.Contains("confirm") ||
                            windowName.Contains("Install") || windowName.Contains("information"))
                        {
                            Console.WriteLine($"[DialogHandler] Found dialog by title: '{windowName}'");
                            return window;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[DialogHandler] Search attempt: {ex.Message}");
                }

                Thread.Sleep(100);
            }

            Console.WriteLine($"[DialogHandler] No dialog found after {timeoutMs}ms");
            return null;
        }
    }
}
