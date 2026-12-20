Set-Location -LiteralPath $PSScriptRoot
New-Item -ItemType Directory -Force -Path work | Out-Null
$compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $compiler /nologo /optimize+ /target:winexe /out:CultivationPreview.exe Preview.cs Cultivation\World.cs Cultivation\View.cs
if ($LASTEXITCODE) { throw "Preview build failed" }
& $compiler /nologo /optimize+ /main:Checks /out:work\checks.exe Preview.cs Checks.cs Cultivation\World.cs Cultivation\View.cs
if ($LASTEXITCODE) { throw "Checks build failed" }
.\work\checks.exe
if ($LASTEXITCODE) { throw "Checks failed" }
