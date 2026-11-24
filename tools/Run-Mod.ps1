$ErrorActionPreference = 'Stop'
$projectDir = Split-Path -Parent $PSScriptRoot
$project = Join-Path $projectDir 'MoreChemicalExpansions.csproj'
$config = Join-Path $projectDir 'GameDir.txt'
$gameDir = if (Test-Path -LiteralPath $config -PathType Leaf) { [IO.File]::ReadAllText($config).Trim() }
if ([string]::IsNullOrWhiteSpace($gameDir) -or
    !(Test-Path -LiteralPath (Join-Path $gameDir 'Probably Stolen.exe') -PathType Leaf) -or
    !(Test-Path -LiteralPath (Join-Path $gameDir 'Probably Stolen_Data\Managed\Assembly-CSharp.dll') -PathType Leaf)) {
    throw "在 $config 中填写游戏安装目录的完整路径。"
}

$gameExe = Join-Path $gameDir 'Probably Stolen.exe'
if (Get-Process -Name 'Probably Stolen' -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $gameExe }) {
    throw '需要退出正在运行的游戏。'
}

& dotnet msbuild $project -t:Deploy -p:Configuration=Release -nologo
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "$gameExe RUNNING"
Start-Process -FilePath $gameExe -WorkingDirectory $gameDir
