using FlaUI.Core.AutomationElements;
using System;

namespace TMM_AutomationTests.Utils
{
    public static class ElementHelper
    {
        /// <summary>
        /// Click element and wait for action to complete
        /// </summary>
        public static void ClickAndWait(AutomationElement element, int waitMs = 500)
        {
            element.Click();
            System.Threading.Thread.Sleep(waitMs);
        }

        /// <summary>
        /// Double click element
        /// </summary>
        public static void DoubleClick(AutomationElement element)
        {
            element.DoubleClick();
        }

        /// <summary>
        /// Right click element
        /// </summary>
        public static void RightClick(AutomationElement element)
        {
            element.RightClick();
        }

        /// <summary>
        /// Get element attribute
        /// </summary>
        public static string? GetAttribute(AutomationElement element, string attributeName)
        {
            return element.Properties.Name.ValueOrDefault;
        }

        /// <summary>
        /// Check if element exists
        /// </summary>
        public static bool ElementExists(AutomationElement parent, string xpath)
        {
            try
            {
                var element = parent.FindFirstByXPath(xpath);
                return element != null;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Wait for element to be clickable
        /// </summary>
        public static bool WaitForClickable(AutomationElement element, int timeoutMs = 10000)
        {
            var startTime = DateTime.Now;
            while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
            {
                try
                {
                    if (element.Properties.IsEnabled.ValueOrDefault && 
                        element.Properties.IsOffscreen.ValueOrDefault == false)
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
        /// Scroll element into view
        /// </summary>
        public static void ScrollIntoView(AutomationElement element)
        {
            try
            {
                element.Focus();
            }
            catch { }
        }

        /// <summary>
        /// Get all text content from element
        /// </summary>
        public static string GetAllText(AutomationElement element)
        {
            try
            {
                return element.AsTextBox().Text ?? element.Properties.Name.ValueOrDefault ?? string.Empty;
            }
            catch
            {
                return element.Properties.Name.ValueOrDefault ?? string.Empty;
            }
        }

        /// <summary>
        /// Check if element is enabled
        /// </summary>
        public static bool IsEnabled(AutomationElement element)
        {
            return element.Properties.IsEnabled.ValueOrDefault;
        }

        /// <summary>
        /// Check if element is visible
        /// </summary>
        public static bool IsVisible(AutomationElement element)
        {
            return element.Properties.IsOffscreen.ValueOrDefault == false;
        }
    }
}
