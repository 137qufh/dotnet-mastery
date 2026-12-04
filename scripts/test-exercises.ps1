$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
dotnet test --solution DotNetMastery.slnx --configuration Release -p:CourseMode=Exercise --nologo @args
exit $LASTEXITCODE
