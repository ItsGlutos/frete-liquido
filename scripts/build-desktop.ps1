# Build de distribuição do Frete Líquido desktop (Windows x64).
#
# Gera a pasta portátil com o app Avalonia autocontido, os sidecars (Node, JRE,
# JARs e banco) e, por padrão, o instalador do Inno Setup. Não exige .NET, Java
# nem Node na máquina de destino.
#
# Uso:
#   .\scripts\build-desktop.ps1
#   .\scripts\build-desktop.ps1 -Zip
#   .\scripts\build-desktop.ps1 -SemInstalador
#   .\scripts\build-desktop.ps1 -Certificado C:\certs\frete-liquido.pfx -SenhaCertificado '...'
#
# Pré-requisitos de build: SDK .NET 8, JDK 21+ (jlink), Node 20+ e Inno Setup 6/7
# quando o instalador não for pulado.

[CmdletBinding()]
param(
    [string] $Versao,
    [string] $Destino,
    [switch] $SemInstalador,
    [switch] $Zip,
    [switch] $PularTestes,
    [string] $Certificado,
    [string] $SenhaCertificado,
    [string] $TimestampUrl = 'http://timestamp.digicert.com'
)

$ErrorActionPreference = 'Stop'
$raiz = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$artefatos = Join-Path $raiz 'artefatos'
if (-not $Destino) { $Destino = Join-Path $artefatos 'FreteLiquido' }
$destino = [System.IO.Path]::GetFullPath($Destino).TrimEnd('\')

if (-not $destino.StartsWith(($artefatos.TrimEnd('\') + '\'), [StringComparison]::OrdinalIgnoreCase)) {
    throw "O destino precisa ficar dentro de $artefatos (recebido: $destino)."
}

function Write-Etapa([string] $texto) {
    Write-Host ''
    Write-Host "> $texto" -ForegroundColor Cyan
}

function Resolve-DotnetComSdk {
    $candidatos = @()
    $noPath = Get-Command dotnet -CommandType Application -ErrorAction SilentlyContinue |
        Select-Object -First 1
    if ($noPath) { $candidatos += $noPath.Source }
    $candidatos += (Join-Path $env:LOCALAPPDATA 'Microsoft\dotnet\dotnet.exe')
    $candidatos += (Join-Path $env:ProgramFiles 'dotnet\dotnet.exe')

    foreach ($candidato in ($candidatos | Select-Object -Unique)) {
        if (-not $candidato -or -not (Test-Path $candidato)) { continue }
        $anterior = $ErrorActionPreference
        $ErrorActionPreference = 'Continue'
        try {
            $sdks = & $candidato --list-sdks 2>&1 | Where-Object { $_ -match '^\d+\.\d+\.' }
        } finally {
            $ErrorActionPreference = $anterior
        }
        if ($sdks) { return $candidato }
    }

    throw 'Nenhum SDK .NET encontrado. Instale o SDK 8 e tente de novo.'
}

function Resolve-JavaHome {
    if ($env:JAVA_HOME) {
        $jlink = Join-Path $env:JAVA_HOME 'bin\jlink.exe'
        if (Test-Path $jlink) { return $env:JAVA_HOME }
    }

    $comando = Get-Command jlink -ErrorAction SilentlyContinue
    if ($comando) { return (Split-Path -Parent (Split-Path -Parent $comando.Source)) }
    throw 'jlink não encontrado. Instale um JDK 21+ e ajuste JAVA_HOME.'
}

function Resolve-Iscc {
    $candidatos = @()
    if ($env:INNO_SETUP) { $candidatos += (Join-Path $env:INNO_SETUP 'ISCC.exe') }
    $comando = Get-Command ISCC.exe -ErrorAction SilentlyContinue
    if ($comando) { $candidatos += $comando.Source }
    $candidatos += (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe')
    $candidatos += 'C:\Program Files\Inno Setup 7\ISCC.exe'
    $candidatos += 'C:\Program Files\Inno Setup 6\ISCC.exe'
    $candidatos += 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe'

    foreach ($candidato in ($candidatos | Select-Object -Unique)) {
        if ($candidato -and (Test-Path $candidato)) { return $candidato }
    }

    throw 'ISCC.exe não encontrado. Instale o Inno Setup 6/7 ou use -SemInstalador.'
}

function Resolve-Signtool {
    $comando = Get-Command signtool.exe -ErrorAction SilentlyContinue
    if ($comando) { return $comando.Source }

    $kits = 'C:\Program Files (x86)\Windows Kits\10\bin'
    if (Test-Path $kits) {
        $achado = Get-ChildItem $kits -Filter signtool.exe -Recurse -ErrorAction SilentlyContinue |
            Where-Object { $_.FullName -match '\\x64\\signtool\.exe$' } |
            Sort-Object FullName -Descending |
            Select-Object -First 1
        if ($achado) { return $achado.FullName }
    }

    throw 'signtool.exe não encontrado. Instale o Windows SDK ou remova -Certificado.'
}

function Get-VersaoDoProjeto {
    [xml] $props = Get-Content (Join-Path $raiz 'desktop\Directory.Build.props') -Raw
    $grupos = @($props.Project.PropertyGroup)
    foreach ($grupo in $grupos) {
        if ($grupo.Version) { return [string] $grupo.Version }
    }
    return '1.0.0'
}

function Invoke-Nativo([string] $arquivo, [string[]] $argumentos, [string] $etapa) {
    & $arquivo @argumentos
    if ($LASTEXITCODE -ne 0) {
        throw "$etapa falhou (exit $LASTEXITCODE)."
    }
}

$versao = if ($Versao) { $Versao.Trim() } else { Get-VersaoDoProjeto }
if ($versao -notmatch '^\d+\.\d+\.\d+') {
    throw "Versão inválida: $versao (use MAJOR.MINOR.PATCH)."
}

$dotnet = Resolve-DotnetComSdk
$javaHome = Resolve-JavaHome
$jlink = Join-Path $javaHome 'bin\jlink.exe'

$node = Get-Command node -CommandType Application -ErrorAction SilentlyContinue |
    Select-Object -First 1
if (-not $node) { throw 'Node.js 20+ não encontrado no PATH.' }
$nodeExe = $node.Source

$jarRegular = Join-Path $raiz 'target\api-regime-geral.jar'
$jarSimples = Join-Path $raiz 'simples-nacional\target\api-simples-nacional.jar'
$banco = Join-Path $raiz 'calculadora\db\calculadora-pro.db'
$projeto = Join-Path $raiz 'desktop\src\FreteLiquido.Desktop\FreteLiquido.Desktop.csproj'
$iss = Join-Path $raiz 'desktop\instalador\FreteLiquido.iss'
$icone = Join-Path $raiz 'desktop\src\FreteLiquido.Desktop\Assets\frete-liquido.ico'

foreach ($arquivo in @($jarRegular, $jarSimples, $banco, $projeto, $icone)) {
    if (-not (Test-Path $arquivo)) {
        throw "Arquivo obrigatório ausente: $arquivo. Compile os motores e o banco antes."
    }
}

$commit = ''
try {
    $commit = (& git -C $raiz rev-parse --short HEAD 2>$null).Trim()
    $sujo = (& git -C $raiz status --porcelain 2>$null)
    if ($sujo) { $commit = "$commit (working tree com alterações)" }
} catch { }

$versaoJava = $null
$anteriorErro = $ErrorActionPreference
$ErrorActionPreference = 'Continue'
try {
    $versaoJava = (& (Join-Path $javaHome 'bin\java.exe') -version 2>&1 | Select-Object -First 1)
} finally {
    $ErrorActionPreference = $anteriorErro
}
$versaoNode = (& $nodeExe -v).Trim()
$sdkVersao = & $dotnet --version

Write-Host ''
Write-Host "  Frete Líquido - build desktop $versao" -ForegroundColor White
Write-Host "  Java: $versaoJava" -ForegroundColor DarkGray
Write-Host "  Node: $versaoNode · .NET SDK: $sdkVersao" -ForegroundColor DarkGray
Write-Host "  Destino: $destino" -ForegroundColor DarkGray

if (-not $PularTestes) {
    Write-Etapa 'Rodando os testes'
    Push-Location $raiz
    try {
        Invoke-Nativo $dotnet @('test', 'desktop\FreteLiquido.sln', '-c', 'Release', '--nologo') 'dotnet test'
        Push-Location (Join-Path $raiz 'app')
        try {
            Invoke-Nativo 'node' @('--test') 'node --test'
        } finally {
            Pop-Location
        }
    } finally {
        Pop-Location
    }
}

Write-Etapa 'Publicando o app autocontido (win-x64)'
if (Test-Path $destino) { Remove-Item -Recurse -Force $destino }
New-Item -ItemType Directory -Force -Path $destino | Out-Null

Push-Location $raiz
try {
    Invoke-Nativo $dotnet @(
        'publish', $projeto,
        '-c', 'Release',
        '-r', 'win-x64',
        '--self-contained', 'true',
        '-p:PublishSingleFile=true',
        '-p:IncludeNativeLibrariesForSelfExtract=true',
        '-p:EnableCompressionInSingleFile=true',
        '-p:DebugType=None',
        "-p:Version=$versao",
        '-o', $destino
    ) 'dotnet publish'
} finally {
    Pop-Location
}

$exe = Join-Path $destino 'FreteLiquido.exe'
if (-not (Test-Path $exe)) { throw "O executável não foi gerado em $exe." }

if ($Certificado) {
    Write-Etapa 'Assinando o executável'
    $signtool = Resolve-Signtool
    $argumentos = @('sign', '/fd', 'SHA256', '/tr', $TimestampUrl, '/td', 'SHA256')
    if (Test-Path $Certificado) {
        $argumentos += @('/f', (Resolve-Path $Certificado).Path)
        if ($SenhaCertificado) { $argumentos += @('/p', $SenhaCertificado) }
    } else {
        $argumentos += @('/sha1', $Certificado)
    }
    $argumentos += $exe
    Invoke-Nativo $signtool $argumentos 'signtool sign (app)'
}

Write-Etapa 'Copiando a interface e os motores'
$appDestino = Join-Path $destino 'app'
& robocopy (Join-Path $raiz 'app') $appDestino /E /XD node_modules /XF *.test.js perfis.json 'perfis.invalido-*.json' /NFL /NDL /NJH /NJS /NP | Out-Null
if ($LASTEXITCODE -ge 8) { throw "robocopy falhou ao copiar app/ (exit $LASTEXITCODE)." }

New-Item -ItemType Directory -Force -Path (Join-Path $destino 'motores'), (Join-Path $destino 'calculadora\db'), (Join-Path $destino 'node'), (Join-Path $destino 'licencas') | Out-Null
Copy-Item $jarRegular (Join-Path $destino 'motores\api-regime-geral.jar')
Copy-Item $jarSimples (Join-Path $destino 'motores\api-simples-nacional.jar')
Copy-Item $banco (Join-Path $destino 'calculadora\db\calculadora-pro.db')
Copy-Item $nodeExe (Join-Path $destino 'node\node.exe')
Copy-Item (Join-Path $raiz 'LICENSE') $destino
Copy-Item (Join-Path $raiz 'THIRD_PARTY_NOTICES.md') $destino
Copy-Item (Join-Path $raiz 'TRANSPARENCY.md') $destino
Copy-Item (Join-Path $raiz 'desktop\src\FreteLiquido.Desktop\Assets\Fontes\LICENCA-SORA.txt') (Join-Path $destino 'licencas\SORA.txt')
Copy-Item (Join-Path $raiz 'desktop\src\FreteLiquido.Desktop\Assets\Fontes\LICENCA-IBM-PLEX.txt') (Join-Path $destino 'licencas\IBM-PLEX.txt')

$perfis = Join-Path $destino 'app\data\perfis.json'
if (Test-Path $perfis) { Remove-Item -Force $perfis }

Write-Etapa 'Gerando o JRE enxuto (jlink)'
$modulos = @(
    'java.base', 'java.logging', 'java.naming', 'java.sql', 'java.management',
    'java.instrument', 'java.desktop', 'java.xml', 'java.net.http', 'java.security.jgss',
    'java.rmi', 'java.compiler', 'jdk.unsupported', 'jdk.crypto.ec', 'jdk.crypto.cryptoki',
    'jdk.management'
) -join ','
Invoke-Nativo $jlink @(
    '--add-modules', $modulos,
    '--strip-debug',
    '--no-header-files',
    '--no-man-pages',
    '--compress=zip-6',
    '--output', (Join-Path $destino 'runtime')
) 'jlink'

$javaEmpacotado = Join-Path $destino 'runtime\bin\java.exe'
$nodeEmpacotado = Join-Path $destino 'node\node.exe'
foreach ($arquivo in @($javaEmpacotado, $nodeEmpacotado, (Join-Path $destino 'app\server.js'))) {
    if (-not (Test-Path $arquivo)) { throw "Pacote incompleto: $arquivo." }
}

Write-Etapa 'Escrevendo os arquivos de apoio'
$carimbo = Get-Date -Format 'yyyy-MM-dd HH:mm'
$leiaMe = @"
Frete Líquido $versao — pacote portátil (Windows x64)
Build: $carimbo
$commit

O QUE É
  Simulador do custo líquido do frete para quem paga o frete, com apuração
  pelos dois motores oficiais da Reforma Tributária (regime regular e Simples
  Nacional). A interface é nativa (Avalonia), em tema escuro com destaque magma.

COMO USAR
  1. Dê dois cliques em FreteLiquido.exe.
  2. Na primeira execução o Windows pode exibir "O Windows protegeu o seu PC"
     (SmartScreen) porque o binário não é assinado. Use "Mais informações" e
     "Executar assim mesmo".
  3. A janela abre direto; fechá-la manda o app para a bandeja. O menu da
     bandeja reabre ou encerra tudo.

  Não é preciso instalar .NET, Node ou Java: os três vão na pasta.

PORTAS E DADOS
  Interface .... 127.0.0.1:5180 (ou a próxima livre)
  Motor regular 127.0.0.1:8080 (ou a próxima livre)
  Simples ...... 127.0.0.1:8082 (ou a próxima livre)
  Logs ......... .\logs
  Cenários ..... .\app\data\perfis.json (criado no primeiro uso)

  Tudo escuta apenas em 127.0.0.1. Se outra cópia do app já estiver no ar, o
  supervisor reaproveita os serviços saudáveis em vez de subir duplicado.

ENCERRAR
  Clique com o botão direito no ícone da bandeja e escolha "Sair".
  Fechar a janela não encerra os motores; o app continua na bandeja.

REMOÇÃO
  Apague esta pasta. Nada é gravado no registro. Se você instalou pelo
  instalador, use Configurações > Aplicativos > Frete Líquido.

LICENÇAS E ORIGEM
  O aplicativo é proprietário (ver LICENSE). Node.js (MIT), Eclipse Temurin
  (GPLv2+CE), Spring Boot e as bibliotecas mantêm suas licenças; os avisos estão
  em THIRD_PARTY_NOTICES.md e em licencas/.

  CBS/IBS são apurados por dois motores publicados pela Receita Federal do Brasil,
  sob licença MIT:
    - Calculadora RTC - Regime Regular (versão incorporada 1.7.2)
      https://github.com/ReceitaFederal/calculadora-rtc-regime-regular
    - Calculadora RTC - Simples Nacional (versão incorporada 1.0.2)
      https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional

  O Frete Líquido é um produto independente e não é afiliado, mantido,
  patrocinado ou endossado pela Receita Federal do Brasil ou pelo SERPRO.
  Origem e escopo da licença: TRANSPARENCY.md.
"@
Set-Content -Path (Join-Path $destino 'LEIA-ME.txt') -Value $leiaMe -Encoding UTF8

$info = @"
Frete Líquido $versao
Build: $carimbo
Commit: $commit
Java: $versaoJava (jlink)
Node: $versaoNode
App: Avalonia .NET 8, autocontido win-x64
Motores: api-regime-geral.jar (Receita Federal, MIT, 1.7.2) / api-simples-nacional.jar (Receita Federal, MIT, 1.0.2)
Motor regular: https://github.com/ReceitaFederal/calculadora-rtc-regime-regular
Motor Simples: https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional
Transparência: TRANSPARENCY.md
Base: calculadora-pro.db
Assinatura: $(if ($Certificado) { 'assinado' } else { 'não assinado' })
"@
Set-Content -Path (Join-Path $destino 'versao.txt') -Value $info -Encoding UTF8

$arquivos = (Get-ChildItem $destino -Recurse -File | Measure-Object).Count
$tamanho = (Get-ChildItem $destino -Recurse -File | Measure-Object Length -Sum).Sum
Write-Host ''
Write-Host "  Pacote pronto: $destino" -ForegroundColor Green
Write-Host "  $arquivos arquivos · $([math]::Round($tamanho / 1MB, 1)) MB" -ForegroundColor Green
Write-Host "  Executável: $exe" -ForegroundColor Green

if (-not $SemInstalador) {
    Write-Etapa 'Gerando o instalador (Inno Setup)'
    if (-not (Test-Path $iss)) { throw "Script do instalador ausente: $iss." }

    $iscc = Resolve-Iscc
    $saidaInstalador = Join-Path $artefatos 'instalador'
    New-Item -ItemType Directory -Force -Path $saidaInstalador | Out-Null
    $baseInstalador = "FreteLiquido-$versao-instalador"
    $instalador = Join-Path $saidaInstalador "$baseInstalador.exe"
    if (Test-Path $instalador) { Remove-Item -Force $instalador }

    Invoke-Nativo $iscc @(
        "/DVersao=$versao",
        "/DPacote=$destino",
        "/DOutputDir=$saidaInstalador",
        "/DOutputBaseFilename=$baseInstalador",
        $iss
    ) 'ISCC'

    if (-not (Test-Path $instalador)) { throw "O instalador não foi gerado em $instalador." }

    if ($Certificado) {
        Write-Etapa 'Assinando o instalador'
        $signtool = Resolve-Signtool
        $argumentos = @('sign', '/fd', 'SHA256', '/tr', $TimestampUrl, '/td', 'SHA256')
        if (Test-Path $Certificado) {
            $argumentos += @('/f', (Resolve-Path $Certificado).Path)
            if ($SenhaCertificado) { $argumentos += @('/p', $SenhaCertificado) }
        } else {
            $argumentos += @('/sha1', $Certificado)
        }
        $argumentos += $instalador
        Invoke-Nativo $signtool $argumentos 'signtool sign (instalador)'
    } else {
        Write-Host '  Aviso: instalador sem assinatura. O SmartScreen vai avisar; informe um -Certificado para assinar.' -ForegroundColor Yellow
    }

    Write-Host "  Instalador: $instalador ($([math]::Round((Get-Item $instalador).Length / 1MB, 1)) MB)" -ForegroundColor Green
}

if ($Zip) {
    Write-Etapa 'Gerando o .zip portátil'
    $zipPath = Join-Path $artefatos "FreteLiquido-$versao-win-x64.zip"
    if (Test-Path $zipPath) { Remove-Item -Force $zipPath }
    Compress-Archive -Path (Join-Path $destino '*') -DestinationPath $zipPath -CompressionLevel Optimal
    Write-Host "  ZIP: $zipPath ($([math]::Round((Get-Item $zipPath).Length / 1MB, 1)) MB)" -ForegroundColor Green
}
