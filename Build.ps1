Set-Location -LiteralPath $PSScriptRoot
New-Item -ItemType Directory -Force -Path work | Out-Null
$compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $compiler /nologo /optimize+ /target:winexe /out:CultivationPreview.exe Preview.cs Cultivation\Store.cs Cultivation\World.cs Cultivation\View.cs
if ($LASTEXITCODE) { throw "Preview build failed" }
& $compiler /nologo /optimize+ /main:Checks /out:work\checks.exe Preview.cs Checks.cs Cultivation\World.cs Cultivation\View.cs Cultivation\Store.cs
if ($LASTEXITCODE) { throw "Checks build failed" }
.\work\checks.exe
if ($LASTEXITCODE) { throw "Checks failed" }
& $compiler /nologo /optimize+ /target:winexe /out:Launcher.exe Launcher.cs
if ($LASTEXITCODE) { throw "Launcher build failed" }
& $compiler /nologo /optimize+ /main:LauncherChecks /out:work\launcher-checks.exe Launcher.cs LauncherChecks.cs Preview.cs Cultivation\Store.cs Cultivation\World.cs Cultivation\View.cs
if ($LASTEXITCODE) { throw "Launcher checks build failed" }
.\work\launcher-checks.exe
if ($LASTEXITCODE) { throw "Launcher checks failed" }
