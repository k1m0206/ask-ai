param(
    [ValidateSet("x64", "ARM64")]
    [string]$Platform = "x64",

    [string]$Configuration = "Release",

    [string]$Version = "1.0.0",

    [switch]$Install
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$projectPath = Join-Path $repoRoot "src\Community.PowerToys.Run.Plugin.AskAI\Community.PowerToys.Run.Plugin.AskAI.csproj"
$binDir = Join-Path $repoRoot "src\Community.PowerToys.Run.Plugin.AskAI\bin\$Platform\$Configuration"
$distDir = Join-Path $repoRoot "dist"
$stageDir = Join-Path $distDir "stage-$Platform\AskAI"

Write-Host "Building Ask AI ($Configuration | $Platform)..." -ForegroundColor Cyan
dotnet build $projectPath -c $Configuration -p:Platform=$Platform -p:Version=$Version

if (Test-Path $stageDir) {
    Remove-Item -Recurse -Force $stageDir
}
New-Item -ItemType Directory -Force -Path $stageDir | Out-Null

# 仅打包插件自身程序集、本地化资源、plugin.json 与图标，排除 PowerToys 宿主已自带的 DLL 和调试符号
$excludePatterns = @(
    "PowerToys.*",
    "Wox.*",
    "*.pdb",
    "*.runtimeconfig.json"
)

Get-ChildItem -Path $binDir -Force | ForEach-Object {
    $name = $_.Name
    $shouldExclude = $false
    foreach ($pattern in $excludePatterns) {
        if ($name -like $pattern) {
            $shouldExclude = $true
            break
        }
    }

    if (-not $shouldExclude) {
        Copy-Item -Path $_.FullName -Destination (Join-Path $stageDir $name) -Recurse -Force
    }
}

$zipName = "AskAI-$Version-$Platform.zip"
$zipPath = Join-Path $distDir $zipName
if (Test-Path $zipPath) {
    Remove-Item -Force $zipPath
}

Compress-Archive -Path $stageDir -DestinationPath $zipPath -CompressionLevel Optimal
$hash = (Get-FileHash -Path $zipPath -Algorithm SHA256).Hash

Write-Host "Packaged: $zipPath" -ForegroundColor Green
Write-Host "SHA256:   $hash" -ForegroundColor Gray

if ($Install) {
    $pluginTargetDir = Join-Path $env:LOCALAPPDATA "Microsoft\PowerToys\PowerToys Run\Plugins\AskAI"
    if (Test-Path $pluginTargetDir) {
        Remove-Item -Recurse -Force $pluginTargetDir
    }
    New-Item -ItemType Directory -Force -Path $pluginTargetDir | Out-Null
    Copy-Item -Path (Join-Path $stageDir "*") -Destination $pluginTargetDir -Recurse -Force
    Write-Host "Installed to: $pluginTargetDir" -ForegroundColor Green
    Write-Host "Restart PowerToys to load or refresh the Ask AI plugin." -ForegroundColor Yellow
}
