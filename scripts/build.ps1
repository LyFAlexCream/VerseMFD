# VerseMFD Bridge 一键构建（Windows）
# 产物：dist\VerseMFD-Bridge.exe（单文件，自包含 .NET 8 运行时 + 内嵌桥接引擎）
#
# 用法：
#   powershell -ExecutionPolicy Bypass -File scripts\build.ps1
#   powershell -ExecutionPolicy Bypass -File scripts\build.ps1 -NodeExe "C:\Program Files\nodejs\node.exe"
#
# 依赖：.NET 8 SDK、Node.js（npm）、Python 3（均需在 PATH 中）
param(
    [string]$NodeExe = "",
    [string]$NodeVersion = "v24.14.1"
)
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    # 1) 桥接生产依赖
    if (-not (Test-Path "bridge\node_modules")) {
        Write-Host "[1/4] npm install --omit=dev (bridge/)"
        Push-Location "bridge"; npm install --omit=dev; Pop-Location
    }

    # 2) Node 运行时（node.exe）
    if (-not $NodeExe) {
        $NodeExe = Join-Path $root "runtime\node.exe"
        if (-not (Test-Path $NodeExe)) {
            $dir = Join-Path $root "runtime"
            New-Item -ItemType Directory -Force -Path $dir | Out-Null
            $url = "https://nodejs.org/dist/$NodeVersion/node-$NodeVersion-win-x64.zip"
            Write-Host "[2/4] 下载 Node.js $NodeVersion (win-x64) ..."
            $zip = Join-Path $env:TEMP "node-$NodeVersion-win-x64.zip"
            $ext = Join-Path $env:TEMP "node-$NodeVersion-ext"
            Invoke-WebRequest -Uri $url -OutFile $zip -UseBasicParsing
            if (Test-Path $ext) { Remove-Item $ext -Recurse -Force }
            Expand-Archive -Path $zip -DestinationPath $ext -Force
            Copy-Item (Join-Path $ext "node-$NodeVersion-win-x64\node.exe") $NodeExe -Force
        }
    }

    # 3) 载荷 payload.zip
    Write-Host "[3/4] make-payload.py"
    python scripts\make-payload.py --node $NodeExe

    # 4) 发布单文件 exe
    Write-Host "[4/4] dotnet publish"
    dotnet publish VerseMFD-Bridge.csproj -c Release -r win-x64 --self-contained true `
        -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
        -p:EnableCompressionInSingleFile=true -o dist
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed" }
    Write-Host "完成：$root\dist\VerseMFD-Bridge.exe"
}
finally {
    Pop-Location
}
