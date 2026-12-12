$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw 'Install the .NET 8 SDK and Visual Studio 2022 ASP.NET and web development workload.' }
Write-Host 'Restoring and building AgriConnect...' -ForegroundColor Green
dotnet build .\AgriConnect.sln
if ($LASTEXITCODE -ne 0) { throw 'Build failed. Check the output above.' }
$apps = @('Farmer.Api','Supplier.Api','Officer.Api','Admin.Api','Mvc')
$running = @()
try {
 foreach ($app in $apps) {
  $project = Join-Path $PSScriptRoot "AgriConnect.$app\AgriConnect.$app.csproj"
  $running += Start-Process dotnet -ArgumentList @('run','--no-build','--project',('"'+$project+'"')) -PassThru
 }
 $ready = $false
 for ($i = 0; $i -lt 60; $i++) {
  $ready = $true
  foreach ($port in 5101,5102,5103,5104) { try { Invoke-RestMethod "http://localhost:$port/health" -TimeoutSec 2 | Out-Null } catch { $ready = $false } }
  try { Invoke-WebRequest 'http://localhost:5100/' -UseBasicParsing -TimeoutSec 2 | Out-Null } catch { $ready = $false }
  if ($ready) { break }; Start-Sleep -Seconds 1
 }
 if ($ready) { Start-Process 'http://localhost:5100'; Write-Host 'Ready: http://localhost:5100' -ForegroundColor Green } else { Write-Warning 'Startup checks failed. Review the service windows for SQL Server, ports or other startup errors.' }
 Read-Host 'Press Enter to stop the services'
} finally { foreach ($proc in $running) { if (-not $proc.HasExited) { taskkill /PID $proc.Id /T /F | Out-Null } } }
