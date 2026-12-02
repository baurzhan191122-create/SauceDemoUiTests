# Тест жиынтықтарын жергілікті іске қосу.
#   .\run-tests.ps1              — барлық тесттер + TRX/HTML есеп
#   .\run-tests.ps1 smoke        — тек түтін тесттері (Category=Smoke)
#   .\run-tests.ps1 regression   — толық регрессия + coverage (CI сияқты)
#   .\run-tests.ps1 unit         — тек модульдік тесттер (браузерсіз)
param([string]$Suite = "all")

$env:DEMO_PAUSE = "0"

switch ($Suite) {
    "smoke"      { dotnet test --filter "Category=Smoke" --logger "trx;LogFileName=smoke.trx" --results-directory TestResults }
    "unit"       { dotnet test --filter "Category=Unit" }
    "regression" { dotnet test --filter "Category=Regression" --settings coverlet.runsettings --collect:"XPlat Code Coverage" --logger "trx;LogFileName=regression.trx" --logger "html;LogFileName=regression.html" --results-directory TestResults }
    default      { dotnet test --logger "trx;LogFileName=results.trx" --logger "html;LogFileName=report.html" --results-directory TestResults }
}
Write-Host "Есептер: TestResults\ | Скриншоттар: bin\Debug\net8.0\Screenshots"
