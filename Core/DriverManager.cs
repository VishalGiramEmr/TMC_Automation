using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using System;
using System.Diagnostics;
using TMM_AutomationTests.Utils;

namespace TMM_AutomationTests.Core
{
    public class DriverManager : IDisposable
    {
        private AutomationBase? _automation;
        private Process? _applicationProcess;
        private Window? _mainWindow;

        public AutomationBase Automation 
        { 
            get => _automation ?? throw new InvalidOperationException("Automation not initialized");
            private set => _automation = value;
        }

        public Window MainWindow 
        { 
            get => _mainWindow ?? throw new InvalidOperationException("Main window not initialized");
            private set => _mainWindow = value;
        }

        /// <summary>
        /// Launch application and get main window
        /// </summary>
        public Window LaunchApplication(string applicationPath, int waitTimeSeconds = 5)
        {
            if (!File.Exists(applicationPath))
            {
                throw new FileNotFoundException($"Application not found at: {applicationPath}");
            }

            // Initialize automation
            Automation = new UIA3Automation();

            // Launch application
            _applicationProcess = Process.Start(applicationPath);
            if (_applicationProcess == null)
            {
                throw new InvalidOperationException("Failed to start application process");
            }

            // Wait for application to load
            System.Threading.Thread.Sleep(waitTimeSeconds * 1000);

            // A single-instance application may hand the launch off to an existing process.
            var startTime = DateTime.Now;
            Exception? lastError = null;
            while ((DateTime.Now - startTime).TotalSeconds < 10)
            {
                try
                {
                    var matchingWindows = new List<(int ProcessId, IntPtr Handle)>();
                    foreach (var process in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(applicationPath)))
                    {
                        using (process)
                        {
                            try
                            {
                                if (string.Equals(process.MainModule?.FileName, Path.GetFullPath(applicationPath), StringComparison.OrdinalIgnoreCase))
                                {
                                    process.Refresh();
                                    if (process.MainWindowHandle != IntPtr.Zero)
                                        matchingWindows.Add((process.Id, process.MainWindowHandle));
                                }
                            }
                            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception || ex is InvalidOperationException)
                            {
                                Console.WriteLine($"[DriverManager] Could not inspect process {process.Id}: {ex.Message}");
                            }
                        }
                    }

                    var launchedWindow = matchingWindows.Find(window => window.ProcessId == _applicationProcess.Id);
                    var handle = launchedWindow.Handle;
                    if (handle == IntPtr.Zero && matchingWindows.Count == 1)
                        handle = matchingWindows[0].Handle;

                    if (handle != IntPtr.Zero)
                    {
                        TrayHelper.ShowApplicationWindow(handle);
                        MainWindow = Automation.FromHandle(handle).AsWindow();
                        System.Threading.Thread.Sleep(1000);
                        return MainWindow;
                    }

                    if (matchingWindows.Count > 1)
                        throw new InvalidOperationException($"Multiple existing application windows match '{applicationPath}'.");
                }
                catch (Exception ex)
                {
                    lastError = ex;
                    Console.WriteLine($"[DriverManager] Could not restore application window: {ex.Message}");
                }
                System.Threading.Thread.Sleep(500);
            }

            throw new InvalidOperationException($"Could not find and restore the application window for '{applicationPath}'.", lastError);
        }

        /// <summary>
        /// Connect to running application by window title
        /// </summary>
        public Window ConnectToApplication(string windowTitle, int waitTimeSeconds = 5)
        {
            Automation = new UIA3Automation();

            var startTime = DateTime.Now;
            while ((DateTime.Now - startTime).TotalSeconds < waitTimeSeconds)
            {
                try
                {
                    var desktop = Automation.GetDesktop();
                    var allWindows = desktop.FindAllChildren(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Window));

                    foreach (var window in allWindows)
                    {
                        var windowName = window.Name ?? string.Empty;
                        if (windowName.Contains(windowTitle))
                        {
                            MainWindow = window.AsWindow();
                            return MainWindow;
                        }
                    }
                }
                catch { }
                System.Threading.Thread.Sleep(500);
            }

            throw new InvalidOperationException($"Window with title containing '{windowTitle}' not found within {waitTimeSeconds} seconds");
        }

        /// <summary>
        /// Find window by partial title match
        /// </summary>
        public Window FindWindowByTitle(string titlePart)
        {
            try
            {
                var desktop = Automation.GetDesktop();
                var allWindows = desktop.FindAllChildren(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Window));

                var window = allWindows.FirstOrDefault(w => (w.Name ?? string.Empty).Contains(titlePart));
                return window?.AsWindow() ?? throw new InvalidOperationException($"Window containing '{titlePart}' not found");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error finding window: {ex.Message}");
            }
        }

        /// <summary>
        /// Close application
        /// </summary>
        public void CloseApplication()
        {
            try
            {
                MainWindow?.Close();
                _applicationProcess?.WaitForExit(5000);
                if (!_applicationProcess?.HasExited ?? false)
                {
                    _applicationProcess?.Kill(true);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error closing application: {ex.Message}");
            }
        }

        /// <summary>
        /// Take screenshot
        /// </summary>
        public void TakeScreenshot(string fileName)
        {
            try
            {
                var desktop = Automation.GetDesktop();
                var screenshot = desktop.Capture();
                screenshot?.Save(fileName);
                Console.WriteLine($"Screenshot saved: {fileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error taking screenshot: {ex.Message}");
            }
        }

        public void Dispose()
        {
            try
            {
                CloseApplication();
                _automation?.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error disposing driver: {ex.Message}");
            }
        }
    }
}
