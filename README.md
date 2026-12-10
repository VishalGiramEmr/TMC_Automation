# TMM Automation Tests - Desktop E2E Automation Framework

A comprehensive FlaUI-based end-to-end automation framework for testing Rosemount TankMaster desktop applications using the **Page Object Model (POM)** pattern.

## Project Structure

```
TMM_AutomationTests/
├── Core/
│   ├── BasePage.cs              # Base class for all page objects
│   ├── DriverManager.cs         # Application launch & window management
│   └── ...
├── Pages/
│   ├── TankMasterMainPage.cs   # Page object for TankMaster main window
│   └── ...
├── Utils/
│   ├── ElementHelper.cs         # Element interaction utilities
│   ├── WaitHelper.cs            # Wait/synchronization utilities
│   └── ...
├── Config/
│   └── TestConfiguration.cs     # Configuration management
├── Tests/
│   └── TankMasterApplicationTests.cs  # Test cases
└── BaseTest.cs                  # Base test class with common setup
```

## Architecture

### Page Object Model (POM)
Each page/window is represented by a dedicated Page Object class that:
- Encapsulates element locators
- Provides high-level methods for user interactions
- Handles page-specific operations
- Extends `BasePage` for common functionality

### Key Components

#### 1. **BasePage (Core/BasePage.cs)**
- Base class for all page objects
- Provides common element finding methods (by ID, Name, XPath, etc.)
- Handles element interactions (Click, SendKeys, etc.)
- Includes wait and synchronization logic

**Key Methods:**
```csharp
protected AutomationElement FindByName(string name)
protected AutomationElement FindByXPath(string xpath)
protected void Click(AutomationElement element)
protected void SendKeys(AutomationElement element, string text)
protected string GetText(AutomationElement element)
protected bool IsElementVisible(AutomationElement element)
```

#### 2. **DriverManager (Core/DriverManager.cs)**
- Manages application lifecycle (launch, close, etc.)
- Handles window identification and switching
- Provides screenshot functionality
- Integrates with FlaUI automation

**Key Methods:**
```csharp
public Window LaunchApplication(string applicationPath, int waitTimeSeconds = 5)
public Window ConnectToApplication(string windowTitle, int waitTimeSeconds = 5)
public Window FindWindowByTitle(string titlePart)
public void TakeScreenshot(string fileName)
public void CloseApplication()
```

#### 3. **ElementHelper (Utils/ElementHelper.cs)**
- Utility methods for element interactions
- Element state checking (enabled, visible, etc.)
- Advanced interaction patterns

**Key Methods:**
```csharp
public static void ClickAndWait(AutomationElement element, int waitMs = 500)
public static bool ElementExists(AutomationElement parent, string xpath)
public static bool WaitForClickable(AutomationElement element, int timeoutMs = 10000)
public static bool IsEnabled(AutomationElement element)
public static bool IsVisible(AutomationElement element)
```

#### 4. **WaitHelper (Utils/WaitHelper.cs)**
- Synchronization utilities
- Explicit waits for various conditions
- Configurable timeouts

**Key Methods:**
```csharp
public static AutomationElement WaitForElement(Func<AutomationElement?> elementGetter, int timeoutMs = 10000)
public static bool WaitForTextChange(AutomationElement element, string expectedText, int timeoutMs = 10000)
public static bool WaitForEnabled(AutomationElement element, int timeoutMs = 10000)
public static bool WaitForVisible(AutomationElement element, int timeoutMs = 10000)
public static bool WaitForElementToDisappear(Func<AutomationElement?> elementGetter, int timeoutMs = 10000)
```

#### 5. **TestConfiguration (Config/TestConfiguration.cs)**
- Centralized configuration management
- Application paths
- Timeout settings
- Logging preferences
- Directory paths

**Configuration Methods:**
```csharp
public static string TankMasterAdminPath          // Application path
public static int DefaultTimeout                  // Default wait timeout
public static string ScreenshotDirectory          // Screenshot save path
public static bool EnableDetailedLogging          // Logging flag
```

#### 6. **BaseTest (BaseTest.cs)**
- Base class for all test classes
- Setup and teardown logic
- Logging utilities
- Driver initialization/cleanup

**Key Methods:**
```csharp
protected void LogStep(string stepDescription)
protected void LogInfo(string message)
protected void LogError(string message)
```

## Page Objects

### TankMasterMainPage (Pages/TankMasterMainPage.cs)
Represents the TankMaster Administrator main window.

**Features:**
- Server checkbox management (Tank Server, Batch Server, etc.)
- Button interactions (Processes, Stop TM, Restart TM, etc.)
- Event log access
- Server status verification
- Page load validation

**Example Usage:**
```csharp
var mainPage = new TankMasterMainPage(window);
mainPage.ClickTankServerCheckbox();
bool isRunning = mainPage.WaitForTankServerRunning();
mainPage.ClickBackupRestoreButton();
```

### WinSetupPage and TankInstallationPage
`WinSetupPage` handles the tank tree and context menus. Its `TankInstallation`
page handles installation wizard controls and installation/uninstallation dialogs.
The wizard actions use the same WinSetup window and dialog helper as before.

## Test Cases

### TankMasterApplicationTests (Tests/TankMasterApplicationTests.cs)

**Available Tests:**
1. **Test_LaunchTankMasterApplication** - Launch and verify app starts
2. **Test_VerifyAllServersAreListed** - Verify all server options are present
3. **Test_TankServerCheckboxInteraction** - Interact with Tank Server checkbox
4. **Test_UIElementsVisibilityAndState** - Check visibility and enabled state
5. **Test_TakeApplicationScreenshot** - Capture and save screenshots
6. **Test_VerifyWindowTitle** - Verify window title correctness

**Example Test:**
```csharp
[TestMethod]
public void Test_LaunchTankMasterApplication()
{
	// Arrange
	LogStep("Launch TankMaster Administrator application");
	var appPath = TestConfiguration.TankMasterAdminPath;

	// Act
	var mainWindow = Driver.LaunchApplication(appPath, waitTimeSeconds: 5);
	var mainPage = new TankMasterMainPage(mainWindow);

	// Assert
	Assert.IsTrue(mainPage.IsPageLoaded());
	LogInfo("✅ TankMaster application launched successfully");
}
```

## Running Tests

### Via Visual Studio Test Explorer
1. Open **Test Explorer** (Ctrl + E, T)
2. Select test(s) to run
3. Click **Run**

### Via Command Line
```bash
# Run all tests
dotnet test

# Run specific test class
dotnet test --filter ClassName=TMM_AutomationTests.Tests.TankMasterApplicationTests

# Run specific test
dotnet test --filter FullyQualifiedName=TMM_AutomationTests.Tests.TankMasterApplicationTests.Test_LaunchTankMasterApplication

# Run with detailed output
dotnet test -v d
```

## Configuration Setup

### Environment Variables
Set custom paths via environment variables:
```powershell
$env:TANKMASTER_ADMIN_PATH = "C:\Custom\Path\StmAdministrator.exe"
$env:DEFAULT_TIMEOUT = "15000"
$env:SCREENSHOT_DIR = "C:\MyScreenshots"
$env:ENABLE_LOGGING = "true"
```

### Default Configuration
If environment variables are not set, defaults are used:
- **TankMasterAdminPath**: `C:\Rosemount\TankMaster\Server\StmAdministrator.exe`
- **DefaultTimeout**: `10000` ms
- **ScreenshotDirectory**: `Screenshots`
- **ReportDirectory**: `Reports`

## Best Practices

### 1. Element Locators
- Use unique identifiers (AutomationId > Name > XPath)
- Keep XPath simple and maintainable
- Define locators as constants in page objects

```csharp
private const string LoginButtonXPath = "//Button[@Name='Log On']";
```

### 2. Wait Strategies
- Use explicit waits instead of Thread.Sleep
- Configure appropriate timeouts
- Wait for specific conditions (visible, enabled, text change)

```csharp
WaitHelper.WaitForElement(() => GetLoginButton(), 10000);
```

### 3. Test Organization
- One logical test per method
- Use meaningful test names
- Group related tests in a test class
- Use `[TestInitialize]` and `[TestCleanup]` for setup/teardown

### 4. Logging
- Log test steps for better debugging
- Capture screenshots on failures
- Use `LogStep`, `LogInfo`, `LogError` methods

```csharp
LogStep("Click Login button");
LogInfo("Login successful");
LogError("Login failed: Element not found");
```

### 5. Page Object Design
- One page object per window/dialog
- Encapsulate all interactions within page objects
- Never let test cases directly manipulate elements
- Use descriptive method names

```csharp
// Good
mainPage.ClickBackupRestoreButton();
mainPage.VerifyServerStatus("Tank Server", "RUNNING");

// Avoid
mainPage.FindByXPath("//Button[@Name='Backup/Restore...']").Click();
```

## Extending the Framework

### Adding a New Page Object
1. Create new class extending `BasePage`
2. Define element locators as constants
3. Implement page-specific methods
4. Add page load validation

```csharp
public class NewPage : BasePage
{
	private const string PageHeaderXPath = "//*[@Name='Page Header']";

	public NewPage(AutomationElement window) : base(window) { }

	public void SomeAction()
	{
		Click(FindByXPath(PageHeaderXPath));
	}

	protected override void WaitForPageLoad()
	{
		WaitHelper.WaitForElement(() => FindByXPath(PageHeaderXPath));
	}
}
```

### Adding New Tests
1. Add method to test class
2. Use `[TestMethod]` attribute
3. Follow Arrange-Act-Assert pattern
4. Add logging for test steps

```csharp
[TestMethod]
public void Test_YourTestName()
{
	// Arrange
	LogStep("Description of what you're testing");

	// Act
	var result = _mainPage.DoSomething();

	// Assert
	Assert.IsTrue(result);
}
```

## Troubleshooting

### Application Window Not Found
- Ensure application is installed at configured path
- Check if window title has changed
- Increase wait timeout
- Verify automation UIA provider is available

### Element Not Found
- Verify element locator (use Inspect.exe or FlaUI App Inspector)
- Wait for element to be visible before interacting
- Use more specific XPath
- Check for dynamic element IDs

### Tests Timing Out
- Increase `DefaultTimeout` in configuration
- Add explicit waits for slow operations
- Verify system resources
- Check if application is responding

## Dependencies

- **FlaUI.Core** (5.0.0) - Core automation framework
- **FlaUI.UIA3** (5.0.0) - UIA3 provider
- **FlaUI.UIA2** (5.0.0) - UIA2 provider (fallback)
- **MSTest** (4.2.3) - Test framework
- **Selenium.WebDriver** (4.15.0) - Additional utilities

## Support & Documentation

- **FlaUI Documentation**: https://github.com/FlaUI/FlaUI
- **UIA Documentation**: https://docs.microsoft.com/en-us/windows/win32/winauto/uiauto-introduction
- **MSTest Documentation**: https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-with-mstest

---

**Created**: 2026-12-08  
**Framework Version**: 1.0  
**Author**: Automation Team
