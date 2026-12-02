# Барлық тесттерді іске қосып, TRX және HTML есептерін TestResults бумасына жазады
dotnet test --logger "trx;LogFileName=results.trx" --logger "html;LogFileName=report.html" --results-directory TestResults
Write-Host "Есеп: TestResults\report.html | Скриншоттар: bin\Debug\net8.0\Screenshots"
