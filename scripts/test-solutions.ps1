$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
dotnet test --solution DotNetMastery.slnx --configuration Release -p:CourseMode=Solution --nologo @args
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
