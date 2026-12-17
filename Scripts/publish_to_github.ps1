[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$RepositoryUrl
)

$ErrorActionPreference = 'Stop'
$RepoRoot = Split-Path -Parent $PSScriptRoot
Set-Location $RepoRoot

function Invoke-Git {
    param([Parameter(ValueFromRemainingArguments = $true)][string[]]$GitArgs)
    & git @GitArgs
    if ($LASTEXITCODE -ne 0) {
        throw "Команда git завершилась с ошибкой: git $($GitArgs -join ' ')"
    }
}

if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    throw 'Git не найден. Установите Git for Windows.'
}

$existing = & git remote get-url origin 2>$null
if ($LASTEXITCODE -eq 0 -and $existing) {
    $current = ($existing -join '').Trim().TrimEnd('/').ToLowerInvariant() -replace '\.git$',''
    $requested = $RepositoryUrl.Trim().TrimEnd('/').ToLowerInvariant() -replace '\.git$',''
    if ($current -ne $requested) {
        throw "Remote origin уже настроен на другой репозиторий: $existing`nОжидался: $RepositoryUrl"
    }
    Write-Host "Remote origin уже настроен правильно: $existing"
}
else {
    Invoke-Git remote add origin $RepositoryUrl
    Write-Host "Добавлен remote origin: $RepositoryUrl"
}

$branches = & git branch --list main dev
if ($LASTEXITCODE -ne 0) { throw 'Не удалось проверить локальные ветки.' }
$branchText = $branches -join "`n"
foreach ($required in @('main','dev')) {
    if ($branchText -notmatch "(?m)^\*?\s*$([regex]::Escape($required))\s*$") {
        throw "Локальная ветка '$required' не найдена. Создайте/получите её перед публикацией."
    }
}

Write-Host "Проверяю удалённые ветки..."
Invoke-Git push -u origin main
Invoke-Git push -u origin dev

Write-Host 'Готово: локальные ветки main и dev отправлены на GitHub.'
