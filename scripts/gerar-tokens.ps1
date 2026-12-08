#requires -Version 5.1
<#
.SYNOPSIS
  Gera os tokens do tema a partir de design/tokens.json.

.DESCRIPTION
  Fonte da verdade: design/tokens.json.
  Saídas:
    app/public/tokens.css                              (variáveis CSS da camada web)
    desktop/src/FreteLiquido.Desktop/Temas/Cores.axaml (pincéis e famílias XAML)

  Use -Conferir para falhar quando um arquivo gerado estiver desatualizado
  (útil no CI e antes de um commit).

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File scripts/gerar-tokens.ps1
  powershell -ExecutionPolicy Bypass -File scripts/gerar-tokens.ps1 -Conferir
#>
[CmdletBinding()]
param(
  [switch]$Conferir
)

$ErrorActionPreference = 'Stop'

$raiz = Split-Path -Parent $PSScriptRoot
$arquivoTokens = Join-Path $raiz 'design\tokens.json'
$saidaCss = Join-Path $raiz 'app\public\tokens.css'
$saidaXaml = Join-Path $raiz 'desktop\src\FreteLiquido.Desktop\Temas\Cores.axaml'

if (-not (Test-Path $arquivoTokens)) {
  throw "Tokens não encontrados em $arquivoTokens"
}

$tokens = Get-Content -Path $arquivoTokens -Raw -Encoding UTF8 | ConvertFrom-Json

function Get-HexSemAlfa {
  param([string]$Hex)
  $limpo = $Hex.TrimStart('#')
  if ($limpo.Length -eq 8) { return $limpo.Substring(2) }
  return $limpo
}

function Get-CorXaml {
  param($Valor)
  if ($Valor -is [string]) { return $Valor.ToUpperInvariant() }
  $hex = (Get-HexSemAlfa $Valor.hex).ToUpperInvariant()
  $alfa = [int][Math]::Round(([double]$Valor.alpha) * 255)
  return ('#{0:X2}{1}' -f $alfa, $hex)
}

function Get-CorCss {
  param($Valor)
  if ($Valor -is [string]) { return $Valor.ToUpperInvariant() }
  $hex = Get-HexSemAlfa $Valor.hex
  $r = [Convert]::ToInt32($hex.Substring(0, 2), 16)
  $g = [Convert]::ToInt32($hex.Substring(2, 2), 16)
  $b = [Convert]::ToInt32($hex.Substring(4, 2), 16)
  $a = ([double]$Valor.alpha).ToString('0.##', [System.Globalization.CultureInfo]::InvariantCulture)
  return "rgba($r, $g, $b, $a)"
}

function Get-ChavePincel {
  param([string]$Nome)
  return 'Pincel' + $Nome.Substring(0, 1).ToUpperInvariant() + $Nome.Substring(1)
}

function Get-ChaveFonte {
  param([string]$Nome)
  return 'Fonte' + $Nome.Substring(0, 1).ToUpperInvariant() + $Nome.Substring(1)
}

function Get-NomeCss {
  param([string]$Nome)
  $resultado = New-Object System.Text.StringBuilder
  foreach ($caractere in $Nome.ToCharArray()) {
    if ([char]::IsUpper($caractere)) {
      [void]$resultado.Append('-')
      [void]$resultado.Append([char]::ToLowerInvariant($caractere))
    }
    else {
      [void]$resultado.Append($caractere)
    }
  }
  return $resultado.ToString()
}

# ------------------------------------------------------------------ CSS

$css = New-Object System.Text.StringBuilder
[void]$css.AppendLine('/* GERADO por scripts/gerar-tokens.ps1 a partir de design/tokens.json. Não edite à mão. */')
[void]$css.AppendLine('/* Camada de tokens do tema escuro com destaque magma (DESIGN.md). */')
[void]$css.AppendLine('')
[void]$css.AppendLine('.fl-root {')
[void]$css.AppendLine('  /* canônicos */')

foreach ($prop in $tokens.cores.PSObject.Properties) {
  [void]$css.AppendLine(('  --fl-{0}: {1};' -f (Get-NomeCss $prop.Name), (Get-CorCss $prop.Value)))
}

[void]$css.AppendLine('')
[void]$css.AppendLine('  /* aliases legados consumidos por estilo-base.css, styles.css e tema-escuro.css */')
foreach ($prop in $tokens.cssAliases.PSObject.Properties) {
  [void]$css.AppendLine(('  {0}: var(--fl-{1});' -f $prop.Name, (Get-NomeCss $prop.Value)))
}

[void]$css.AppendLine('')
[void]$css.AppendLine('  /* tipografia */')
foreach ($prop in $tokens.cssLiterais.PSObject.Properties) {
  [void]$css.AppendLine(('  {0}: {1};' -f $prop.Name, $prop.Value))
}
foreach ($prop in $tokens.tipografia.escala.PSObject.Properties) {
  $escala = $prop.Value
  [void]$css.AppendLine(('  --fl-texto-{0}: {1}px;' -f $prop.Name, $escala.tamanho))
}

[void]$css.AppendLine('')
[void]$css.AppendLine('  /* raios, espaços e layout */')
foreach ($prop in $tokens.raios.PSObject.Properties) {
  [void]$css.AppendLine(('  --fl-raio-{0}: {1}px;' -f $prop.Name, $prop.Value))
}
foreach ($prop in $tokens.espacos.PSObject.Properties) {
  [void]$css.AppendLine(('  --fl-espaco-{0}: {1}px;' -f $prop.Name, $prop.Value))
}
foreach ($prop in $tokens.layout.PSObject.Properties) {
  [void]$css.AppendLine(('  --fl-layout-{0}: {1}px;' -f $prop.Name, $prop.Value))
}
[void]$css.AppendLine('  --r-lg: var(--fl-raio-lg);')
[void]$css.AppendLine('  --r-md: var(--fl-raio-md);')
[void]$css.AppendLine('  --r-sm: var(--fl-raio-sm);')
[void]$css.AppendLine('  --content: var(--fl-layout-conteudo);')
[void]$css.AppendLine('  color-scheme: dark;')
[void]$css.AppendLine('}')
[void]$css.AppendLine('')

# ----------------------------------------------------------------- XAML

$xaml = New-Object System.Text.StringBuilder
[void]$xaml.AppendLine('<ResourceDictionary xmlns="https://github.com/avaloniaui"')
[void]$xaml.AppendLine('                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">')
[void]$xaml.AppendLine('')
[void]$xaml.AppendLine('  <!--')
[void]$xaml.AppendLine('    GERADO por scripts/gerar-tokens.ps1 a partir de design/tokens.json.')
[void]$xaml.AppendLine('    Não edite à mão: rode o gerador depois de mudar os tokens.')
[void]$xaml.AppendLine('  -->')
[void]$xaml.AppendLine('')
[void]$xaml.AppendLine('  <!-- Famílias empacotadas em Assets/Fontes (sem rede, sem fontes do sistema). -->')
foreach ($prop in $tokens.tipografia.familias.PSObject.Properties) {
  $familia = $prop.Value
  [void]$xaml.AppendLine(('  <FontFamily x:Key="{0}">{1}</FontFamily>' -f (Get-ChaveFonte $prop.Name), $familia.recurso))
}
[void]$xaml.AppendLine('')
[void]$xaml.AppendLine('  <!-- Cores canônicas -->')
$chavesCanonicas = @{}
foreach ($prop in $tokens.cores.PSObject.Properties) {
  $chave = Get-ChavePincel $prop.Name
  $chavesCanonicas[$chave] = $true
  [void]$xaml.AppendLine(('  <SolidColorBrush x:Key="{0}" Color="{1}" />' -f $chave, (Get-CorXaml $prop.Value)))
}
[void]$xaml.AppendLine('')
[void]$xaml.AppendLine('  <!-- Aliases herdados das telas anteriores; a migração para os nomes canônicos é incremental. -->')
foreach ($prop in $tokens.xamlAliases.PSObject.Properties) {
  if ($chavesCanonicas.ContainsKey($prop.Name)) { continue }
  $cor = $tokens.cores.PSObject.Properties[$prop.Value].Value
  [void]$xaml.AppendLine(('  <SolidColorBrush x:Key="{0}" Color="{1}" />' -f $prop.Name, (Get-CorXaml $cor)))
}
[void]$xaml.AppendLine('')
[void]$xaml.AppendLine('</ResourceDictionary>')

$utf8Bom = New-Object System.Text.UTF8Encoding($true)
$textoCss = $css.ToString()
$textoXaml = $xaml.ToString()

if ($Conferir) {
  $divergencias = @()
  foreach ($par in @(@{ Caminho = $saidaCss; Texto = $textoCss }, @{ Caminho = $saidaXaml; Texto = $textoXaml })) {
    if (-not (Test-Path $par.Caminho)) {
      $divergencias += "ausente: $($par.Caminho)"
      continue
    }
    $atual = [System.IO.File]::ReadAllText($par.Caminho, [System.Text.Encoding]::UTF8)
    if ($atual -ne $par.Texto) {
      $divergencias += "desatualizado: $($par.Caminho)"
    }
  }

  if ($divergencias.Count -gt 0) {
    $divergencias | ForEach-Object { Write-Host "  $_" }
    throw 'Tokens gerados desatualizados. Rode scripts/gerar-tokens.ps1.'
  }

  Write-Host 'Tokens em dia: CSS e XAML batem com design/tokens.json.'
  return
}

[System.IO.File]::WriteAllText($saidaCss, $textoCss, $utf8Bom)
[System.IO.File]::WriteAllText($saidaXaml, $textoXaml, $utf8Bom)

Write-Host "Gerado: $saidaCss"
Write-Host "Gerado: $saidaXaml"
Write-Host ("Cores: {0} · famílias: {1} · escala: {2}" -f `
    @($tokens.cores.PSObject.Properties).Count,
  @($tokens.tipografia.familias.PSObject.Properties).Count,
  @($tokens.tipografia.escala.PSObject.Properties).Count)
