# Aba "Afinidades" no Livro de Regras + inserir imagens nas abas editáveis

Data: 2026-11-30 · Versão alvo: próxima após 2.2.0

## Intenção

O sistema de Afinidades (2.2.0) não tem casa no Livro de Regras: a única referência visual, a imagem
da Matriz Elemental, está presa no topo de Graus & Círculos, e não há texto explicando afinidades.
O usuário quer uma aba própria, **Afinidades**, com a Matriz e um texto que o Auditor de Regras
escreve em Markdown, como já faz em Sistema Básico, Graus & Círculos e As Estrelas.

Junto com isso, o Auditor deve poder **inserir imagens próprias** no texto e escolher onde elas
ficam na página — nas abas editáveis, exceto Graus & Círculos (ver Não-objetivos).

## Objetivos

1. Nova aba **Afinidades** no Livro de Regras, logo **depois de Características** (ordem final:
   Sistema Básico, Características, Afinidades, Graus & Círculos, [Habilidades Passivas], Tabela de
   Níveis, As Estrelas, Históricos, Equipagem).
2. Conteúdo da aba = Markdown, com a mesma mecânica das 3 abas editáveis existentes: texto padrão
   vindo de um arquivo-fonte em `Docs/Sistema RPG/`, sobrescrita do Auditor salva em
   `RulebookDocumentOverride` (slug `afinidades`), botão "Restaurar padrão". Dividida em seções
   navegáveis como as outras (Livro de Regras R0004).
3. A imagem da Matriz Elemental **sai de Graus & Círculos** e passa a estar no texto padrão da aba
   Afinidades. Escolas de Magia continua onde está.
4. Na página Auditoria: Livro de Regras, as caixas de Markdown de **Sistema Básico, As Estrelas e
   Afinidades** ganham um botão **"Inserir imagem"** (Graus & Círculos não):
   - o Auditor escolhe um arquivo; ele é enviado pelo serviço de imagens que já existe
     (`POST /api/images`, mesmas validações de formato/tamanho);
   - o Auditor escolhe **alinhamento** (esquerda / centro / direita — esquerda e direita com o texto
     fluindo ao redor) e **largura** (ex.: pequena / média / grande / largura total, ou percentual);
     opcionalmente uma legenda;
   - a referência é inserida no Markdown **na posição do cursor**. A posição da imagem na página é a
     posição dela no texto; o Auditor pode recortar/colar a linha para movê-la;
   - o texto é salvo pelo mesmo fluxo de hoje (salvar a caixa).
5. A imagem inserida aparece no Livro de Regras com o alinhamento e a largura escolhidos, também
   para visitantes não autenticados (o `/images/` já é servido publicamente pelo nginx).

## Não-objetivos

- Não mostrar a Tabela de Afinidades (valores Eficiência/Dano) nem dados da Auditoria na aba — a
  Auditoria R0016 diz que essa tabela não aparece no Livro de Regras, e isso não muda.
- Não converter as outras imagens fixas (Escolas de Magia, Calendário Alkeriano) para o Markdown.
- **Sem botão "Inserir imagem" em Graus & Círculos** (decisão do usuário). Esse texto também é
  reescrito pelo próprio sistema (`LivroDeRegrasEfeitosSync` / `GrausECirculosMarkdown` trocam ou
  removem o bloco `##` de um Efeito quando o catálogo muda), e o usuário não precisa de imagens ali.
  A sincronização não muda.
- Não criar galeria/gestão/exclusão de imagens do Auditor, nem limpeza de imagens não usadas.
- Não incluir a aba Afinidades no Compêndio de Regras.
- Nenhum efeito em cálculo de ficha (mesmo aviso fixo da página de Auditoria vale).

## Anti-objetivos (falha mesmo que "funcione")

- Uma imagem que quebra o layout no celular (largura fixa em px que estoura a tela).
- O Auditor precisar escrever HTML/sintaxe na mão para alinhar uma imagem.
- Abrir caminho de XSS: o arquivo enviado continua validado por magic number (ImagesController) e o
  que o botão insere no texto não pode depender de HTML livre além do que o Markdown já aceita hoje.
- Emojis na UI — usar ícones MudBlazor.

## Restrições

- `Docs/` é a fonte da verdade: atualizar antes do código
  - `Requisitos - Livro de Regras.md`: R0001 (oito documentos, ordem nova, Afinidades depois de
    Características), R0002 (Graus & Círculos passa a ter só Escolas de Magia), novo requisito para
    a aba Afinidades (Matriz no texto padrão) — continuar a numeração.
  - `Requisitos - Auditoria de Regras.md`: R0002 passa a listar 4 documentos; novo requisito para o
    botão "Inserir imagem" (alinhamento, largura, legenda, inserção no cursor; não existe na caixa
    de Graus & Círculos).
  - Novo arquivo-fonte `Docs/Sistema RPG/Afinidades.md` com o texto padrão.
- O novo `.md` vira recurso embutido em `RuinaRPG.Infrastructure.csproj` e é lido em runtime:
  atualizar a lista de arquivos runtime-parsed no `CLAUDE.md` (14 → 15).
- TDD obrigatório; build com 0 avisos; testes por projeto, um de cada vez.
- Redes de segurança que **vão mudar de propósito** e precisam ser regeneradas com justificativa no
  commit: `LivroDeRegrasCongeladoTests` (nova aba, Matriz saindo de Graus & Círculos) e, se a
  superfície HTTP mudar, `rotas-da-api.txt`. Esperado: só um slug novo aceito, sem rota nova.
- Seguir a estrutura 2.0.0 (componentes compartilhados no cliente; nada de duplicar o botão por aba).
- Sem migration nova, a menos que o builder ache necessário (o slug cabe na tabela existente).

## Decisões já tomadas

- **Do usuário:** a aba mostra só a imagem e o texto. A Matriz Elemental sai de Graus & Círculos e
  vai para a aba Afinidades. O botão de inserir imagem fica nas abas editáveis exceto Graus & Círculos.
- **Minhas (o usuário pode contestar):**
  - texto padrão de `Afinidades.md`: título, um parágrafo curto de introdução apontando que o
    Auditor completa o texto, e a imagem da Matriz (`/rulebook/Matriz_Elemental.png`, o arquivo
    estático que já existe) centralizada e com largura total;
  - posição = posição no texto + alinhamento/largura (não arrastar e soltar);
  - divisão em seções no `##`, como Sistema Básico;
  - o `Afinidades.md` do vault referencia a Matriz pelo caminho do app
    (`/rulebook/Matriz_Elemental.png`) com a sintaxe de alinhamento escolhida, para ela fazer parte do
    texto editável (o Auditor pode movê-la ou removê-la; "Restaurar padrão" a traz de volta). Custo
    aceito: no Obsidian a imagem não aparece e a marcação de alinhamento aparece como texto. O
    comentário em `RulebookRenderer.cs` sobre manter imagens fora dos `.md` passa a valer só para
    Escolas de Magia e Calendário.

## Deixado para o builder

- Sintaxe Markdown exata que representa alinhamento/largura/legenda (ex.: atributos genéricos do
  Markdig `{.classe}` sobre a imagem, já ligados por `UseAdvancedExtensions`, ou outra), e as
  classes CSS no `LivroDeRegras.razor.css` — com a condição de serem responsivas e legíveis para quem
  edita o Markdown à mão.
- Como capturar a posição do cursor no `MudTextField` (JS interop pequeno) e o formato do diálogo
  de inserir (MudDialog com escolha de arquivo, alinhamento, largura, legenda).
- Se o fallback, quando não há cursor conhecido, é inserir no fim do texto.
