# Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
# Free to use. You are welcome to share the official package and to read the code.
# Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

param([ValidateSet('app','test')]$Target = 'app', [string]$Output = "$(Split-Path $PSScriptRoot)\build")
$Root = Split-Path $PSScriptRoot
$ErrorActionPreference = 'Stop'
$net = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$common = '/nologo','/optimize+','/platform:x64','/warn:4','/utf8output','/codepage:65001',"/lib:$net,$net\WPF",
          '/r:System.dll','/r:System.Core.dll','/r:System.Web.Extensions.dll','/r:Microsoft.CSharp.dll','/r:System.Management.dll','/r:PresentationCore.dll','/r:WindowsBase.dll',"/resource:$Root\src\languages.json,languages.json"
$screen = '/r:PresentationFramework.dll','/r:System.Xaml.dll','/r:System.Windows.Forms.dll','/r:System.Drawing.dll',
          "/resource:$Root\src\MainWindow.xaml,MainWindow.xaml", "/resource:$Root\src\Underpass.ico,Underpass.ico", "/resource:$Root\src\donation.json,donation.json",
          "$Root\src\MainWindow.cs", "$Root\src\Scene.cs", "$Root\src\DonationScreen.cs", "$Root\src\Theme.cs", "$Root\src\Startup.cs", "$Root\src\Updates.cs"
$engine = 'Log','Language','Native','Packet','Dns','Engine','Restarter','App','Discovery','Donation' | ForEach-Object { "$Root\src\$_.cs" }
function Build([string[]]$a) { & "$net\csc.exe" @common @a; if ($LASTEXITCODE) { throw 'Build failed' } }
New-Item -ItemType Directory -Force $Output | Out-Null
if ($Target -eq 'test') {
    foreach ($t in 'UnitTest','LiveTest','CoverageTest') { Build (@("/out:$Output\$t.exe", "$Root\test\$t.cs") + $engine) }
    Build (@("/out:$Output\MemoryTest.exe", "$Root\test\MemoryTest.cs") + $screen + $engine)
    Build (@("/out:$Output\ScreenTest.exe", "$Root\test\ScreenTest.cs") + $screen + $engine)
} else {
    Build (@('/target:winexe', "/out:$Output\Underpass.exe", "/win32manifest:$Root\src\Underpass.manifest", "/win32icon:$Root\src\Underpass.ico",
             "$Root\src\Program.cs") + $screen + $engine)
}
foreach ($d in 'WinDivert.dll','WinDivert64.sys') {
    if (-not (Test-Path "$Output\$d")) { Copy-Item "$Root\windivert\$d" $Output }
}
Copy-Item "$Root\windivert\LICENSE" "$Output\WinDivert-LICENSE.txt" -Force
Copy-Item "$Root\LICENSE" "$Output\LICENSE.txt" -Force
