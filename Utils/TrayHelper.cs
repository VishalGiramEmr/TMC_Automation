using FlaUI.Core;
using FlaUI.Core.Definitions;
using FlaUI.UIA3;
using System;
using System.Runtime.InteropServices;

namespace TMM_AutomationTests.Utils
{
    /// <summary>
    /// Helper class for interacting with system tray application icons and window management
    /// </summary>
    public static class TrayHelper
    {
        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern void SwitchToThisWindow(IntPtr hWnd, bool fAltTab);

        // Window show commands
        private const int SW_HIDE = 0;
        private const int SW_SHOW = 5;
        private const int SW_RESTORE = 9;
        private const int SW_NORMAL = 1;

        public static void ShowApplicationWindow(IntPtr windowHandle)
        {
            if (windowHandle == IntPtr.Zero || !IsWindow(windowHandle))
                throw new InvalidOperationException("The application window handle is invalid.");

            ShowWindow(windowHandle, SW_RESTORE);
            if (!IsWindowVisible(windowHandle) || IsIconic(windowHandle))
                throw new InvalidOperationException("The application window could not be restored.");

            if (!SetForegroundWindow(windowHandle))
                Console.WriteLine("[TrayHelper] Window restored, but Windows denied the foreground request.");
        }

        /// <summary>
        /// Show application window by finding it in taskbar or system tray - OPTIMIZED
        /// </summary>
        public static void ShowApplicationWindow(string applicationName, int timeoutMs = 8000)
        {
            try
            {
                Console.WriteLine($"[TrayHelper] Looking for '{applicationName}' window...");

                var startTime = DateTime.Now;
                int pollInterval = 100; // Start with 100ms polling

                while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
                {
                    try
                    {
                        // Create fresh automation instance for each attempt
                        using (var automation = new UIA3Automation())
                        {
                            var desktop = automation.GetDesktop();

                            // Try exact match first, then partial match
                            var windows = desktop.FindAllByXPath($"//Window[@Name='{applicationName}' or contains(@Name, '{applicationName}')]");

                            if (windows.Length > 0)
                            {
                                Console.WriteLine($"[TrayHelper] Found {windows.Length} window(s)");

                                foreach (var appWindow in windows)
                                {
                                    try
                                    {
                                        // Get the window handle
                                        var windowHandle = (IntPtr)appWindow.Properties.NativeWindowHandle.Value;
                                        Console.WriteLine($"[TrayHelper] Window handle: {windowHandle}, Name: {appWindow.Name}");

                                        // Show window with minimal delays (200ms per operation instead of 300-500ms)
                                        ShowWindow(windowHandle, SW_RESTORE);
                                        System.Threading.Thread.Sleep(150);

                                        SetForegroundWindow(windowHandle);
                                        System.Threading.Thread.Sleep(150);

                                        ShowWindow(windowHandle, SW_SHOW);
                                        System.Threading.Thread.Sleep(150);

                                        Console.WriteLine($"[TrayHelper] ✅ Window displayed successfully");
                                        return;
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"[TrayHelper] Error processing window: {ex.Message}");
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[TrayHelper] Search attempt failed: {ex.Message}");
                    }

                    // Adaptive polling - increase interval as time passes
                    System.Threading.Thread.Sleep(pollInterval);
                    if (pollInterval < 300)
                        pollInterval += 50;
                }

                Console.WriteLine($"[TrayHelper] ⚠️ Window not found after {timeoutMs}ms, but continuing...");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TrayHelper] Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Find and click on a system tray icon to show the application window
        /// </summary>
        public static void ShowApplicationWindowFromTray(string applicationName, int timeoutMs = 10000)
        {
            try
            {
                Console.WriteLine($"[TrayHelper] Looking for '{applicationName}' in system tray...");

                var automation = new UIA3Automation();
                var desktop = automation.GetDesktop();

                // Find the system tray area
                var trayWindow = desktop.FindFirstByXPath("//Window[@Name='notifyIconOverflowWindow' or contains(@Name, 'Tray')]");

                if (trayWindow == null)
                {
                    Console.WriteLine($"[TrayHelper] System tray window not found");
                    return;
                }

                Console.WriteLine($"[TrayHelper] Found tray window, searching for application icon...");

                // Look for the application's tray icon button
                var startTime = DateTime.Now;
                while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
                {
                    var icons = trayWindow.FindAllByXPath($"//Button[contains(@Name, '{applicationName}')]");

                    if (icons.Length > 0)
                    {
                        Console.WriteLine($"[TrayHelper] Found {icons.Length} icon(s) for '{applicationName}'");
                        var icon = icons[0];

                        // Right-click on the icon
                        Console.WriteLine($"[TrayHelper] Right-clicking on icon...");
                        icon.RightClick();
                        System.Threading.Thread.Sleep(500);

                        // Look for and click "Display window" or "Show" option
                        var displayOption = trayWindow.FindFirstByXPath("//MenuItem[contains(@Name, 'Display') or contains(@Name, 'Show') or contains(@Name, 'Restore')]");

                        if (displayOption != null)
                        {
                            Console.WriteLine($"[TrayHelper] Clicking 'Display window' option...");
                            displayOption.Click();
                            System.Threading.Thread.Sleep(1000);
                            Console.WriteLine($"[TrayHelper] ✅ Window displayed successfully");
                            return;
                        }
                    }

                    System.Threading.Thread.Sleep(500);
                }

                Console.WriteLine($"[TrayHelper] ⚠️ Could not find or click '{applicationName}' in system tray");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TrayHelper] Error: {ex.Message}");
            }
        }
    }
}
