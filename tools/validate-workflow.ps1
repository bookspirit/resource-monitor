[CmdletBinding()]
param(
    [string]$BranchName = '',
    [string]$TagName = '',
    [string]$RepositoryRoot = (Get-Location).Path
)

$ErrorActionPreference = 'Stop'
$errors = New-Object System.Collections.Generic.List[string]

function Add-Error {
    param([string]$Message)
    $errors.Add($Message) | Out-Null
}

$root = (Resolve-Path -LiteralPath $RepositoryRoot).Path

# Normalize full ref names.
if ($BranchName -match '^refs/heads/(.+)$') { $BranchName = $Matches[1] }
if ($BranchName -match '^refs/tags/(.+)$') {
    if (-not $TagName) { $TagName = $Matches[1] }
    $BranchName = ''
}
if ($TagName -match '^refs/tags/(.+)$') { $TagName = $Matches[1] }

# 1. Version source of truth.
$versionPath = Join-Path $root 'Directory.Build.props'
$version = $null
if (-not (Test-Path -LiteralPath $versionPath)) {
    Add-Error 'Missing Directory.Build.props'
}
else {
    try {
        [xml]$props = Get-Content -LiteralPath $versionPath -Raw
        $node = $props.SelectSingleNode('//Version')
        if ($null -eq $node) {
            Add-Error 'Directory.Build.props has no <Version> element'
        }
        else {
            $version = $node.InnerText.Trim()
            if ($version -notmatch '^\d+\.\d+\.\d+$') {
                Add-Error "Version '$version' is not SemVer X.Y.Z"
            }
        }
    }
    catch {
        Add-Error "Unable to parse Directory.Build.props: $($_.Exception.Message)"
    }
}

# 2. Changelog must exist.
$changelogPath = Join-Path $root 'CHANGELOG.md'
$changelog = $null
if (-not (Test-Path -LiteralPath $changelogPath)) {
    Add-Error 'Missing CHANGELOG.md'
}
else {
    $changelog = Get-Content -LiteralPath $changelogPath -Raw
}

# 3. Tag rules.
if ($TagName) {
    if ($TagName -notmatch '^v(\d+\.\d+\.\d+)$') {
        Add-Error "Tag '$TagName' must match vX.Y.Z"
    }
    else {
        $tagVersion = $Matches[1]
        if ($version -and ($tagVersion -ne $version)) {
            Add-Error "Tag '$TagName' does not match Directory.Build.props Version '$version'"
        }

        $notesPath = Join-Path $root ("docs/release-notes/{0}.md" -f $TagName)
        if (-not (Test-Path -LiteralPath $notesPath)) {
            Add-Error "Missing release notes: docs/release-notes/$TagName.md"
        }

        if ($changelog -and ($changelog -notmatch [regex]::Escape("## [$tagVersion]"))) {
            Add-Error "CHANGELOG.md has no '## [$tagVersion]' section for tag $TagName"
        }
    }
}

# 4. Branch naming and target version rules.
if (-not $TagName -and $BranchName -and ($BranchName -notin @('main', 'master'))) {
    if ($BranchName -like 'dependabot/*') {
        Write-Host "Branch '$BranchName' is a Dependabot branch: naming/version checks skipped."
    }
    elseif ($BranchName -match '^(fix|feat)/(?<ver>\d+\.\d+\.\d+)-(?<topic>[a-z0-9][a-z0-9._-]*)$') {
        $target = $Matches['ver']
        if ($version -and ($target -ne $version)) {
            Add-Error "Branch '$BranchName' targets version $target but Directory.Build.props Version is $version. Bump the version in the change commit."
        }
    }
    elseif ($BranchName -match '^(docs|ci|chore|test|refactor)/[a-z0-9][a-z0-9._-]*$') {
        # Non-product change: no version bump is required.
    }
    else {
        Add-Error "Branch '$BranchName' does not follow the naming rules: fix/<version>-<topic>, feat/<version>-<topic>, or docs|ci|chore|test|refactor/<topic>"
    }
}

if ($errors.Count -gt 0) {
    Write-Host 'Workflow validation failed:'
    foreach ($message in $errors) {
        Write-Host " - $message"
    }
    exit 1
}

Write-Host "Workflow validation passed (version=$version, branch='$BranchName', tag='$TagName')."
exit 0
