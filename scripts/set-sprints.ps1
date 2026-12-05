$ErrorActionPreference = 'Stop'
$Org = 'nre-portal-g03'; $Repo = "$Org/NRE_Portal"; $ProjNum = 1

$proj = gh project view $ProjNum --owner $Org --format json | ConvertFrom-Json
$projId = $proj.id
$fields = (gh project field-list $ProjNum --owner $Org --format json | ConvertFrom-Json).fields
$it = $fields | Where-Object name -eq 'Iteration'
$fIt = $it.id
$iters = @{}
$qi = 'query($id:ID!){node(id:$id){... on ProjectV2IterationField{configuration{iterations{id title} completedIterations{id title}}}}}'
$cfg = (gh api graphql -f query=$qi -f id=$fIt | ConvertFrom-Json).data.node.configuration
foreach ($i in @($cfg.iterations) + @($cfg.completedIterations)) { if ($i) { $iters[$i.title] = $i.id } }
Write-Host "Iterations trouvees :" ($iters.Keys -join ', ')

function Get-ItemId([int]$num) {
  $q = 'query($o:String!,$r:String!,$n:Int!){repository(owner:$o,name:$r){issue(number:$n){projectItems(first:10){nodes{id project{number}}}}}}'
  $json = gh api graphql -f query=$q -f o=$Org -f r=NRE_Portal -F n=$num --jq '.data.repository.issue.projectItems.nodes'
  $hit = @($json | ConvertFrom-Json) | Where-Object { $_.project.number -eq $ProjNum } | Select-Object -First 1
  return $hit.id
}

foreach ($s in 'Sprint 1','Sprint 2','Sprint 3') {
  if (-not $iters.ContainsKey($s)) { Write-Host "Iteration $s introuvable, ignoree"; continue }
  $issues = gh issue list --repo $Repo --label $s --state all --limit 100 --json number | ConvertFrom-Json
  foreach ($i in $issues) {
    $id = Get-ItemId $i.number
    if ($id) {
      gh project item-edit --id $id --project-id $projId --field-id $fIt --iteration-id $iters[$s] | Out-Null
      Write-Host "OK  #$($i.number) -> $s"
    }
  }
}
Write-Host 'Termine.'
