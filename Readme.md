# ParabankNew Automated Testing Suite

This repository contains automated UI tests for the **Parabank** demo banking application.  
It uses modern test automation tools to validate login and registration functionality.

---

##  Technology Stack
- **.NET 8**
- **NUnit** – test runner
- **SpecFlow/Reqnroll** – BDD scenarios
- **Playwright for .NET** – browser automation
- **Allure** – reporting

---

##  Project Structure
- `Features/` → SpecFlow `.feature` files (Login, Registration scenarios)
- `Pages/` → Page Object classes (`LoginPage.cs`, `RegisterPage.cs`)
- `Hooks/` → Test hooks (`Hooks.cs`, `AllureHooks.cs`)
- `Tests/` → NUnit test classes (`LoginTests.cs`, `RegistrationTests.cs`)

---

##  Setup Instructions

### 1. Prerequisites
- Install [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- Install [Node.js](https://nodejs.org/) (required by Playwright)
- Install [Allure CLI](https://docs.qameta.io/allure/) and add it to your system PATH

### 2. Clone the repository
```bash
git clone <https://github.com/subhramsahoo-7/ParabankNew.git>
cd ParabankNew

3. Restore dependencies
  dotnet restore

4. Install Playwright browsers
  Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
  powershell bin\Debug\net8.0\playwright.ps1 install

Running Tests
Run all tests:
dotnet test
Run with detailed output:
dotnet test -v n


Generating Allure Report
- After tests run, results are saved in:
bin\Debug\net8.0\allure-results
- Generate and serve the report:
allure serve bin\Debug\net8.0\allure-results
- The report will open in your browser showing:
-  Passed tests (green)
-  Failed tests (yellow/red)
-  Skipped tests (grey)

Test Coverage
Currently implemented:
- Login Tests
- Valid login
- Invalid login
- Registration Tests
- Valid registration
- Invalid registration
Notes 
- Always run dotnet build before dotnet test.
- Use tags (@login, @registration) in .feature files for grouping in Allure.





