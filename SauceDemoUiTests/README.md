# Зертханалық жұмыс №12 — UI тестілеуді автоматтандыру (Selenium WebDriver)

Тестіленетін сайт: https://www.saucedemo.com  
Стек: C# / .NET 8, NUnit 3, Selenium.WebDriver 4.25, Selenium.Support 4.25, Google Chrome.

## Талаптар
1. .NET 8 SDK — https://dotnet.microsoft.com/download (тексеру: `dotnet --version`)
2. Google Chrome (chromedriver-ді Selenium Manager өзі жүктейді)
3. VS Code + **C# Dev Kit** кеңейтімі

## Іске қосу
```bash
dotnet restore
dotnet test                                   # барлық тесттер
dotnet test --filter "Category=Login"         # тек кіру тесттері
dotnet test --filter "Category=Checkout"      # тек тапсырыс
dotnet test --logger "html;LogFileName=report.html" --results-directory TestResults   # HTML есеп
```
Немесе VS Code: `Ctrl+Shift+P → Tasks: Run Test Task`, не сол жақтағы **Testing** (колба) панелі.

Терезесіз режим: `HEADLESS=1 dotnet test` (PowerShell: `$env:HEADLESS="1"; dotnet test`).

Скриншотты көрсету: `dotnet test --filter "FullyQualifiedName~ScreenshotDemo"` —
тест әдейі құлайды, сурет `bin/Debug/net8.0/Screenshots/` бумасына сақталады.

## Құрылымы
```
Helpers/   DriverFactory.cs, TestData.cs
Pages/     BasePage, LoginPage, InventoryPage, CartPage,
           CheckoutInfoPage, CheckoutOverviewPage, CheckoutCompletePage
Tests/     BaseTest ([SetUp]/[TearDown] + скриншот), LoginTestsRaw (Page Object-ке дейін),
           LoginTests, CheckoutTests, ScreenshotDemoTests
```
