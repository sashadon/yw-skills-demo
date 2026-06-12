# YW Skills Demo - C# Test Automation

## What Is This?

A simple test automation project in C# using Reqnroll (BDD framework) and Selenium. It automates a DuckDuckGo search and verifies the results load.

**Why?** To demonstrate I understand test automation fundamentals: BDD, Page Object Model, and Selenium.


## What The Test Does

1. Opens Chrome
2. Goes to DuckDuckGo
3. Searches for "test automation"
4. Checks if results display
5. Closes browser


## Project Structure

YWSkillsDemo/
├── Features/
│   └── SearchFeature.feature          # Test scenario (written in plain English)
├── Pages/
│   ├── BasePage.cs                    # Reusable for browser
│   └── DuckDuckGoPage.cs              # DuckDuckGo-specific code
├── StepDefinitions/
│   └── SearchStepDefinitions.cs       # Connects features to code
├── Hooks/
│   └── TestHooks.cs                   # Browser setup
├── YWSkillsDemo.csproj                # Project dependencies
└── reqnroll.config
```

**Why split it up like this?**
- Features = What we're testing (readable to anyone)
- Pages = Where elements are and how to interact
- Steps = How features connect to code
- Hooks = Browser management

If DuckDuckGo changes their HTML, I only update `DuckDuckGoPage.cs`. The test scenario stays the same.


## Key Things I Did

### 1. Page Object Model (POM)
Instead of scattering selectors everywhere, I put them in one place:

```csharp
// DuckDuckGoPage.cs
private By searchInput = By.Name("q");
private By searchButton = By.XPath("//button[@type='submit']");

public void PerformSearch(string searchTerm)
{
    SendKeys(searchInput, searchTerm);
    Click(searchButton);
}
```

Easier to maintain. If a selector breaks, fix it once.

### 2. BDD with Reqnroll
Tests are written in plain English:

```gherkin
Scenario: Search for a term on DuckDuckGo
  Given I navigate to the DuckDuckGo home page
  When I search for "test automation"
  Then the search results should display
```

Anyone can read this. No code knowledge needed.

### 3. Explicit Waits
Instead of `Thread.Sleep(5000)` (always wait 5 seconds), I use:

```csharp
protected IWebElement FindElement(By locator)
{
    return wait.Until(d => d.FindElement(locator));
}
```

This waits **up to 15 seconds** but stops the moment the element appears. Tests are faster AND more reliable.

### 4. Error Handling
When things fail, clear messages help debug:

```csharp
catch (TimeoutException)
{
    throw new Exception($"Element not found: {locator}");
}
```

## How It Works (Flow)

1. **TestHooks** starts Chrome
2. **Step Definitions** call page methods
3. **DuckDuckGoPage** talks to Selenium
4. **BasePage** handles common stuff (wait, click, type, etc)
5. **TestHooks** closes Chrome

Simple chain. Each layer has one job.


## How to Run This

### Prerequisites
- Visual Studio
- .NET 10.0 SDK
- Chrome browser

### Steps
1. Clone repo
2. Open `YWSkillsDemo.csproj` in Visual Studio
3. **Build → Build Solution**
4. **Test → Test Explorer → Run**
5. Watch Chrome open, search, close


## What I Learned

- C# syntax (classes, inheritance, exceptions)
- Reqnroll and BDD approach
- Selenium WebDriver basics
- How to structure automation code properly
- Explicit waits vs hard sleeps
- Why POM matters (maintainability)


## If I Were to Extend This

- Add more search scenarios
- Test other websites (same pattern)
- Add screenshots on failure
- Run tests in parallel
- Add CI/CD (GitHub Actions)

The structure makes this easy because everything's already separated.


## The Problem I Solved

**Challenge:** DuckDuckGo's HTML isn't straightforward. Some selectors don't have IDs.

**Solution:** Used `By.Name("q")` for search input and XPath for button. Added proper waits so the page had time to load.


## Why This Approach?

**Readable:** Tests are in English, not buried in code.

**Maintainable:** UI changes? Update one page object file.

**Scalable:** Add 10 more tests? Reuse pages and steps. No duplication.

**Reliable:** Explicit waits mean tests don't fail because timing was off.


## GitHub Repo

`https://github.com/sashadon/yw-skills-demo`

Clone it, run it, it works. That's it.


**Built to show I understand test automation fundamentals.**