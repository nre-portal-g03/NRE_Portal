$ErrorActionPreference = 'Stop'
$Repo = 'nre-portal-g03/NRE_Portal'
$title = 'v1.0 - MVP'

# Numero du milestone existant (cree lors du premier lancement)
$n = 1   # numero verifie via l'API : milestone 'v1.0 - MVP'
$check = gh api "repos/$Repo/milestones/$n" | ConvertFrom-Json
if ($check.title -ne $title) { throw "Le milestone $n n'est pas '$title'" }
Write-Host "Milestone numero $n"

$issues = gh issue list --repo $Repo --state all --limit 100 --json number | ConvertFrom-Json
foreach ($i in $issues) {
  gh api -X PATCH "repos/$Repo/issues/$($i.number)" -F "milestone=$n" | Out-Null
  Write-Host "OK  #$($i.number) -> $title"
}
Write-Host 'Termine.'
