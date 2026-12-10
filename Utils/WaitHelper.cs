using FlaUI.Core.AutomationElements;
using System;

namespace TMM_AutomationTests.Utils
{
    public static class WaitHelper
    {
        /// <summary>
        /// Wait for element to appear
        /// </summary>
        public static AutomationElement WaitForElement(
            Func<AutomationElement?> elementGetter, 
            int timeoutMs = 10000, 
            string elementName = "Element")
        {
            var startTime = DateTime.Now;
            while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
            {
                try
                {
                    var element = elementGetter();
                    if (element != null)
                    {
                        return element;
                    }
                }
                catch { }
                System.Threading.Thread.Sleep(100);
            }
            throw new TimeoutException($"{elementName} not found within {timeoutMs}ms");
        }

        /// <summary>
        /// Wait for element text to change
        /// </summary>
        public static bool WaitForTextChange(
            AutomationElement element, 
            string expectedText, 
            int timeoutMs = 10000)
        {
            var startTime = DateTime.Now;
            while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
            {
                try
                {
                    var currentText = element.Properties.Name.ValueOrDefault ?? string.Empty;
                    if (currentText.Contains(expectedText))
                    {
                        return true;
                    }
                }
                catch { }
                System.Threading.Thread.Sleep(100);
            }
            return false;
        }

        /// <summary>
        /// Wait for element to be enabled
        /// </summary>
        public static bool WaitForEnabled(
            AutomationElement element, 
            int timeoutMs = 10000)
        {
            var startTime = DateTime.Now;
            while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
            {
                try
                {
                    if (element.Properties.IsEnabled.ValueOrDefault)
                    {
                        return true;
                    }
                }
                catch { }
                System.Threading.Thread.Sleep(100);
            }
            return false;
        }

        /// <summary>
        /// Wait for element to be visible
        /// </summary>
        public static bool WaitForVisible(
            AutomationElement element, 
            int timeoutMs = 10000)
        {
            var startTime = DateTime.Now;
            while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
            {
                try
                {
                    if (element.Properties.IsOffscreen.ValueOrDefault == false)
                    {
                        return true;
                    }
                }
                catch { }
                System.Threading.Thread.Sleep(100);
            }
            return false;
        }

        /// <summary>
        /// Wait for element to disappear
        /// </summary>
        public static bool WaitForElementToDisappear(
            Func<AutomationElement?> elementGetter, 
            int timeoutMs = 10000)
        {
            var startTime = DateTime.Now;
            while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
            {
                try
                {
                    var element = elementGetter();
                    if (element == null)
                    {
                        return true;
                    }
                }
                catch
                {
                    return true;
                }
                System.Threading.Thread.Sleep(100);
            }
            return false;
        }

        /// <summary>
        /// General wait
        /// </summary>
        public static void Wait(int milliseconds)
        {
            System.Threading.Thread.Sleep(milliseconds);
        }
    }
}
