#!/usr/bin/env pwsh
Write-Host "Building and running CleanSlate Framework..."
Set-Location -Path "src\CleanSlate.UI"
dotnet run --configuration Release
Read-Host "Press Enter to continue..."