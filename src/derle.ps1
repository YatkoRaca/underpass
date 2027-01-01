# Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
# Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
# kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
# Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
# All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
# by hand or with AI tools. See LICENSE.

# Underpass derleyici. Ek kurulum istemez, Windows'un içindeki .NET derleyicisini kullanır.
param([ValidateSet('uygulama','test')]$Ne = 'uygulama', [string]$Cikti = "$(Split-Path $PSScriptRoot)\cikti")
$Kok = Split-Path $PSScriptRoot
$ErrorActionPreference = 'Stop'
$net = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$ortak = '/nologo','/optimize+','/platform:x64','/warn:4','/utf8output','/codepage:65001',"/lib:$net,$net\WPF",
         '/r:System.dll','/r:System.Core.dll','/r:System.Web.Extensions.dll','/r:Microsoft.CSharp.dll','/r:System.Management.dll','/r:PresentationCore.dll','/r:WindowsBase.dll',"/resource:$Kok\src\diller.json,diller.json"
$ekran = '/r:PresentationFramework.dll','/r:System.Xaml.dll','/r:System.Windows.Forms.dll','/r:System.Drawing.dll',
         "/resource:$Kok\src\Pencere.xaml,Pencere.xaml", "/resource:$Kok\src\Underpass.ico,Underpass.ico", "/resource:$Kok\src\bagis.json,bagis.json",
         "$Kok\src\Pencere.cs", "$Kok\src\Sahne.cs", "$Kok\src\BagisEkrani.cs", "$Kok\src\Tema.cs", "$Kok\src\Acilis.cs", "$Kok\src\Guncelleme.cs"
$motor = 'Gunluk','Dil','Yerel','Paket','Dns','Motor','Yeniden','Uygulama','Kesif','Bagis' | ForEach-Object { "$Kok\src\$_.cs" }
function Derle([string[]]$a) { & "$net\csc.exe" @ortak @a; if ($LASTEXITCODE) { throw 'Derleme hatası' } }
New-Item -ItemType Directory -Force $Cikti | Out-Null
if ($Ne -eq 'test') {
    foreach ($t in 'BirimTest','CanliTest','KapsamaTest') { Derle (@("/out:$Cikti\$t.exe", "$Kok\test\$t.cs") + $motor) }
    Derle (@("/out:$Cikti\BellekTest.exe", "$Kok\test\BellekTest.cs") + $ekran + $motor)
    Derle (@("/out:$Cikti\EkranTest.exe", "$Kok\test\EkranTest.cs") + $ekran + $motor)
} else {
    Derle (@('/target:winexe', "/out:$Cikti\Underpass.exe", "/win32manifest:$Kok\src\Underpass.manifest", "/win32icon:$Kok\src\Underpass.ico",
             "$Kok\src\Program.cs") + $ekran + $motor)
}
foreach ($d in 'WinDivert.dll','WinDivert64.sys') {
    if (-not (Test-Path "$Cikti\$d")) { Copy-Item "$Kok\windivert\$d" $Cikti }
}
Copy-Item "$Kok\windivert\LICENSE" "$Cikti\WinDivert-LICENSE.txt" -Force
Copy-Item "$Kok\LICENSE" "$Cikti\LICENSE.txt" -Force
