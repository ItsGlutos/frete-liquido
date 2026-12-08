# Gera o pacote portátil do Frete Líquido (Windows x64).
#
# O pacote é uma pasta com FreteLiquido.exe (launcher), a interface web, os dois
# motores oficiais, um JRE enxuto gerado por jlink e o Node. Não exige instalação:
# o usuário abre o .exe e a interface sobe em uma janela do Edge em modo aplicativo.
#
# Uso:
#   .\scripts\build-portatil.ps1
#   .\scripts\build-portatil.ps1 -Zip
#   .\scripts\build-portatil.ps1 -Destino D:\FreteLiquido

[CmdletBinding()]
param(
    [string] $Destino = (Join-Path (Split-Path -Parent $PSScriptRoot) 'artefatos\FreteLiquido'),
    [switch] $Zip
)

$ErrorActionPreference = 'Stop'
$raiz = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$destino = [System.IO.Path]::GetFullPath($Destino).TrimEnd('\')

if ($destino -eq $raiz.TrimEnd('\')) {
    throw "O destino não pode ser a raiz do repositório."
}

function Write-Etapa([string] $texto) {
    Write-Host ""
    Write-Host "> $texto" -ForegroundColor Cyan
}

function Resolve-JavaHome {
    if ($env:JAVA_HOME) {
        $jlink = Join-Path $env:JAVA_HOME 'bin\jlink.exe'
        if (Test-Path $jlink) { return $env:JAVA_HOME }
    }
    $comando = Get-Command jlink -ErrorAction SilentlyContinue
    if ($comando) { return (Split-Path -Parent (Split-Path -Parent $comando.Source)) }
    throw "jlink não encontrado. Instale um JDK 21+ e ajuste JAVA_HOME."
}

$javaHome = Resolve-JavaHome
$jlink = Join-Path $javaHome 'bin\jlink.exe'

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) {
    throw "csc.exe do .NET Framework 4.8 não encontrado em $csc."
}

$node = (Get-Command node -ErrorAction SilentlyContinue)
if (-not $node) { throw "Node.js 20+ não encontrado no PATH." }
$nodeExe = $node.Source
$versaoNode = (& $nodeExe -v).Trim()

$icone = Join-Path $raiz 'desktop\src\FreteLiquido.Desktop\Assets\frete-liquido.ico'
$jarRegular = Join-Path $raiz 'target\api-regime-geral.jar'
$jarSimples = Join-Path $raiz 'simples-nacional\target\api-simples-nacional.jar'
$banco = Join-Path $raiz 'calculadora\db\calculadora-pro.db'
$launcher = Join-Path $PSScriptRoot 'launcher\FreteLiquidoLauncher.cs'

foreach ($arquivo in @($icone, $jarRegular, $jarSimples, $banco, $launcher)) {
    if (-not (Test-Path $arquivo)) {
        throw "Arquivo obrigatório ausente: $arquivo. Compile os motores (mvnw package) antes."
    }
}

$pacote = Get-Content (Join-Path $raiz 'app\package.json') -Raw | ConvertFrom-Json
$versao = if ($pacote.version) { $pacote.version } else { '1.0.0' }
$carimbo = Get-Date -Format 'yyyy-MM-dd HH:mm'
$commit = ''
try {
    $commit = (& git -C $raiz rev-parse --short HEAD 2>$null).Trim()
    $sujo = (& git -C $raiz status --porcelain 2>$null)
    if ($sujo) { $commit = "$commit (working tree com alterações)" }
} catch { }

$anterior = $ErrorActionPreference
$ErrorActionPreference = 'Continue'
$versaoJava = ((& (Join-Path $javaHome 'bin\java.exe') -version 2>&1) | Select-Object -First 1)
$versaoJlink = (& $jlink --version)
$ErrorActionPreference = $anterior

Write-Host ""
Write-Host "  Frete Líquido — build portátil $versao" -ForegroundColor White
Write-Host "  Java $versaoJlink · Node $versaoNode · .NET Framework 4.8" -ForegroundColor DarkGray
Write-Host "  Destino: $destino" -ForegroundColor DarkGray

Write-Etapa "Limpando o destino"
if (Test-Path $destino) { Remove-Item -Recurse -Force $destino }
New-Item -ItemType Directory -Force -Path $destino, "$destino\app", "$destino\motores", "$destino\calculadora\db", "$destino\node", "$destino\logs", "$destino\dados" | Out-Null

Write-Etapa "Copiando a interface (app/)"
$robocopy = @(
    (Join-Path $raiz 'app'), "$destino\app",
    '/E', '/XD', 'node_modules', '/XF', '*.test.js', 'perfis.json',
    '/NFL', '/NDL', '/NJH', '/NJS', '/NP'
)
& robocopy @robocopy | Out-Null
if ($LASTEXITCODE -ge 8) { throw "robocopy falhou ao copiar app/ (exit $LASTEXITCODE)." }

Write-Etapa "Copiando os motores e a base tributária"
Copy-Item $jarRegular "$destino\motores\api-regime-geral.jar"
Copy-Item $jarSimples "$destino\motores\api-simples-nacional.jar"
Copy-Item $banco "$destino\calculadora\db\calculadora-pro.db"
Copy-Item $nodeExe "$destino\node\node.exe"
Copy-Item (Join-Path $raiz 'LICENSE') $destino
Copy-Item (Join-Path $raiz 'THIRD_PARTY_NOTICES.md') $destino

Write-Etapa "Gerando o JRE enxuto (jlink)"
$modulos = @(
    'java.base', 'java.logging', 'java.naming', 'java.sql', 'java.management',
    'java.instrument', 'java.desktop', 'java.xml', 'java.net.http', 'java.security.jgss',
    'java.rmi', 'java.compiler', 'jdk.unsupported', 'jdk.crypto.ec', 'jdk.crypto.cryptoki',
    'jdk.management'
) -join ','
& $jlink --add-modules $modulos --strip-debug --no-header-files --no-man-pages `
    --compress=zip-6 --output "$destino\runtime"
if ($LASTEXITCODE -ne 0) { throw "jlink falhou (exit $LASTEXITCODE)." }

Write-Etapa "Compilando o launcher (FreteLiquido.exe)"
& $csc /nologo /target:winexe /optimize+ /codepage:65001 "/win32icon:$icone" `
    /out:"$destino\FreteLiquido.exe" $launcher
if ($LASTEXITCODE -ne 0) { throw "csc falhou (exit $LASTEXITCODE)." }

Write-Etapa "Escrevendo os arquivos de apoio"
$leiaMe = @"
Frete Líquido $versao — pacote portátil (Windows x64)
Build: $carimbo
$commit

O QUE É
  Simulador do custo líquido do frete para quem paga o frete, com apuração
  pelos dois motores oficiais da Reforma Tributária (regime regular e Simples
  Nacional). A interface é a mesma do app web, em tema escuro com destaque magma.

COMO USAR
  1. Dê dois cliques em FreteLiquido.exe.
  2. Na primeira execução o Windows pode exibir "O Windows protegeu o seu PC"
     (SmartScreen) porque o binário não é assinado. Use "Mais informações" e
     "Executar assim mesmo".
  3. A interface abre em uma janela do Edge em modo aplicativo. O ícone na
     bandeja do sistema permite reabrir a janela ou encerrar tudo.

  Não é preciso instalar Node, Java ou .NET: os três vão na pasta. O Edge
  (WebView2) já faz parte do Windows 10/11.

  As fontes Sora e IBM Plex vêm do Google Fonts. Sem internet, o Windows usa a
  fonte padrão do sistema e o restante da interface continua funcionando.

PORTAS E DADOS
  Interface .... 127.0.0.1:5180 (ou a próxima livre)
  Motor regular 127.0.0.1:8080 (ou a próxima livre)
  Simples ...... 127.0.0.1:8082 (ou a próxima livre)
  Logs ......... .\logs
  Cenários ..... .\app\data\perfis.json (criado no primeiro uso)

  Tudo escuta apenas em 127.0.0.1. Se outra cópia do app já estiver no ar, o
  launcher reaproveita os serviços saudáveis em vez de subir duplicado.

ENCERRAR
  Clique com o botão direito no ícone da bandeja e escolha "Encerrar".
  Fechar a janela do Edge não encerra os motores.

REMOÇÃO
  Apague esta pasta. Nada é gravado no registro nem em AppData.

LICENÇAS
  O aplicativo é proprietário (ver LICENSE). Node.js (MIT), Eclipse Temurin
  (GPLv2+CE), Spring Boot e as bibliotecas dos motores mantêm suas licenças;
  os avisos estão em THIRD_PARTY_NOTICES.md.
"@
Set-Content -Path "$destino\LEIA-ME.txt" -Value $leiaMe -Encoding UTF8

$info = @"
Frete Líquido $versao
Build: $carimbo
Commit: $commit
Interface: app/package.json $versao
Java: $versaoJlink (jlink, runtime enxuto)
Node: $versaoNode
Motores: api-regime-geral.jar / api-simples-nacional.jar
Base: calculadora-pro.db
"@
Set-Content -Path "$destino\versao.txt" -Value $info -Encoding UTF8

$tamanho = (Get-ChildItem $destino -Recurse -File | Measure-Object Length -Sum).Sum
$arquivos = (Get-ChildItem $destino -Recurse -File | Measure-Object).Count

Write-Host ""
Write-Host "  Pacote pronto: $destino" -ForegroundColor Green
Write-Host "  $arquivos arquivos · $([math]::Round($tamanho / 1MB, 1)) MB" -ForegroundColor Green
Write-Host "  Executável: $destino\FreteLiquido.exe" -ForegroundColor Green

if ($Zip) {
    Write-Etapa "Gerando o .zip"
    $zipPath = Join-Path (Split-Path -Parent $destino) ("FreteLiquido-" + $versao + "-win-x64.zip")
    if (Test-Path $zipPath) { Remove-Item -Force $zipPath }
    Compress-Archive -Path (Join-Path $destino '*') -DestinationPath $zipPath -CompressionLevel Optimal
    Write-Host "  ZIP: $zipPath ($([math]::Round((Get-Item $zipPath).Length / 1MB, 1)) MB)" -ForegroundColor Green
}
