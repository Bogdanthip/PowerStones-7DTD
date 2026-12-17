[CmdletBinding()]
param(
    [Parameter(Mandatory = $false)]
    [string]$Message
)

$menu = Join-Path $PSScriptRoot 'GIT_MENU.ps1'
if (-not (Test-Path -LiteralPath $menu)) {
    throw "Не найдено меню Git: $menu"
}

if ([string]::IsNullOrWhiteSpace($Message)) {
    & $menu
}
else {
    & $menu -Message $Message
}
