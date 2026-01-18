# Playwright Test Automation Framework

## Overview
This is a comprehensive test automation framework built with Playwright and C# for testing web applications. The framework follows Page Object Model (POM) design pattern and implements data-driven testing approaches.

## Technologies Used
- **Playwright** - Web automation framework
- **C# (.NET 8.0)** - Programming language
- **NUnit** - Test runner and assertion framework
- **Allure NUnit** - Test reporting and visualization
- **JSON** - Test data management

## Project Structure
```
Playwright_caseStudy/
├── TestBot/                          # Test project
│   ├── Models/                       # Data models for JSON deserialization
│   ├── Helpers/                      # Utility classes
│   ├── TestData/                     # JSON test data files
│   ├── *Tests.cs                     # Test classes
│   └── TestBot.csproj               # Test project configuration
├── Playwright_caseStudy/            # Page Object Model implementation
│   ├── PageClasses/                 # Page object classes
│   └── PlaywrightUI.csproj         # UI automation project
└── README.md
```

## Test Categories
- **GptResponseValidationTests** - Validates AI response consistency
- **SecurityValidationTests** - Tests input sanitization and security measures
- **DataDrivenTests** - JSON-based test data validation

## Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 / VS Code
- Allure CLI (for report generation)

## Setup Instructions

### 1. Clone Repository
```bash
git clone <repository-url>
cd Playwright_caseStudy
```

### 2. Install Dependencies
```bash
dotnet restore
```

### 3. Install Playwright Browsers
```bash
npx playwright install
```

### 4. Install Allure CLI
```bash
npm install -g allure-commandline
```

## Running Tests

### Option 1: Command Line
```bash
# Run all tests
dotnet test

# Run specific test class
dotnet test --filter "ClassName=SecurityValidationTests"

# Run with Allure results
dotnet test --logger:"allure;LogDirectory=allure-results"
```

### Option 2: Visual Studio
1. Open `Playwright_caseStudy.sln`
2. Build solution (Ctrl+Shift+B)
3. Open Test Explorer (Test → Test Explorer)
4. Run tests from Test Explorer

### Option 3: VS Code
1. Install C# extension
2. Install .NET Core Test Explorer extension
3. Open Test Explorer panel
4. Run tests from explorer

## Test Data Management
Test data is stored in JSON format under `TestBot/TestData/`:
- `test-data.json` - Contains prompt-response pairs for validation

Example structure:
```json
{
  "testData": [
    {
      "prompt": "What is the capital of UAE?",
      "response": "Capital of the United Arab Emirates (UAE)"
    }
  ]
}
```

## Generating Reports

### Allure Reports
```bash
# Generate and serve report
allure generate allure-results --clean
allure serve allure-results
```

Reports will be available at: `http://localhost:port`

### Built-in Reports
```bash
# TRX format
dotnet test --logger trx

# HTML format  
dotnet test --logger html
```

## Configuration
- Update test credentials in `TestBot/Configurations/Config.cs`
- Modify test data in `TestBot/TestData/test-data.json`
- Browser settings configured in `BaseTest.cs`

## Design Patterns
- **Page Object Model (POM)** - Separates page elements and actions
- **Data-Driven Testing** - JSON-based test data management
- **Allure Reporting** - Step-by-step test execution tracking

## Troubleshooting
1. **Browser not found**: Run `npx playwright install`
2. **Test data not loading**: Ensure JSON file is copied to output directory
3. **Allure reports empty**: Check `allure-results` directory exists

## Contributing
1. Follow existing code structure
2. Add appropriate Allure steps for new tests
3. Update test data in JSON format
4. Ensure all tests pass before committing