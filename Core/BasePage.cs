using FlaUI.Core.AutomationElements;
using System;

namespace TMM_AutomationTests.Core
{
    public abstract class BasePage
    {
        protected AutomationElement RootElement { get; set; }
        protected AutomationElement Window { get; set; }
        protected int DefaultTimeout { get; set; } = 10000;

public AutomationElement MainWindow => Window;

        public BasePage(AutomationElement window)
        {
            Window = window;
            RootElement = window;
            WaitForPageLoad();
        }

        /// <summary>
        /// Override this method in derived classes to validate page is loaded
        /// </summary>
        protected virtual void WaitForPageLoad()
        {
            // Wait for the main element to be available
            var startTime = DateTime.Now;
            while ((DateTime.Now - startTime).TotalMilliseconds < DefaultTimeout)
            {
                if (Window != null)
                    break;
                System.Threading.Thread.Sleep(100);
            }
        }

        /// <summary>
        /// Find element by AutomationId
        /// </summary>
        protected AutomationElement FindById(string automationId)
        {
            return Window.FindFirstByXPath($"//*[@AutomationId='{automationId}']") 
                ?? throw new InvalidOperationException($"Element with AutomationId '{automationId}' not found");
        }

        /// <summary>
        /// Find element by Name
        /// </summary>
        protected AutomationElement FindByName(string name)
        {
            return Window.FindFirstByXPath($"//*[@Name='{name}']") 
                ?? throw new InvalidOperationException($"Element with Name '{name}' not found");
        }

        /// <summary>
        /// Find element by ClassName
        /// </summary>
        protected AutomationElement FindByClassName(string className)
        {
            return Window.FindFirstByXPath($"//*[@ClassName='{className}']") 
                ?? throw new InvalidOperationException($"Element with ClassName '{className}' not found");
        }

        /// <summary>
        /// Find element by XPath
        /// </summary>
        protected AutomationElement FindByXPath(string xpath)
        {
            return Window.FindFirstByXPath(xpath) 
                ?? throw new InvalidOperationException($"Element with XPath '{xpath}' not found");
        }

        /// <summary>
        /// Find all elements by XPath
        /// </summary>
        protected AutomationElement[] FindAllByXPath(string xpath)
        {
            var elements = Window.FindAllByXPath(xpath);
            return elements.Length == 0 
                ? throw new InvalidOperationException($"No elements found with XPath '{xpath}'")
                : elements;
        }

        /// <summary>
        /// Click an element
        /// </summary>
        protected void Click(AutomationElement element)
        {
            element.Focus();
            element.Click();
        }

        /// <summary>
        /// Type text into an element
        /// </summary>
        protected void SendKeys(AutomationElement element, string text)
        {
            element.Focus();
            element.AsTextBox().Text = text;
        }

        /// <summary>
        /// Get text from an element
        /// </summary>
        protected string GetText(AutomationElement element)
        {
            return element.Properties.Name.ValueOrDefault ?? string.Empty;
        }

        /// <summary>
        /// Check if element is visible
        /// </summary>
        protected bool IsElementVisible(AutomationElement element)
        {
            return element.Properties.IsOffscreen.ValueOrDefault == false;
        }

        /// <summary>
        /// Wait for element to be available
        /// </summary>
        protected void WaitForElement(Func<AutomationElement?> finder, int timeoutMs = 10000)
        {
            var startTime = DateTime.Now;
            while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
            {
                try
                {
                    var element = finder();
                    if (element != null)
                        return;
                }
                catch { }
                System.Threading.Thread.Sleep(100);
            }
            throw new TimeoutException($"Element not found within {timeoutMs}ms");
        }

        public AutomationElement FindElementByXPath(string xpath)
        {
            return FindByXPath(xpath);
        }
    }
}
