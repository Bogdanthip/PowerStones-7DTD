[CmdletBinding()]
param(
    [Parameter(Mandatory = $false)]
    [string]$Message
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

function Get-GitOutput {
    param([Parameter(ValueFromRemainingArguments = $true)][string[]]$GitArgs)
    $result = & git @GitArgs
    if ($LASTEXITCODE -ne 0) {
        throw "Не удалось выполнить: git $($GitArgs -join ' ')"
    }
    return ($result -join "`n").Trim()
}

Write-Host ""
Write-Host "=== PowerStones: отправка проверенных изменений в dev ===" -ForegroundColor Cyan
Write-Host "Папка проекта: $RepoRoot"

if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    throw "Git не найден. Установи Git for Windows."
}

$inside = Get-GitOutput rev-parse --is-inside-work-tree
if ($inside -ne "true") { throw "Эта папка не является Git-репозиторием." }

$expectedRemote = "https://github.com/Thip-s-Devs/PowerStones-7DTD.git"
$remote = Get-GitOutput remote get-url origin
$normalize = { param($u) $u.Trim().TrimEnd('/').ToLowerInvariant() -replace '\.git$','' }
if ((& $normalize $remote) -ne (& $normalize $expectedRemote)) {
    throw "Remote origin указывает не на ожидаемый репозиторий.`nТекущий: $remote`nОжидаемый: $expectedRemote"
}

$branch = Get-GitOutput branch --show-current
if ($branch -ne "dev") {
    throw "Сейчас выбрана ветка '$branch'. Переключись на dev и запусти скрипт снова. Ничего не отправлено."
}

if (-not $Message) {
    $Message = Read-Host "Коротко опиши изменения (например: Баланс камней и исправление изучения)"
}
$Message = $Message.Trim()
if ([string]::IsNullOrWhiteSpace($Message)) {
    throw "Сообщение коммита не может быть пустым."
}

Write-Host "`n1/5 Проверяю связь с GitHub..." -ForegroundColor Yellow
Invoke-Git fetch origin dev

$localHead = Get-GitOutput rev-parse HEAD
$remoteHead = Get-GitOutput rev-parse origin/dev

& git merge-base --is-ancestor origin/dev HEAD
$remoteIsAncestor = ($LASTEXITCODE -eq 0)

if (-not $remoteIsAncestor) {
    & git merge-base --is-ancestor HEAD origin/dev
    $localIsAncestor = ($LASTEXITCODE -eq 0)
    if ($localIsAncestor) {
        throw "Ветка dev на GitHub содержит новые коммиты. Сначала выполни: git pull --ff-only origin dev`nЗатем повтори запуск."
    }
    throw "Локальная dev и origin/dev разошлись. Автоматическое слияние не выполнялось. Сначала нужно безопасно разобраться с историей."
}

Write-Host "`n2/5 Добавляю изменения проекта..." -ForegroundColor Yellow
Invoke-Git add -A

$staged = Get-GitOutput diff --cached --name-only
if ([string]::IsNullOrWhiteSpace($staged)) {
    Write-Host "Нет новых изменений для коммита. GitHub не изменён." -ForegroundColor Green
    exit 0
}

Write-Host "`nФайлы, которые попадут в коммит:" -ForegroundColor Cyan
$staged -split "`n" | ForEach-Object { Write-Host "  $_" }

Write-Host "`nКраткая статистика:"
Invoke-Git diff --cached --stat

Write-Host "`n3/5 Проверь список выше. В коммит попадут все изменения, которые Git не игнорирует."
$answer = Read-Host "Создать коммит и отправить его в origin/dev? (Д/Н)"
if ($answer -notmatch '^(д|да|y|yes)$') {
    Write-Host "Отменено. Файлы не удалены; изменения остались в рабочей папке и в staging." -ForegroundColor Yellow
    exit 0
}

Write-Host "`n4/5 Создаю коммит..." -ForegroundColor Yellow
Invoke-Git commit -m $Message

Write-Host "`n5/5 Отправляю dev на GitHub..." -ForegroundColor Yellow
Invoke-Git push origin HEAD:dev

Write-Host "`nГотово! Изменения отправлены в ветку dev." -ForegroundColor Green
Write-Host "main не изменялась. История Git не перезаписывалась."
