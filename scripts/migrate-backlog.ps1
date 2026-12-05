$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$Org = 'nre-portal-g03'; $Repo = "$Org/NRE_Portal"; $ProjNum = 1
$MapFile = Join-Path $PSScriptRoot 'azmap.csv'

# Colonnes : id|type|etat|points|sprint|priorite|parent|titre|criteres d'acceptation
$data = @'
2|F|New|||2||Photovoltaic Energy|
3|F|New|||2||Eolien Energy|
4|F|New|||2||Mini-Hydraulic Energy|
5|F|New|||2||Biogaz Energy|
6|F|New||Sprint 2|2||Dynamically adding energy installations|
8|F|New|||2||Statistics & Comparisons|
22|F|New|||2||Navigating easily through an intuitive path|
35|F|New|||2||Interactive map|
7|P|Done|3|Sprint 2|1|8|As a user, I want to see a display of power in kW on the Home page of my web app, so that I don't need to add up data manually|Test that the power is displayed in kW over 1 year.
9|P|Done|3|Sprint 2|1|8|As a user, I want to see the distribution of produced renewable energies, so that I am able to see patterns, evolution & emerging trends|Test that the dataset is complete.
10|P|Done|1||1|22|As a user, I want to be able to access further details about individual energy types production, so that I can get more detailed information about each resource|Test that the NER Detail button is correctly linked to the NER page, which groups the 4 renewable energies.
11|P|New|2||2|2|As a user, I want to access further statistics about the photovoltaic production, so that I am able to see the 1 year evolution in production|Test that a 1-year dataset is available.
12|P|New|2||2|4|As a user, I want to access further statistics about the mini-hydraulic production, so that I am able to see the 1 year evolution in production|Test that a 1-year dataset is available.
13|P|New|2||2|3|As a user, I want to access further statistics about the eolien production, so that I am able to see the 1 year evolution in production|Test that a 1-year dataset is available.
14|P|New|2||2|5|As a user, I want to access further statistics about the biogaz production, so that I am able to see the 1 year evolution in production|Test that a 1-year dataset is available.
15|P|Done|8|Sprint 1|2|35|As a user, I want to be able to see the location of each energy installation on the map, so that I am able to visualize & optimize geographically the needs|Test that each installation is displayed at the right location on the map, with the icon of its energy type.
16|P|Done|5|Sprint 2|2|8|As a user, I want to be able to compare the N-1 vs N year evolution of different types of renewable energies in a grouped bar chart, so that I am able to see the trends in installation types' evolution|Test that data is available for the 4 types of renewable energies: Photovoltaic, Mini-hydraulic, Eolien, Biogaz.
17|P|Done|1|Sprint 2|3|6|As a user, I want to click on an "Add my installation" button on the NER page, so that I can register a new energy installation on the shared platform|Test that the "Add my installation" button is visible on the NER page and opens the "Location" step of my private installation entry.
18|P|New|2||2|3|As a user, I want to be able to view the 1 year evolution specific to the eolien energy in kWh, so that I am able to see the precise 1 year evolution of a precise energy|Test that 1-year data is available.
19|P|New|2||2|2|As a user, I want to be able to view the 1 year evolution specific to the photovoltaic energy in kWh, so that I am able to see the precise 1 year evolution of a precise energy|Test that 1-year data is available.
23|P|Done|2||3|22|As a user, I want to navigate on each page of my web app, so that I am able to go back easily to the previous pages|Test that each link of the path is correctly linked to the right page.
24|P|Done|1|Sprint 1|2|35|As a user, I want to be able to switch between the renewable energies directly from a detail page, so that I am able to compare each energy without going back to the NER page|Test that the PV, mini-hydraulic, eolien & biogaz buttons are correctly linked to the right page.
25|P|Done|2|Sprint 1|3|35|As a user, I want to be able to zoom & move on the map, so that I am able to see precisely the energy installations of a specific region|Test that the map zoom and pan buttons are functional.
26|P|Done|3|Sprint 2|3|6|As a user, I want to be able to navigate between the steps of the installation entry, so that I am able to fill in & correct all the information before saving|Test that the arrows and tabs are correctly linked to the right step and that the data is kept.
27|P|New|2||2|4|As a user, I want to be able to view the 1 year evolution specific to the mini-hydraulic energy in kWh, so that I am able to see the precise 1 year evolution of a precise energy|Test that 1-year data is available.
28|P|New|2||2|5|As a user, I want to be able to view the 1 year evolution specific to the biogaz energy in kWh, so that I am able to see the precise 1 year evolution of a precise energy|Test that 1-year data is available.
31|P|Done|2|Sprint 2|3|6|As a user, I want to receive confirmation that my installation has been registered, so that I know the registration was successful|Test that a confirmation message and a registration number are displayed after the installation is saved.
32|P|Done|5|Sprint 2|3|6|As a user, I want to be able to save my installation, so that it can be registered on the platform|Test that the save button correctly saves the entered installation.
33|P|New|1||3|22|As a user, I want to be able to return to the Home page after registering my installation, so that I can continue navigating through the platform|Test that the Home button correctly redirects to the home page.
34|P|Done|8|Sprint 1|3|35|As a user, I want to enter the characteristics of my installation, so that it can be registered and displayed on the map|Test that the user can enter the address, energy type, orientation, slope and dimensions of the installation. Test that the user cannot save the installation if a required field is missing. Test that the saved installation appears on the map with its energy type.
36|T|Done||Sprint 1|2|34|docs: add XML documentation to all CSharp projects|
37|T|Done||Sprint 1|2|15|test: add FederalInstallationSource unit tests|
38|T|Done||Sprint 1|2|15|test: add SwissAddressGeocoder unit tests|
39|T|Done||Sprint 1|2|34|test: add LegacyInstallationImporter unit tests|
40|T|Done||Sprint 1|2|15|test: add FederalInstallationsController unit tests|
41|T|Done||Sprint 1|2|34|test: add InstallationsController unit tests|
42|T|Done||Sprint 1|2|34|test: add InstallationStore unit tests|
43|T|Done||Sprint 1|2|24|test: add EnergyStore unit tests|
44|T|Done||Sprint 1|2|24|test: add RenewableEnergyController tests to WebAPI.Tests|
45|T|Done||Sprint 1|2|34|test: add unit tests for InstallationApi|
46|T|Done||Sprint 1|2|15|test: add unit tests for FederalInstallationApi|
47|T|Done||Sprint 1|2|24|test: add unit tests for EnergyApi with Moq|
48|T|Done||Sprint 1|2|24|fix: moved EnergyType class to models folder|
49|T|Done||Sprint 1|2|24|fix: removed old weather and counter elements|
50|T|Done||Sprint 1|2|34|Merged PR 5: feat: add installation registration, validation, and map markers|
51|T|Done||Sprint 1|2|15|feat: show SFOE register installations of Valais on the map|
52|T|Done||Sprint 1|2|34|Linking to backend to azure database|
53|T|Done||Sprint 1|2|34|feat: add installation registration, validation, and map markers|
54|T|Done||Sprint 1|2|34|Merged PR 4: Improving file system logic|
55|T|Done||Sprint 1|2|34|fix: delete useless class|
56|T|Done||Sprint 1|2|34|test: learning process with DevOps|
'@

# --- Etiquettes ---
$labels = @{ 'feature'='5319e7'; 'user story'='0e8a16'; 'task'='fbca04'; 'Sprint 1'='1d76db'; 'Sprint 2'='0052cc'; 'Sprint 3'='003d99'; 'priority 1'='b60205'; 'priority 2'='d93f0b'; 'priority 3'='fef2c0' }
foreach ($k in $labels.Keys) { gh label create $k --color $labels[$k] --repo $Repo --force | Out-Null }

# --- Champs du projet ---
$proj = gh project view $ProjNum --owner $Org --format json | ConvertFrom-Json
$projId = $proj.id
$fields = (gh project field-list $ProjNum --owner $Org --format json | ConvertFrom-Json).fields
foreach ($n in @('Story Points')) {
  if (-not ($fields | Where-Object name -eq $n)) { gh project field-create $ProjNum --owner $Org --name $n --data-type NUMBER | Out-Null }
}
$fields = (gh project field-list $ProjNum --owner $Org --format json | ConvertFrom-Json).fields
$fSP = ($fields | Where-Object name -eq 'Story Points').id

function Get-ProjectItemId([string]$num, [string]$url) {
  $q = 'query($o:String!,$r:String!,$n:Int!){repository(owner:$o,name:$r){issue(number:$n){projectItems(first:10){nodes{id project{number}}}}}}'
  $json = gh api graphql -f query=$q -f o=$Org -f r=NRE_Portal -F n=$num --jq '.data.repository.issue.projectItems.nodes'
  $hit = @($json | ConvertFrom-Json) | Where-Object { $_.project.number -eq $ProjNum } | Select-Object -First 1
  if ($hit) { return $hit.id }
  $item = gh project item-add $ProjNum --owner $Org --url $url --format json | ConvertFrom-Json
  return $item.id
}

# --- Table de correspondance id Azure -> numero GitHub (reprise possible) ---
$map = @{}
if (Test-Path $MapFile) { Import-Csv $MapFile -Header az,gh | ForEach-Object { $map[$_.az] = $_.gh } }

$rows = $data -split "`r?`n" | Where-Object { $_.Trim() } | ForEach-Object {
  $c = $_ -split '\|', 9
  [pscustomobject]@{ id=$c[0]; t=$c[1]; st=$c[2]; sp=$c[3]; it=$c[4]; pr=$c[5]; pa=$c[6]; title=$c[7]; ac=$c[8] }
}

foreach ($r in $rows) {
  if ($map.ContainsKey($r.id)) {
    # Deja cree : on complete seulement (etiquette priorite, projet, points)
    $num = $map[$r.id]; $url = "https://github.com/$Repo/issues/$num"
    if ($r.pr) { gh issue edit $num --repo $Repo --add-label "priority $($r.pr)" | Out-Null }
    $itemId = Get-ProjectItemId $num $url
    if ($r.sp -and $itemId) { gh project item-edit --id $itemId --project-id $projId --field-id $fSP --number $r.sp | Out-Null }
    Write-Host "MAJ Azure $($r.id) -> #$num"
    continue
  }
  $label = switch ($r.t) { 'F' {'feature'} 'P' {'user story'} default {'task'} }
  $lbls = @($label); if ($r.it) { $lbls += $r.it }; if ($r.pr) { $lbls += "priority $($r.pr)" }
  $body = @()
  if ($r.ac) { $body += "## Acceptance criteria`n`n$($r.ac)`n" }
  if ($r.pa -and $map.ContainsKey($r.pa)) { $body += "Parent: #$($map[$r.pa])`n" }
  $meta = "Imported from Azure DevOps work item $($r.id)."
  if ($r.sp) { $meta += " Story points: $($r.sp)." }
  if ($r.it) { $meta += " Sprint: $($r.it)." }
  $meta += " Priority: $($r.pr)."
  $body += $meta
  $tmp = New-TemporaryFile
  Set-Content -Path $tmp -Value ($body -join "`n") -Encoding UTF8
  $safeTitle = $r.title -replace '"','\"'   # PowerShell 5.1 : echapper les guillemets
  $ghArgs = @('issue','create','--repo',$Repo,'--title',$safeTitle,'--body-file',$tmp.FullName)
  foreach ($l in $lbls) { $ghArgs += @('--label',$l) }
  $url = & gh @ghArgs
  Remove-Item $tmp
  if (-not $url) { throw "Creation echouee pour Azure $($r.id)" }
  $url = $url.Trim()
  $num = ($url -split '/')[-1]
  $map[$r.id] = $num
  "$($r.id),$num" | Add-Content $MapFile -Encoding ASCII
  if ($r.st -eq 'Done') { gh issue close $num --repo $Repo --reason completed | Out-Null }

  # Lien sous-ticket (parent -> enfant)
  if ($r.pa -and $map.ContainsKey($r.pa)) {
    $childId = gh api "repos/$Repo/issues/$num" --jq .id
    gh api -X POST "repos/$Repo/issues/$($map[$r.pa])/sub_issues" -F sub_issue_id=$childId | Out-Null
  }

  # Ajout au projet + points + priorite
  $itemId = Get-ProjectItemId $num $url
  if ($r.sp -and $itemId) { gh project item-edit --id $itemId --project-id $projId --field-id $fSP --number $r.sp | Out-Null }
  Write-Host "OK  Azure $($r.id) -> #$num  $($r.title)"
  Start-Sleep -Milliseconds 800
}
Write-Host "Termine : $($map.Count) issues."
