# Зертханалық жұмыс №13 — Регрессиялық тестілеу және үздіксіз интеграция (CI)

Негіз: №12 зертхананың Selenium UI тесттері (https://www.saucedemo.com).
Стек: C# / .NET 8, NUnit 3, Selenium 4.25, Coverlet, GitHub Actions.

## Тест жиынтықтары ([Category] атрибуты)
| Категория    | Құрамы                                                    | Іске қосу                              |
|--------------|-----------------------------------------------------------|----------------------------------------|
| `Smoke`      | OrderCalculator модульдік тесттері + TC-L01, TC-L02, TC-C01 | `dotnet test --filter "Category=Smoke"` |
| `Regression` | барлық тесттер (Login, LoginRaw, Checkout, Unit)           | `dotnet test --filter "Category=Regression"` |
| `Unit`       | тек браузерсіз модульдік тесттер                           | `dotnet test --filter "Category=Unit"` |
| `Demo`       | әдейі құлайтын скриншот тесті ([Explicit], CI-да жоқ)       | `dotnet test --filter "FullyQualifiedName~ScreenshotDemo"` |

## CI конвейері — `.github/workflows/tests.yml`
```
push / pull_request
   └─► Build + Smoke tests  (checkout → .NET 8 → restore → build → Smoke)
            └─► Full regression + coverage  (Regression + Coverlet → ReportGenerator → Artifacts)
```
CI-да Chrome автоматты түрде headless режимде, `--no-sandbox` баптауымен іске қосылады
(`CI=true` айнымалысы бойынша), 5 секундтық үзіліс өшіріледі.

## Орындау реті
1. GitHub-та жаңа репозиторий ашып, осы буманың **ішіндегісін** жіберу (`git push`).
2. Actions қойындысында бірінші жасыл іске қосуды тексеру.
3. `Lab13/4-qadam_regressiya_engizu.txt` — қатені енгізу → қызыл ❌ іске қосу.
4. `Lab13/5-qadam_tuzetu.txt` — түзету + регрессиялық тест → жасыл ✅.
5. Artifacts → `coverage-report` → `index.html` — кодты қамту есебі.

## Жергілікті іске қосу
```powershell
.\run-tests.ps1 smoke        # түтін тесттері
.\run-tests.ps1 regression   # толық регрессия + coverage
.\run-tests.ps1 unit         # браузерсіз, ~2 сек
```

## Құрылымы
```
.github/workflows/tests.yml   CI конвейері
coverlet.runsettings          coverage баптаулары
Helpers/   DriverFactory.cs, TestData.cs, OrderCalculator.cs (жаңа)
Pages/     BasePage, LoginPage, InventoryPage, CartPage, CheckoutInfo/Overview/Complete
Tests/     BaseTest, LoginTestsRaw, LoginTests, CheckoutTests, OrderCalculatorTests (жаңа),
           ScreenshotDemoTests
Lab13/     4- және 5-қадамдарға арналған дайын өзгерістер
```
