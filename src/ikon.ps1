# Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
# Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
# kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
# Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
# All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
# by hand or with AI tools. See LICENSE.

# Underpass.ico üretir: duvarın altından geçen yol.
Add-Type -AssemblyName System.Drawing
$parca = foreach ($b in 16,20,24,32,48,64,256) {
    $bmp = New-Object Drawing.Bitmap $b,$b; $g = [Drawing.Graphics]::FromImage($bmp); $g.SmoothingMode = 'AntiAlias'; $g.ScaleTransform($b/64, $b/64)
    $y = New-Object Drawing.Drawing2D.GraphicsPath
    $y.AddArc(2,2,28,28,180,90); $y.AddArc(34,2,28,28,270,90); $y.AddArc(34,34,28,28,0,90); $y.AddArc(2,34,28,28,90,90); $y.CloseFigure()
    $g.FillPath((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(11,92,194))), $y)
    $k = New-Object Drawing.SolidBrush ([Drawing.Color]::White)
    $g.FillRectangle($k,25,10,14,24)
    $p = New-Object Drawing.Pen $k.Color,7; $p.LineJoin = 'Round'
    $g.DrawLines($p, [Drawing.PointF[]]@((New-Object Drawing.PointF 7,28),(New-Object Drawing.PointF 14,28),(New-Object Drawing.PointF 24,46),(New-Object Drawing.PointF 40,46),(New-Object Drawing.PointF 50,28),(New-Object Drawing.PointF 57,28)))
    $m = New-Object IO.MemoryStream; $bmp.Save($m,'Png'); $g.Dispose(); $bmp.Dispose(); ,@($b,$m.ToArray())
}
$w = New-Object IO.BinaryWriter ([IO.File]::Create("$PSScriptRoot\Underpass.ico"))
$w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]$parca.Count); $o = 6 + 16*$parca.Count
foreach ($x in $parca) { $n=[byte]($x[0] % 256); $w.Write($n); $w.Write($n); $w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]32); $w.Write([uint32]$x[1].Length); $w.Write([uint32]$o); $o += $x[1].Length }
foreach ($x in $parca) { $w.Write([byte[]]$x[1]) }
$w.Close()
