# Atalho de compatibilidade: o pacote portátil agora é o app nativo.
#
# O launcher do Edge foi substituído pelo executável Avalonia autocontido. Este
# script mantém o comando antigo e encaminha para o build novo, sem instalador.
#
# Uso:
#   .\scripts\build-portatil.ps1
#   .\scripts\build-portatil.ps1 -Zip
#   .\scripts\build-portatil.ps1 -Destino .\artefatos\FreteLiquido-teste

[CmdletBinding()]
param(
    [string] $Destino,
    [switch] $Zip
)

$argumentos = @{ SemInstalador = $true }
if ($Destino) { $argumentos['Destino'] = $Destino }
if ($Zip) { $argumentos['Zip'] = $true }

& (Join-Path $PSScriptRoot 'build-desktop.ps1') @argumentos
exit $LASTEXITCODE
