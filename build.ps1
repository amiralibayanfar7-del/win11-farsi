$ErrorActionPreference = "Stop"

$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) {
    throw "csc.exe not found at $csc"
}

$wpfDir = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"
$fxDir  = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"

New-Item -ItemType Directory -Force -Path "$PSScriptRoot\dist" | Out-Null

$outExe = "$PSScriptRoot\dist\Win11Farsi.exe"

& $csc `
    /nologo `
    /target:winexe `
    /optimize+ `
    /platform:anycpu `
    /out:$outExe `
    /reference:"$wpfDir\PresentationFramework.dll" `
    /reference:"$wpfDir\PresentationCore.dll" `
    /reference:"$wpfDir\WindowsBase.dll" `
    /reference:"$fxDir\System.Xaml.dll" `
    /reference:"$fxDir\System.Web.Extensions.dll" `
    /reference:"$fxDir\System.Windows.Forms.dll" `
    /reference:"$fxDir\System.Drawing.dll" `
    "$PSScriptRoot\src\Win32Interop.cs" `
    "$PSScriptRoot\src\PersianData.cs" `
    "$PSScriptRoot\src\ThemePalette.cs" `
    "$PSScriptRoot\src\WallpaperWindow.cs" `
    "$PSScriptRoot\src\Panels.cs" `
    "$PSScriptRoot\src\MainBarWindow.cs" `
    "$PSScriptRoot\src\Program.cs"

if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed with exit code $LASTEXITCODE"
}

Write-Host "Built successfully: $outExe"
