<#
Builds the Play bundle (AAB) of Junk to Park signed with YOUR upload key and carrying your AdMob IDs. Run it yourself, in
PowerShell, with the Unity Editor of this project closed (the AI never runs it and never sees the passwords or the IDs):

    powershell -ExecutionPolicy Bypass -File Tools\store\build-signed-aab.ps1 -Keystore C:\Users\<you>\keys\junktopark-upload.jks

The step by step, with how to make the key and the AdMob IDs file, is docs\loja\passo-a-passo.md. The build, the password
handling and the clean-up are the kit's (studiokit Tools~\store\signed-aab.ps1); this script keeps only this game's values.
#>
param(
    [Parameter(Mandatory = $true)][string]$Keystore,
    [string]$Alias = "upload",
    [string]$OutDir = "C:\temp\idlerecycling\loja",
    [string]$Unity = "C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe"
)
$ErrorActionPreference = "Stop"
$project = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
$kit = Join-Path $project "..\studiokit\com.jungledegree.studiokit\Tools~\store\signed-aab.ps1"
if (-not (Test-Path $kit -PathType Leaf)) { throw "The kit's script was not found: $kit (the studiokit repository must sit beside this one)." }

# Checked first, so a missing file stops before the passwords and the build; the build checks the IDs themselves (AdIds).
$ids = $env:JUNKTOPARK_ADMOB_IDS
if (-not $ids) { $ids = Join-Path $project "..\_privado\junktopark\admob-ids.json" }
if (-not (Test-Path $ids -PathType Leaf)) { throw "The AdMob IDs file was not found: $ids (docs\loja\passo-a-passo.md, step 3)." }

# What the build rewrites: the files with no change of yours are put back as committed at the end.
$buildTouched = @("ProjectSettings/ProjectSettings.asset", "ProjectSettings/AndroidResolverDependencies.xml",
    "Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset", "Assets/IdleRecycling/Settings/AdUnits.asset")

# The build writes your AdMob IDs into two versioned files, and the kit puts them back only when it succeeds: put them back
# here too, so a build that fails or is interrupted (Ctrl+C) never leaves real IDs in the repository.
$idFiles = @($buildTouched | Where-Object { $_ -like "Assets/*" })
$idFilesClean = @($idFiles | Where-Object { -not (git -C $project status --porcelain -- $_) })
try {
    & $kit -Project $project -Keystore $Keystore -Alias $Alias -OutDir $OutDir -Unity $Unity -Name "JunkToPark" `
        -BuildMethod "JungleDegree.IdleRecycling.Editor.StoreBuild.BuildAndQuit" -OutputArgument "-idleRecyclingAab" `
        -EnvPrefix "JUNKTOPARK" -PassMarker "[IdleRecycling] PASS store bundle" -BuildTouched $buildTouched
}
finally {
    foreach ($path in $idFilesClean) {
        if (git -C $project status --porcelain -- $path) { git -C $project checkout -- $path }
    }
}
