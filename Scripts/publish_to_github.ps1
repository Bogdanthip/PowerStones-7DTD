\
param(
    [Parameter(Mandatory = $true)]
    [string]$RepositoryUrl
)

$ErrorActionPreference = 'Stop'
Set-Location (Split-Path -Parent $PSScriptRoot)

if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    throw 'Git не найден. Установите Git for Windows или используйте GitHub Desktop.'
}

$existing = git remote get-url origin 2>$null
if ($LASTEXITCODE -eq 0 -and $existing) {
    throw "Remote origin уже настроен: $existing. Проверьте его вручную, чтобы не отправить проект не туда."
}

git remote add origin $RepositoryUrl
if ($LASTEXITCODE -ne 0) { throw 'Не удалось добавить remote origin.' }

git push -u origin main
if ($LASTEXITCODE -ne 0) { throw 'Не удалось отправить main. Проверьте URL и права доступа.' }

git push -u origin dev
if ($LASTEXITCODE -ne 0) { throw 'main отправлена, но dev отправить не удалось. Повторите git push -u origin dev.' }

Write-Host 'Готово: ветки main и dev опубликованы.'
