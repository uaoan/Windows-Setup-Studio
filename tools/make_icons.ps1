# 生成制作器图标（assets\builder.ico）
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$root = Split-Path -Parent $PSScriptRoot
$png = Join-Path $root 'assets\builder-256.png'
$ico = Join-Path $root 'assets\builder.ico'

$size = 256
$bmp = New-Object Drawing.Bitmap $size, $size
$g = [Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = 'AntiAlias'
$g.Clear([Drawing.Color]::Transparent)

$rect = New-Object Drawing.Rectangle 8, 8, 240, 240
$path = New-Object Drawing.Drawing2D.GraphicsPath
$path.AddArc($rect.X, $rect.Y, 48, 48, 180, 90)
$path.AddArc($rect.Right - 48, $rect.Y, 48, 48, 270, 90)
$path.AddArc($rect.Right - 48, $rect.Bottom - 48, 48, 48, 0, 90)
$path.AddArc($rect.X, $rect.Bottom - 48, 48, 48, 90, 90)
$path.CloseFigure()
$brush = New-Object Drawing.Drawing2D.LinearGradientBrush $rect, ([Drawing.Color]::FromArgb(59,130,246)), ([Drawing.Color]::FromArgb(14,116,255)), 45
$g.FillPath($brush, $path)

# 白色向下箭头 + 托盘
$pen = New-Object Drawing.Pen ([Drawing.Color]::White), 14
$g.DrawLine($pen, 128, 62, 128, 150)
$pts = @((New-Object Drawing.Point 100,128),(New-Object Drawing.Point 156,128),(New-Object Drawing.Point 128,166))
$g.FillPolygon((New-Object Drawing.SolidBrush ([Drawing.Color]::White)), $pts)
$pen2 = New-Object Drawing.Pen ([Drawing.Color]::White), 12
$g.DrawLine($pen2, 78, 196, 178, 196)
$g.Dispose()

$bmp.Save($png, [Drawing.Imaging.ImageFormat]::Png)

# PNG → ICO（单张 256，PNG 压缩）
$pngBytes = [IO.File]::ReadAllBytes($png)
$ms = New-Object IO.MemoryStream
$bw = New-Object IO.BinaryWriter($ms)
$bw.Write([UInt16]0); $bw.Write([UInt16]1); $bw.Write([UInt16]1)
$bw.Write([Byte]0); $bw.Write([Byte]0); $bw.Write([Byte]0); $bw.Write([Byte]0)
$bw.Write([UInt16]1); $bw.Write([UInt16]32)
$bw.Write([UInt32]$pngBytes.Length); $bw.Write([UInt32]22)
$bw.Write($pngBytes)
$bw.Flush()
[IO.File]::WriteAllBytes($ico, $ms.ToArray())
$bw.Dispose(); $ms.Dispose(); $bmp.Dispose()

Write-Host "图标已生成：$ico"
