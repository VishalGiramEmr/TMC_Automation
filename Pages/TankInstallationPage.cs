using FlaUI.Core.AutomationElements;
using TMM_AutomationTests.Core;
using TMM_AutomationTests.Utils;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;

namespace TMM_AutomationTests.Pages
{
    /// <summary>
    /// Handles tank installation wizard and uninstallation dialogs.
    /// </summary>
    public class TankInstallationPage : BasePage
    {
        public TankInstallationPage(AutomationElement window) : base(window)
        {
        }

        public bool HandleConfirmationDialog(string expectedTitle = "", string clickButton = "Yes", int timeoutMs = 5000)
        {
            return DialogHandler.HandleConfirmationDialog(expectedTitle, clickButton, timeoutMs);
        }

        public bool HandleInformationDialog(int timeoutMs = 5000)
        {
            return DialogHandler.HandleInformationDialog(timeoutMs);
        }

        public bool ClickButton(string buttonName)
        {
            try
            {
                Console.WriteLine($"[WinSetupPage] Clicking button: {buttonName}");
                var button = Window.FindFirstByXPath($"//Button[@Name='{buttonName}']");

                if (button == null)
                {
                    Console.WriteLine($"[WinSetupPage] Button '{buttonName}' not found");
                    return false;
                }

                button.Click();
                System.Threading.Thread.Sleep(500);
                Console.WriteLine($"[WinSetupPage] ✅ Clicked button '{buttonName}'");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WinSetupPage] ERROR clicking button '{buttonName}': {ex.Message}");
                return false;
            }
        }

        public bool FillTextField(string fieldLabel, string fieldValue)
        {
            try
            {
                Console.WriteLine($"[WinSetupPage] Filling text field '{fieldLabel}' with value: {fieldValue}");
                var textField = Window.FindFirstByXPath($"//Edit | //TextBox");

                if (textField == null)
                {
                    Console.WriteLine($"[WinSetupPage] Text field not found");
                    return false;
                }

                textField.Focus();
                textField.AsTextBox().Text = fieldValue;
                System.Threading.Thread.Sleep(300);
                Console.WriteLine($"[WinSetupPage] ✅ Filled text field with '{fieldValue}'");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WinSetupPage] ERROR filling text field: {ex.Message}");
                return false;
            }
        }

        public bool ClickListItem(string itemName)
        {
            try
            {
                var treeItem = Window.FindAllDescendants()
                    .FirstOrDefault(x =>
                        x.ControlType == ControlType.TreeItem &&
                        string.Equals(x.Name, itemName,
                            StringComparison.OrdinalIgnoreCase));

                if (treeItem == null)
                {
                    Console.WriteLine($"Tree item '{itemName}' not found");
                    return false;
                }

                Console.WriteLine($"Found '{treeItem.Name}'");

                treeItem.Focus();
                Thread.Sleep(500);

                if (treeItem.Patterns.SelectionItem.IsSupported)
                {
                    treeItem.Patterns.SelectionItem.Pattern.Select();

                    Console.WriteLine(
                        $"Selected = {treeItem.Patterns.SelectionItem.Pattern.IsSelected}");
                }
                else
                {
                    treeItem.Click();
                }

                Thread.Sleep(1000);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }
        public bool ClickMoveRightButton()
        {
            try
            {
                Console.WriteLine("[WinSetupPage] Looking for Move Right (>) button...");

                var moveRightButton = Window.FindAllDescendants()
                    .FirstOrDefault(x =>
                        x.ControlType == FlaUI.Core.Definitions.ControlType.Button &&
                        string.IsNullOrWhiteSpace(x.Name) &&
                        x.BoundingRectangle.Left >= 730 &&
                        x.BoundingRectangle.Left <= 780 &&
                        x.BoundingRectangle.Top >= 380 &&
                        x.BoundingRectangle.Top <= 430);

                if (moveRightButton == null)
                {
                    Console.WriteLine("[WinSetupPage] Move Right button not found");
                    return false;
                }

                Console.WriteLine(
                    $"[WinSetupPage] Found button at " +
                    $"L={moveRightButton.BoundingRectangle.Left}, " +
                    $"T={moveRightButton.BoundingRectangle.Top}");

                moveRightButton.Focus();
                Thread.Sleep(300);

                if (moveRightButton.Patterns.Invoke.IsSupported)
                {
                    Console.WriteLine("[WinSetupPage] Invoking button...");
                    moveRightButton.Patterns.Invoke.Pattern.Invoke();
                }
                else
                {
                    Console.WriteLine("[WinSetupPage] Clicking button...");
                    moveRightButton.Click();
                }

                Thread.Sleep(1000);

                Console.WriteLine("[WinSetupPage] ✅ Move Right button clicked");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WinSetupPage] ERROR: {ex}");
                return false;
            }
        }

        public bool ClickWizardButton(string buttonName)
        {
            try
            {
                Console.WriteLine($"[WinSetupPage] Clicking wizard button: {buttonName}");
                var button = Window.FindFirstByXPath($"//Button[@Name='{buttonName}']");

                if (button == null)
                {
                    Console.WriteLine($"[WinSetupPage] Wizard button '{buttonName}' not found");
                    return false;
                }

                button.Click();
                System.Threading.Thread.Sleep(500);
                Console.WriteLine($"[WinSetupPage] ✅ Clicked wizard button '{buttonName}'");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WinSetupPage] ERROR clicking wizard button '{buttonName}': {ex.Message}");
                return false;
            }
        }
    }
}
