# 编译单文件安装向导 stub，并把 10 套模板各渲染一张预览图
# 用法：powershell -ExecutionPolicy Bypass -File tools\preview_templates.ps1 [-AppName 优幕] [-Version 1.0.6]

param(
    [string]$AppName = "优幕",
    [string]$Version = "1.0.6"
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$build = Join-Path $root 'build'
New-Item -ItemType Directory -Force -Path $build | Out-Null

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $csc /nologo /target:winexe /platform:anycpu /codepage:65001 /optimize+ `
    "/out:$build\stub.exe" "/win32manifest:$root\assets\stub.manifest" `
    /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
    "$root\src\stub\Stub.cs" "$root\src\common\Json.cs" "$root\src\common\Wizard.cs"
if ($LASTEXITCODE -ne 0) { throw 'stub 编译失败' }

$stubLen = (Get-Item "$build\stub.exe").Length
0..9 | ForEach-Object {
    $t = $_
    $cfg = '{"name":"' + $AppName + '","version":"' + $Version + '","exe":"' + $AppName + '.exe","dirName":"' + $AppName + '","template":' + $t + ',"allowChangeDir":true,"desktopShortcut":true,"menuShortcut":true,"autoLaunch":true,"autoOverwrite":true,"appId":"{A1B2C3D4-0000-0000-0000-00000000000' + $t + '}"}'
    $exe = "$build\t$t.exe"
    Copy-Item "$build\stub.exe" $exe -Force
    $bytes = [Text.Encoding]::UTF8.GetBytes($cfg)
    $fs = [IO.File]::Open($exe, 'Append', 'Write')
    try {
        $fs.Write($bytes, 0, $bytes.Length)
        $tail = [Text.Encoding]::ASCII.GetBytes('YMWIZ001') +
            [BitConverter]::GetBytes([Int64]$stubLen) +
            [BitConverter]::GetBytes([Int64]$bytes.Length) +
            [BitConverter]::GetBytes([Int64]($stubLen + $bytes.Length)) +
            [BitConverter]::GetBytes([Int64]0)
        $fs.Write($tail, 0, 40)
    } finally { $fs.Dispose() }
    & $exe "--render=$build\t$t.png" | Out-Null
}

Write-Host '预览图已生成：'
Get-ChildItem "$build\t*.png" | ForEach-Object { Write-Host ('  ' + $_.FullName) }
