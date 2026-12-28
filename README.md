# Playwright .NET UI Test Automation Framework

[![CI](https://github.com/AmitabhBaidehi/PlaywrightAutomationFramework/actions/workflows/ci.yml/badge.svg)](https://github.com/AmitabhBaidehi/PlaywrightAutomationFramework/actions/workflows/ci.yml)

A production-quality, scalable UI test automation framework built with **Microsoft.Playwright**, **NUnit**, and **.NET 8**. Designed using the **Page Object Model (POM)** pattern targeting the public e-commerce showcase site [Sauce Demo](https://www.saucedemo.com).

---

## Technical Features & Highlights

- **Target Framework**: .NET 8 (`net8.0`)
- **Testing Engine**: NUnit 4 + `Microsoft.Playwright.NUnit`
- **Design Pattern**: Strict Page Object Model (POM) — no inline raw locators in test classes
- **Asynchronous Execution**: Fully `async`/`await` driven throughout the architecture
- **Explicit Auto-Waiting**: Relies on Playwright's smart auto-wait mechanisms with zero static sleeps
- **Configuration-Driven**: Centralized environment options via `appsettings.json`
- **Test Isolation**: Each test runs on a fresh browser context with zero shared mutable state
- **CI/CD Integration**: Pre-configured GitHub Actions workflow for automated pipeline runs

---

## Framework Architecture

```
PlaywrightAutomationFramework/
├── .github/
│   └── workflows/
│       └── ci.yml               # GitHub Actions CI pipeline configuration
├── src/
│   ├── Core/
│   │   ├── BaseTest.cs          # NUnit setup/teardown & browser lifecycle management
│   │   ├── BrowserFactory.cs    # Playwright browser instance launcher & context builder
│   │   └── ConfigReader.cs      # Centralized settings reader for appsettings.json
│   ├── Pages/
│   │   ├── LoginPage.cs         # POM representation of Saucedemo login page
│   │   └── DashboardPage.cs     # POM representation of post-login inventory dashboard
│   └── Tests/
│       ├── LoginTests.cs        # Authentication test suite (positive & negative cases)
│       └── DashboardTests.cs    # Navigation & product display test suite
├── appsettings.json             # Environment configuration (Base URL, Headless flag, Timeouts)
├── PlaywrightAutomationFramework.csproj
├── PlaywrightAutomationFramework.sln
├── LICENSE                       # MIT License
├── .gitignore                    # Build & Playwright output ignores
└── README.md                     # Project documentation
```

---

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [PowerShell 7+](https://learn.microsoft.com/powershell/) (pre-installed on Windows/macOS/Linux)

---

## Local Setup Instructions

1. **Clone the repository**:
   ```bash
   git clone https://github.com/AmitabhBaidehi/PlaywrightAutomationFramework.git
   cd PlaywrightAutomationFramework
   ```

2. **Restore dependencies & build the project**:
   ```bash
   dotnet build
   ```

3. **Install Playwright browser binaries**:
   ```bash
   pwsh bin/Debug/net8.0/playwright.ps1 install
   ```

---

## Executing Tests

To run all automated UI tests in sequential mode:

```bash
dotnet test
```

To run a specific test suite:

```bash
dotnet test --filter "FullyQualifiedName~LoginTests"
dotnet test --filter "FullyQualifiedName~DashboardTests"
```

To view verbose log outputs during test execution:

```bash
dotnet test --logger "console;verbosity=detailed"
```

---

## Configuration

Modify `appsettings.json` to change default target environment parameters without modifying test source code:

```json
{
  "TestSettings": {
    "BaseUrl": "https://www.saucedemo.com",
    "Headless": true,
    "DefaultTimeout": 30000.0,
    "Browser": "Chromium"
  }
}
```

---

## CI/CD Pipeline

The included GitHub Actions workflow (`.github/workflows/ci.yml`) executes on every push and pull request to `main`/`master` branches:

1. Checks out repository code
2. Sets up .NET 8 environment
3. Restores NuGet dependencies
4. Builds the solution
5. Installs Playwright Chromium binaries with system dependencies
6. Runs all NUnit test suites and publishes test results

---

## Suggested GitHub Topics

`playwright`, `dotnet`, `csharp`, `nunit`, `test-automation`, `ui-testing`, `page-object-model`, `e2e-testing`, `github-actions`

## Roadmap

- Parallel test execution & sharding in CI
- Allure / HTML trace-viewer reporting artifacts
- Additional checkout & negative-path e-commerce scenarios

## License

This project is licensed under the [MIT License](LICENSE).
