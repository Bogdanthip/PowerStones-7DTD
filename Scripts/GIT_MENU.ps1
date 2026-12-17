[CmdletBinding()]
param(
    [Parameter(Mandatory = $false)]
    [string]$Message
)

$ErrorActionPreference = 'Stop'
$RepoRoot = Split-Path -Parent $PSScriptRoot
Set-Location $RepoRoot
$ExpectedRemote = 'https://github.com/Thip-s-Devs/PowerStones-7DTD.git'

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
    return (($result -join [Environment]::NewLine).Trim())
}

function Test-GitAncestor {
    param([string]$Ancestor, [string]$Descendant)
    & git merge-base --is-ancestor $Ancestor $Descendant 2>$null
    $code = $LASTEXITCODE
    if ($code -gt 1) {
        throw "Не удалось проверить историю Git: $Ancestor -> $Descendant"
    }
    return ($code -eq 0)
}

function Test-GitRef {
    param([string]$Ref)
    & git show-ref --verify --quiet $Ref
    return ($LASTEXITCODE -eq 0)
}

function Test-CleanWorkingTree {
    $status = Get-GitOutput status --porcelain --untracked-files=all
    return [string]::IsNullOrWhiteSpace($status)
}

function Assert-Repository {
    if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
        throw 'Git не найден. Установите Git for Windows.'
    }

    $inside = Get-GitOutput rev-parse --is-inside-work-tree
    if ($inside -ne 'true') {
        throw 'Текущая папка не является Git-репозиторием.'
    }

    $remote = Get-GitOutput remote get-url origin
    $normalize = {
        param([string]$Url)
        return ($Url.Trim().TrimEnd('/').ToLowerInvariant() -replace '\.git$', '')
    }
    if ((& $normalize $remote) -ne (& $normalize $ExpectedRemote)) {
        throw "origin указывает не на ожидаемый репозиторий. Текущий: $remote. Ожидаемый: $ExpectedRemote"
    }
}

function Read-YesNo {
    param([string]$Prompt)
    $answer = Read-Host $Prompt
    return ($answer -match '^(д|да|y|yes)$')
}

function Switch-ToTargetBranch {
    param([string]$Target)
    if (Test-GitRef "refs/heads/$Target") {
        Invoke-Git switch $Target
    }
    else {
        Invoke-Git switch --track -c $Target "origin/$Target"
    }
}

function Commit-ToBranch {
    param([string]$Target)

    Write-Host ([Environment]::NewLine + "=== Коммит в $Target ===") -ForegroundColor Cyan
    Invoke-Git fetch origin

    if (-not (Test-GitRef "refs/remotes/origin/$Target")) {
        throw "Удалённая ветка origin/$Target не найдена."
    }

    $dirty = -not (Test-CleanWorkingTree)
    $current = Get-GitOutput branch --show-current

    if ($dirty) {
        if ($current -ne $Target) {
            throw "Есть незакоммиченные изменения в ветке '$current'. Скрипт не будет переносить их в '$Target'. Переключитесь на нужную ветку после сохранения изменений и повторите."
        }
        if (-not (Test-GitAncestor "origin/$Target" 'HEAD')) {
            throw "origin/$Target содержит новые коммиты, которых нет в локальном HEAD. Не коммичу поверх устаревшей ветки. Сначала безопасно синхронизируйте ветку."
        }
    }
    else {
        if ($current -ne $Target) {
            Switch-ToTargetBranch $Target
        }
        Invoke-Git pull --ff-only origin $Target
    }

    Invoke-Git add -A
    $staged = Get-GitOutput diff --cached --name-only
    if ([string]::IsNullOrWhiteSpace($staged)) {
        Write-Host 'Нет изменений для коммита. GitHub не изменён.' -ForegroundColor Green
        return
    }

    Write-Host ([Environment]::NewLine + 'Файлы, которые попадут в коммит:') -ForegroundColor Cyan
    $staged -split '\r?\n' | ForEach-Object { Write-Host "  $_" }
    Write-Host ([Environment]::NewLine + 'Статистика:')
    Invoke-Git diff --cached --stat

    if ($Target -eq 'main') {
        Write-Host ([Environment]::NewLine + 'ВНИМАНИЕ: выбран прямой коммит в стабильную ветку main.') -ForegroundColor Yellow
    }

    $commitMessage = $Message
    if ([string]::IsNullOrWhiteSpace($commitMessage)) {
        $commitMessage = Read-Host 'Сообщение коммита'
    }
    $commitMessage = $commitMessage.Trim()
    if ([string]::IsNullOrWhiteSpace($commitMessage)) {
        throw 'Сообщение коммита не может быть пустым.'
    }

    if (-not (Read-YesNo "Создать коммит и отправить его в origin/$Target? (Д/Н)")) {
        Write-Host 'Отменено. Изменения сохранены в рабочей папке и staging.' -ForegroundColor Yellow
        return
    }

    Invoke-Git commit -m $commitMessage
    Invoke-Git push origin "HEAD:$Target"
    Write-Host ([Environment]::NewLine + "Изменения отправлены в origin/$Target.") -ForegroundColor Green
    Write-Host (Get-GitOutput status -sb)
}

function Merge-DevIntoMain {
    Write-Host ([Environment]::NewLine + '=== Перенос dev -> main ===') -ForegroundColor Cyan

    if (-not (Test-CleanWorkingTree)) {
        throw 'Перед переносом dev -> main рабочая папка должна быть чистой. Сначала сохраните/закоммитьте изменения.'
    }

    Invoke-Git fetch origin
    foreach ($branch in @('main', 'dev')) {
        if (-not (Test-GitRef "refs/remotes/origin/$branch")) {
            throw "Удалённая ветка origin/$branch не найдена."
        }
    }

    $current = Get-GitOutput branch --show-current
    if ($current -ne 'main') {
        Switch-ToTargetBranch 'main'
    }
    Invoke-Git pull --ff-only origin main

    if (Test-GitAncestor 'origin/dev' 'HEAD') {
        Write-Host 'Все коммиты origin/dev уже содержатся в main. Перенос не требуется.' -ForegroundColor Green
        return
    }
    if (-not (Test-GitAncestor 'HEAD' 'origin/dev')) {
        throw 'Истории main и dev разошлись. Автоматический merge небезопасен; ничего не отправлено. Нужно вручную разобрать историю.'
    }

    $pending = Get-GitOutput log --oneline origin/main..origin/dev
    Write-Host ([Environment]::NewLine + 'Коммиты, которые будут перенесены:') -ForegroundColor Cyan
    Write-Host $pending

    if (-not (Read-YesNo 'Выполнить fast-forward dev -> main и отправить main на GitHub? (Д/Н)')) {
        Write-Host 'Перенос отменён. Ветки не изменены.' -ForegroundColor Yellow
        return
    }

    Invoke-Git merge --ff-only origin/dev
    Invoke-Git push origin main
    Write-Host ([Environment]::NewLine + 'Ветка main обновлена из dev.') -ForegroundColor Green
    Write-Host (Get-GitOutput status -sb)
}

try {
    Assert-Repository
    Write-Host ''
    Write-Host '============================================' -ForegroundColor Cyan
    Write-Host '       POWERSTONES — GIT MENU' -ForegroundColor Cyan
    Write-Host '============================================' -ForegroundColor Cyan
    Write-Host '[1] Коммит + push в main'
    Write-Host '[2] Коммит + push в dev'
    Write-Host '[3] Перенести dev -> main'
    Write-Host '[Q] Выход'
    Write-Host ''

    $key = $Host.UI.RawUI.ReadKey('NoEcho,IncludeKeyDown')
    $choice = $key.Character.ToString().ToLowerInvariant()
    switch ($choice) {
        '1' { Commit-ToBranch 'main' }
        '2' { Commit-ToBranch 'dev' }
        '3' { Merge-DevIntoMain }
        'q' { Write-Host 'Выход. Изменения не выполнялись.' -ForegroundColor Yellow }
        default { Write-Host 'Неизвестный выбор. Запустите меню ещё раз.' -ForegroundColor Yellow }
    }
}
catch {
    Write-Host ([Environment]::NewLine + "ОШИБКА: $($_.Exception.Message)") -ForegroundColor Red
    Write-Host 'Скрипт остановлен. Force push и автоматическое разрешение конфликтов не выполнялись.' -ForegroundColor Yellow
    return
}
