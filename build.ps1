$ErrorActionPreference = 'Stop'

$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$out  = Join-Path $here 'build'

foreach ($f in 'SyncLib.dll', 'MateriaLib-Quest.dll', 'CustomRecipesAPI.dll', 'CGNiksCustomResources.dll') {
    if (-not (Test-Path (Join-Path $here "lib\$f"))) { throw "put the Quest build of $f in lib\" }
}

& dotnet build (Join-Path $here 'quest\PotionBottleMould.Quest.csproj') -c Release -o $out -nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'build failed' }
$dll = Join-Path $out 'PotionBottleMould.dll'
Write-Host ("{0} {1}" -f $dll, (Get-FileHash $dll -Algorithm SHA256).Hash.Substring(0, 8).ToLower())
