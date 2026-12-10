using FlaUI.Core.AutomationElements;
using TMM_AutomationTests.Core;
using System.Linq;
using System.Threading;

namespace TMM_AutomationTests.Pages
{
    /// <summary>
    /// Page Object for WinSetup application - handles tank management tree and wizards
    /// </summary>
    public class WinSetupPage : BasePage
    {
        public WinSetupPage(AutomationElement window) : base(window)
        {
            TankInstallation = new TankInstallationPage(window);
        }

        public TankInstallationPage TankInstallation { get; }

        public bool TreeItemExists(string itemName)
        {
            try
            {
                var treeItems = Window.FindAllDescendants();

                foreach (var item in treeItems)
                {
                    if (item.ControlType == FlaUI.Core.Definitions.ControlType.TreeItem &&
                        string.Equals(item.Name?.Trim(), itemName, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"[WinSetupPage] Found tree item: {item.Name}");
                        return true;
                    }
                }

                Console.WriteLine($"[WinSetupPage] Tree item '{itemName}' not found");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WinSetupPage] Error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Find a tree item by name and expand it (click the plus sign)
        /// </summary>
        public bool ExpandTreeItem(string itemName)
        {
            try
            {
                Console.WriteLine($"[WinSetupPage] Looking for tree item: {itemName}");

                // Find the tree item by name
                var treeItem = Window.FindFirstByXPath($"//*[@Name='{itemName}']");

                if (treeItem == null)
                {
                    Console.WriteLine($"[WinSetupPage] Tree item '{itemName}' not found");
                    return false;
                }

                // Try to find the expand button - look for a button with "+" or expand pattern nearby
                // First, try to find a button child of the parent
                try
                {
                    var parent = treeItem.Parent;
                    var expandButton = parent.FindFirstByXPath(".//Button");

                    if (expandButton != null)
                    {
                        expandButton.Click();
                        System.Threading.Thread.Sleep(500);
                        Console.WriteLine($"[WinSetupPage] ✅ Expanded '{itemName}' using button");
                        return true;
                    }
                }
                catch
                {
                    // Try alternative approach
                }

                // Alternative: Double-click the tree item itself to expand
                try
                {
                    treeItem.DoubleClick();
                    System.Threading.Thread.Sleep(500);
                    Console.WriteLine($"[WinSetupPage] ✅ Expanded '{itemName}' using double-click");
                    return true;
                }
                catch
                {
                    Console.WriteLine($"[WinSetupPage] Could not expand '{itemName}'");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WinSetupPage] ERROR expanding '{itemName}': {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Right-click on a tree item by name
        /// </summary>
        public bool RightClickTreeItem(string itemName)
        {
            try
            {
                Console.WriteLine($"[WinSetupPage] Looking for tree item: {itemName}");

                var treeItem = Window.FindAllDescendants()
                    .FirstOrDefault(x =>
                        x.ControlType == FlaUI.Core.Definitions.ControlType.TreeItem &&
                        string.Equals(x.Name?.Trim(), itemName, StringComparison.OrdinalIgnoreCase));

                if (treeItem == null)
                {
                    Console.WriteLine($"[WinSetupPage] Tree item '{itemName}' not found");
                    return false;
                }

                Console.WriteLine($"[WinSetupPage] Found: {treeItem.Name}");

                treeItem.Focus();
                Thread.Sleep(500);

                var rect = treeItem.BoundingRectangle;

                treeItem.Focus();
                Thread.Sleep(500);

                var point = treeItem.GetClickablePoint();

                FlaUI.Core.Input.Mouse.MoveTo(point);
                Thread.Sleep(300);

                FlaUI.Core.Input.Mouse.Click(
                    FlaUI.Core.Input.MouseButton.Right);

                Thread.Sleep(300);

                FlaUI.Core.Input.Mouse.Click(
                    FlaUI.Core.Input.MouseButton.Right);

                Thread.Sleep(1000);

                Console.WriteLine($"[WinSetupPage] ✅ Right-clicked '{itemName}'");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WinSetupPage] ERROR: {ex}");
                return false;
            }
        }

        /// <summary>
        /// Click a context menu item by name
        /// </summary>
        public bool ClickContextMenuItem(string menuItemName)
        {
            try
            {
                Console.WriteLine($"Looking for menu item: {menuItemName}");

                using var automation = new FlaUI.UIA3.UIA3Automation();

                var desktop = automation.GetDesktop();

                Thread.Sleep(1000);

                var menuItem = desktop.FindFirstByXPath(
                    $"//MenuItem[@Name='{menuItemName}']");

                if (menuItem == null)
                {
                    Console.WriteLine($"Menu item '{menuItemName}' not found");

                    var allMenuItems = desktop.FindAllByXPath("//MenuItem");

                    foreach (var item in allMenuItems)
                    {
                        Console.WriteLine($"Found menu item: {item.Name}");
                    }

                    return false;
                }

                Console.WriteLine($"Found menu item: {menuItem.Name}");

                menuItem.Focus();
                Thread.Sleep(300);

                menuItem.Click();

                Thread.Sleep(1000);

                Console.WriteLine($"✅ Clicked '{menuItemName}'");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }

        /// <summary>
        /// Check if a tree item exists
        /// </summary>
        // public bool TreeItemExists(string itemName)
        // {
        //     try
        //     {
        //         Console.WriteLine($"[WinSetupPage] Checking if tree item exists: {itemName}");
        //         var treeItem = Window.FindFirstByXPath($"//*[@Name='{itemName}']");
        //         bool exists = treeItem != null;
        //         Console.WriteLine($"[WinSetupPage] Tree item '{itemName}' exists: {exists}");
        //         if (exists)
        //         {
        //             Console.WriteLine($"[WinSetupPage]   AutomationId: {treeItem.AutomationId}");
        //             Console.WriteLine($"[WinSetupPage]   ControlType: {treeItem.ControlType}");
        //         }
        //         return exists;
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine($"[WinSetupPage] Error checking if tree item exists: {ex.Message}");
        //         return false;
        //     }
        // }

        /// <summary>
        /// Find and click a button by name
        /// </summary>
        public bool ClickButton(string buttonName)
        {
            return TankInstallation.ClickButton(buttonName);
        }

        /// <summary>
        /// Find and fill a text field by label
        /// </summary>
        public bool FillTextField(string fieldLabel, string fieldValue)
        {
            return TankInstallation.FillTextField(fieldLabel, fieldValue);
        }

        /// <summary>
        /// Click an item in a list by name
        /// </summary>
        public bool ClickListItem(string itemName)
        {
            return TankInstallation.ClickListItem(itemName);
        }

        /// <summary>
        /// Click a button by name (search for Next, Finish, etc.)
        /// </summary>
        public bool ClickWizardButton(string buttonName)
        {
            return TankInstallation.ClickWizardButton(buttonName);
        }

        protected override void WaitForPageLoad()
        {
            // WinSetup window loads, just wait for it to be available
            System.Threading.Thread.Sleep(2000);
        }
    }
}
