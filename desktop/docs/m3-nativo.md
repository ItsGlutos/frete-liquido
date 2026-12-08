# M3 — cenários, exportação, bandeja e recibo nativo

**Data:** 08/12/2026 · **Status:** concluído · **Versão:** 0.5.0
**M4:** concluído em 08/12/2026 — ver [m4-nativo.md](m4-nativo.md).

## O que foi entregue

O M3 fecha a operação do dia a dia: o cenário da Norte pode sair e voltar do disco, o resultado
inteiro pode ser exportado em JSON, a Memória passa a ser o recibo do próprio Norte e a janela
sobrevive ao fechamento na bandeja sem abrir uma segunda instância.

1. **Cenário em arquivo.** O formulário ganhou abrir, salvar, exportar e restaurar. O arquivo tem
   envelope e versão próprios (`frete-liquido.cenario`, versão 1), valida todos os campos antes de
   aplicar e informa o erro em português quando o JSON não é um cenário desta versão. Nome, valor,
   modalidade, operação, rota, ano, regime da pagadora, mês e dias são preservados.
2. **Exportação JSON nativa.** O botão de exportar grava um retrato `frete-liquido.relatorio`
   (versão 1) com o cenário, a resposta do Norte e, quando ainda correspondem ao cenário atual, o
   Horizonte (`/api/reforma`) e o Comparador (`/api/comparar`). O arquivo é indentado, em UTF-8, e
   ignora resultados de um cenário anterior que ainda não foi recalculado.
3. **Memória do Norte.** A Memória deixou de chamar `/api/simular` no app nativo. Ela usa a mesma
   resposta de `/api/norte` que alimenta a tela principal e mostra o cenário consultado, a base
   2026, o cenário alvo, a composição do crédito por tributo, a diferença vs. hoje, o preço-teto,
   a série anual, os avisos e as premissas devolvidas pelo motor. O painel da direita preserva a
   consulta e a resposta em JSON para auditoria; o cabeçalho mostra a certeza e a proveniência.
4. **Bandeja, instância única e atalhos.** Fechar a janela a esconde na bandeja; o menu da bandeja
   reabre ou encerra o app. Uma segunda execução apenas sinaliza a primeira e sai com código 0,
   em vez de abrir outra janela. Atalhos: `Ctrl+1…4` para as abas, `Ctrl+S` salvar cenário,
   `Ctrl+O` abrir cenário, `Ctrl+E` exportar e `F5` recalcular.
5. **Estados vazios e responsividade.** A Memória tem um estado próprio antes do primeiro cálculo
   e as mensagens de arquivo aparecem em um aviso flutuante com fechar. A largura mínima de
   1240 px foi conferida com a janela real, sem corte do painel de cenário.

![Norte com o novo toolbar de arquivo](../../docs/redesign/desktop-nativo/m3-norte.png)

![Recibo do Norte](../../docs/redesign/desktop-nativo/m3-memoria.png)

![Recibo: série anual, avisos e premissas](../../docs/redesign/desktop-nativo/m3-memoria-fim.png)

## Mapa do código

| Peça | Arquivo |
|---|---|
| Envelope, validação e nome do cenário | `Modelos/Cenario.cs`, `Servicos/ServicoCenarios.cs` |
| Retrato exportável | `Servicos/ServicoExportacao.cs` |
| Seletores nativos de arquivo | `Servicos/ArmazenamentoArquivos.cs` |
| Instância única (mutex + evento) | `Servicos/InstanciaUnica.cs` |
| Comandos de arquivo e aviso global | `ViewModels/PrincipalViewModel.cs` |
| Aplicar/ler o cenário no formulário | `ViewModels/CalculadoraViewModel.cs` |
| Recibo nativo do Norte | `ViewModels/MemoriaViewModel.cs` |
| Toolbar, atalhos e toast | `Views/CalculadoraView.axaml`, `Views/MainWindow.axaml` |
| Bandeja, fechamento e ativação | `App.axaml.cs`, `Program.cs` |

## Formato do cenário

```json
{
  "formato": "frete-liquido.cenario",
  "versao": 1,
  "salvoEm": "2026-12-08T15:20:28.7823446-03:00",
  "aplicativo": { "nome": "Frete Líquido", "versao": "0.5.0" },
  "cenario": {
    "nome": "SP → BA · 2027",
    "valorFrete": 1000.00,
    "perfil": "REGIME_REGULAR",
    "tipoOperacao": "B2B",
    "ufOrigem": "SP",
    "ufDestino": "BA",
    "ano": 2027,
    "regimePagadora": "NAO_CUMULATIVO",
    "mes": 12,
    "dias": 22
  }
}
```

O leitor recusa formato/versão desconhecidos, valor zero, modalidade, UF, ano ou regime fora do
catálogo, mês fora de 1–12 e dias fora de 1–31. O nome é limitado a 120 caracteres.

## Evidências da rodada

| Verificação | Resultado |
|---|---|
| Build da solução | 0 avisos, 0 erros (SDK 8.0.428) |
| Testes | **43/43** (32 no Core + 11 no Desktop) |
| Cenário salvo pela janela real | envelope `frete-liquido.cenario`, versão 1, com todos os campos preservados |
| Relatório exportado pela janela real | `norte` com 8 anos, `horizonte` com 9 anos e `comparador` com 3 transportadoras |
| Instância única | primeira janela escondida + segunda execução saiu com código 0 e a primeira voltou visível |
| Atalhos | `Ctrl+2` abriu Horizonte e `Ctrl+4` abriu Memória na janela real |
| Memória (R$ 1.000, SP → BA, 2027) | crédito 2033 27,00%; ΔCusto +R$ 7,50 em 2027 e −R$ 107,50 em 2033; teto R$ 991,12 |
| Largura mínima (1240 px lógicos) | Norte e Memória sem corte horizontal; painel de cenário inteiro visível |
| Verificação estática de XAML | 10 `.axaml`, 56 `.cs` e 104 tipos mapeados; XML, recursos e bindings OK |
| Tokens | `scripts/gerar-tokens.ps1 -Conferir` sem diferenças |
| App web | 95/95 testes; nenhuma alteração nesta rodada |

## Decisões e limites

- **Cenário é entrada, relatório é retrato.** O arquivo de cenário só guarda o formulário; o
  relatório guarda o cenário e as respostas recebidas. Isso evita reabrir um cenário antigo com
  números de outro ano sem perceber.
- **Exportação coerente.** Se o cenário mudou e a consulta de Horizonte/Comparador ainda não
  voltou, esses blocos ficam fora do JSON; o Norte só entra se for a resposta do cenário atual.
- **Fechar não encerra.** O comportamento padrão é ir para a bandeja. O menu da bandeja tem
  “Abrir Frete Líquido” e “Sair”; sem a bandeja, fechar encerra normalmente.
- **Sem histórico automático.** Não há lista de recentes, autosave nem restauração de sessão; o
  usuário escolhe o arquivo. A exportação não substitui a apuração fiscal.
- **Atalhos de teclado, não de sistema.** O atalho na área de trabalho e no menu Iniciar entra no
  instalador do M4; nesta etapa o app oferece os atalhos dentro da janela e na bandeja.
- **Ainda sem pacote.** O app continua rodando do build output e dependendo dos sidecars; o M4
  publica autocontido, assina e empacota os motores e o Node.
- **Nada foi commitado.**

## Como repetir

```powershell
cd desktop
dotnet build FreteLiquido.sln
dotnet test tests/FreteLiquido.Core.Tests
dotnet test tests/FreteLiquido.Desktop.Tests
dotnet run --project src/FreteLiquido.Desktop
```

Na janela: `Ctrl+S` salva o cenário, `Ctrl+O` abre, `Ctrl+E` exporta e `F5` recalcula. Para
conferir a instância única, feche a janela (ela vai para a bandeja) e execute o app outra vez.

## Próximo passo (M4, concluído)

1. `publish` autocontido e cópia dos sidecars (Node, JRE, JARs, banco e logs).
2. Instalador com atalhos, assinatura e atualização.
3. Substituir `artefatos/FreteLiquido/` (launcher Edge) pelo executável nativo.
4. Smoke test em máquina limpa, sem .NET/Java/Node instalados.

Concluído no [M4](m4-nativo.md): publish, sidecars, instalador por usuário, substituição
do launcher e teste com ambiente limpo. A assinatura ficou implementada como opção, mas
sem certificado de produção nesta rodada; a atualização in-app ficou para depois.
