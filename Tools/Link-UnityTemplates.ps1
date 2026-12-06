[CmdletBinding(SupportsShouldProcess = $true)]
param([string] $TemplateProject = '../UnityTemplates')

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$templateProjectRoot = if ([IO.Path]::IsPathRooted($TemplateProject)) {
    [IO.Path]::GetFullPath($TemplateProject)
} else {
    [IO.Path]::GetFullPath((Join-Path $projectRoot $TemplateProject))
}
$revision = (Get-Content -LiteralPath (Join-Path $PSScriptRoot 'UnityTemplates.revision') -Raw).Trim()
git -C $templateProjectRoot merge-base --is-ancestor $revision HEAD
if ($LASTEXITCODE -ne 0) {
    throw "UnityTemplates at '$templateProjectRoot' must contain revision $revision."
}

$units = @(
    'Foundation',
    'Modules/Core/Audio',
    'Modules/Core/Save',
    'Modules/Core/SceneFlow',
    'Modules/Framework/Localization',
    'Modules/Movement/TopDownCharacter',
    'Modules/Presentation/Menus',
    'Modules/Strategy/MapCamera',
    'Kits/TopDown/Starter'
)

$templateRoot = Join-Path $templateProjectRoot 'Assets/UnityTemplates'
& (Join-Path $templateProjectRoot 'Tools/Link-UnityTemplates.ps1') -Project $projectRoot -Source $templateRoot -MountName TemplateSources -Folders $units -WhatIf:$WhatIfPreference
