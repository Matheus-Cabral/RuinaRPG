# Aba Afinidades + Inserir imagem — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** New editable "Afinidades" tab in the Livro de Regras (after Características) that holds the
Matriz Elemental image, plus an "Inserir imagem" tool in the Auditoria page for Sistema Básico, As
Estrelas and Afinidades.

**Architecture:** "afinidades" becomes a 4th Markdown-override slug: the default text comes from a new
embedded `Docs/Sistema RPG/Afinidades.md`, rendered by `RulebookRenderer` like Sistema Básico. Images
are Markdig figures with generic attributes (a class line right before a `^^^` fence), styled by CSS
classes in `LivroDeRegras.razor.css`. On the client, a pure helper builds and inserts the snippet; a
small component uploads through the existing `POST /api/images` and reads the textarea's current text
and cursor through a tiny JS interop.

**Tech Stack:** .NET 8, ASP.NET Core, Markdig 1.3.2 (`UseAdvancedExtensions`), Blazor WASM + MudBlazor,
xUnit + bUnit + FluentAssertions, Testcontainers PostgreSQL.

**Spec:** `docs/superpowers/specs/2026-11-30-aba-afinidades-design.md`

## Global Constraints

- Branch `release/2.3.0`. No version bump / changelog in this plan (done at the end of the version).
- TDD: failing test first for every unit of behavior. `dotnet build` ends with 0 warnings, 0 errors.
- Run test projects one at a time: `dotnet test tests/RuinaRPG.Tests.Unit`, `dotnet test tests/RuinaRPG.Tests.Client`, `dotnet test tests/RuinaRPG.Tests.Integration` (needs Docker).
- `Docs/` changes go in the same task as the code they specify, written first.
- UI text in Brazilian Portuguese; MudBlazor icons, never emojis.
- No "Inserir imagem" on Graus & Círculos; `LivroDeRegrasEfeitosSync`/`GrausECirculosMarkdown` untouched.
- Escolas de Magia (Graus & Círculos) and the Calendário (As Estrelas) stay injected by the renderer.
- No new migration (the slug fits `RulebookDocumentOverrides`); no new HTTP route (`rotas-da-api.txt` must stay unchanged).

### Image Markdown format (fixed — Task 1 renders it, Task 2 produces it)

```
{.rr-imagem .rr-imagem-<alinhamento> .rr-imagem-<largura>}
^^^
![<alt>](<url>)
^^^ <legenda>
```

- `<alinhamento>` ∈ `esquerda | centro | direita`; `<largura>` ∈ `pequena | media | grande | total`.
- No legenda → the closing line is just `^^^` (no `<figcaption>` is rendered) and `<alt>` is `Imagem`.
- Markdig renders it as `<figure class="rr-imagem rr-imagem-direita rr-imagem-media"><p><img src="…" alt="…" /></p><figcaption>…</figcaption></figure>` (verified against Markdig 1.3.2).

## Review Focus

1. Auditor typed text and, without leaving the box, clicks "Inserir imagem": the inserted text must be built from what is in the textarea **now**, not the last saved copy — typed text is never lost (Task 3 reads value from the DOM; test pins it).
2. Cursor in the middle of a line or paragraph: the figure must still land on its own block (blank line before/after), never splitting a word or breaking a table row (Task 2 tests).
3. Legenda containing `]`, `[` or a line break: must not break the image syntax (Task 2 test).
4. Upload refused (wrong format / too large): the API's message is shown and the text is not changed (Task 3 test).
5. Phone width: floated images must stop floating and take full width; a card must not let a float overflow into the next card (Task 1 CSS, checked visually in Task 4).

---

### Task 1: Server — "afinidades" document, Matriz moved, figure styling

**Files:**
- Create: `Docs/Sistema RPG/Afinidades.md`
- Modify: `Docs/Requisitos/Requisitos - Livro de Regras.md` (R0001, R0002, R0004 table; new R0011)
- Modify: `Docs/Requisitos/Requisitos - Auditoria de Regras.md` (R0002: 4 documents)
- Modify: `CLAUDE.md` (runtime-parsed list: "Fourteen" → "Fifteen", add `Afinidades.md`)
- Modify: `src/RuinaRPG.Infrastructure/RuinaRPG.Infrastructure.csproj` (EmbeddedResource, `LogicalName="Afinidades.md"`)
- Modify: `src/RuinaRPG.Infrastructure/Rules/RulebookRenderer.cs` (`GetDocuments`, `GetDocument`, new `BuildAfinidadesAsync`, `ReadEmbeddedMarkdown`, `ReferenceImagesHtml` without Matriz, class/summary comments)
- Modify: `src/RuinaRPG.Api/Controllers/RulebookDocumentsController.cs` (`ValidSlugs` + summary comment)
- Modify: `src/RuinaRPG.Client/Pages/LivroDeRegras.razor.css` (figure classes)
- Test: `tests/RuinaRPG.Tests.Integration/Controllers/RulebookControllerTests.cs`, `RulebookDocumentsControllerTests.cs`, `tests/RuinaRPG.Tests.Integration/Rules/LivroDeRegrasCongeladoTests.cs` + `livro-de-regras.json`

**Interfaces:**
- Produces: slug `"afinidades"`, title `"Afinidades"`, accepted by `PUT/DELETE /api/rulebook-documents/afinidades` and listed by `GET /api/rulebook-documents` in the order `sistema-basico, graus-e-circulos, estrelas-alkerianas, afinidades`. `GET /api/rulebook` order: `sistema-basico, caracteristicas, afinidades, graus-e-circulos, tabela-de-niveis, estrelas-alkerianas, historicos, equipagem`. CSS classes `rr-imagem`, `rr-imagem-{esquerda,centro,direita}`, `rr-imagem-{pequena,media,grande,total}`.

- [ ] **Step 1: Docs first.**
  - `Docs/Sistema RPG/Afinidades.md`: a `# Afinidades` title, one short intro paragraph (afinidades are the character's affinity with each element; the Matriz below shows how elements and sub-elements relate; the Auditor de Regras completes this text), then the Matriz in the fixed format: `{.rr-imagem .rr-imagem-centro .rr-imagem-total}` / `^^^` / `![Matriz Elemental](/rulebook/Matriz_Elemental.png)` / `^^^ Matriz Elemental`.
  - Livro de Regras R0001: "oito documentos", list Afinidades (`[[Afinidades]]`) right after Características. R0002: only `Escolas_de_Magia.png` stays in Graus & Círculos; say the Matriz moved to the Afinidades tab (R0011). R0004 table: row `Afinidades | ## | uma por seção ## do texto (o padrão não tem nenhuma)`, and add Afinidades to the "abas com seções" sentence. New **R0011** — "A aba Afinidades exibe o texto do Auditor e a Matriz Elemental": Markdown with override (Auditoria R0002), default text from `[[Afinidades]]` with the Matriz centered at full width; images inserted by the Auditor (Auditoria R0022) appear with the chosen alignment/width/legenda, in every editable tab except Graus & Círculos; on narrow screens they stop floating and take full width.
  - Auditoria R0002: 4 documents (add Afinidades).
  - `CLAUDE.md`: update the runtime-parsed file count and list.
  - Run `python3 tools/docs/verificar-wikilinks.py` → no broken links.

- [ ] **Step 2: Write failing integration tests.**
  - `RulebookControllerTests`: the slug-order assertion at line ~31 becomes the new 8-slug order above. The Graus & Círculos assertion at ~65 becomes `grausECirculos.IntroHtml.Should().Contain("/rulebook/Escolas_de_Magia.png").And.NotContain("Matriz_Elemental")`. New `Afinidades_default_renders_the_Matriz_Elemental_as_a_centered_full_width_figure`: `GET /api/rulebook/afinidades` → 200, `Titulo == "Afinidades"`, IntroHtml contains `<figure class="rr-imagem rr-imagem-centro rr-imagem-total">`, `src="/rulebook/Matriz_Elemental.png"` and `<figcaption>Matriz Elemental</figcaption>`.
  - `RulebookDocumentsControllerTests`: rename `List_returns_the_3_documents…` to `List_returns_the_4_documents_all_default_when_no_override_exists`, expect `"sistema-basico", "graus-e-circulos", "estrelas-alkerianas", "afinidades"`. New `An_afinidades_override_with_an_inserted_image_renders_it_with_its_classes_and_caption`: Auditor PUTs to `afinidades` the text `"# Afinidades\n\nTexto.\n\n{.rr-imagem .rr-imagem-direita .rr-imagem-media}\n^^^\n![Mapa](/images/abc.png)\n^^^ Mapa do mundo\n"`; `GET /api/rulebook/afinidades` IntroHtml contains `<figure class="rr-imagem rr-imagem-direita rr-imagem-media">`, `src="/images/abc.png"`, `<figcaption>Mapa do mundo</figcaption>`; DELETE in `finally` to restore.
  - `LivroDeRegrasCongeladoTests.Slugs`: insert `"afinidades"` after `"caracteristicas"`.

- [ ] **Step 3: Run and see them fail.** `dotnet test tests/RuinaRPG.Tests.Integration --filter "FullyQualifiedName~Rulebook|FullyQualifiedName~LivroDeRegrasCongelado"` → FAIL (404 / unknown slug / order / Matriz still present).

- [ ] **Step 4: Implement.** Embedded resource; `ReadEmbeddedMarkdown("afinidades") => ReadResource("Afinidades.md")`; `BuildAfinidadesAsync()` = `SplitIntoSections(await ReadMarkdownAsync("afinidades"), splitLevel: 2)` → `new RulebookDocument("afinidades", "Afinidades", intro, sections)`; wire into both `GetDocuments` (after Características) and `GetDocument`; drop the Matriz `<figure>` from `ReferenceImagesHtml` and update the XML comments that mention it; append `"afinidades"` to `ValidSlugs`.
  CSS in `LivroDeRegras.razor.css`, scoped the file's way (`.rulebook-content ::deep …`), using existing `--rr-*` tokens: `figure.rr-imagem` margin bottom `--rr-space-3`, inner `p` margin 0, `img` `display:block; width:100%; height:auto`; widths 25/50/75/100%; `esquerda` float left + right margin, `direita` float right + left margin, `centro` auto inline margins; `figcaption` small, centered, `--rr-text-muted`; `.rulebook-content::after { content:""; display:block; clear:both }` so floats stay inside their card; `@media (max-width: 600px)` → `.rr-imagem` `float:none; width:100%; margin-inline:0`.

- [ ] **Step 5: Regenerate the frozen snapshot — intended change.** Update `tests/RuinaRPG.Tests.Integration/Rules/livro-de-regras.json` to the new output (e.g. copy the actual value from the failing assertion). `git diff` on it must show **only** (a) the Matriz `<figure>` gone from the `graus-e-circulos` IntroHtml and (b) the new `afinidades` entry. `compendio.json` must not change.

- [ ] **Step 6: Run and see them pass.** Same filter → PASS. Then the whole `dotnet test tests/RuinaRPG.Tests.Integration` → PASS (incl. `RotasDaApiTests` unchanged, `EfeitosNoLivroDeRegrasTests`). `dotnet build` → 0 warnings.

- [ ] **Step 7: Commit** — `feat(livro-de-regras): aba Afinidades com a Matriz Elemental` (body: snapshot regenerated because the Matriz moved and a tab was added).

---

### Task 2: Client — `ImagemNoMarkdown` (build + insert the snippet)

**Files:**
- Create: `src/RuinaRPG.Client/Shared/ImagemNoMarkdown.cs`
- Test: `tests/RuinaRPG.Tests.Client/Shared/ImagemNoMarkdownTests.cs`

**Interfaces:**
- Produces:
  - `public enum AlinhamentoDaImagem { Esquerda, Centro, Direita }`
  - `public enum LarguraDaImagem { Pequena, Media, Grande, Total }`
  - `public static class ImagemNoMarkdown`
    - `string Montar(string url, AlinhamentoDaImagem alinhamento, LarguraDaImagem largura, string? legenda)` — the fixed format above, lines joined with `\n`, no trailing newline.
    - `string Inserir(string? texto, int? posicao, string trecho)` — returns the new full text.

- [ ] **Step 1: Write failing tests.**
  - `Montar_with_caption`: `Montar("/images/a.png", Direita, Media, "Mapa")` == `"{.rr-imagem .rr-imagem-direita .rr-imagem-media}\n^^^\n![Mapa](/images/a.png)\n^^^ Mapa"`.
  - `Montar_without_caption_uses_Imagem_as_alt_and_a_bare_closing_fence`: `Montar("/images/a.png", Centro, Total, "  ")` == `"{.rr-imagem .rr-imagem-centro .rr-imagem-total}\n^^^\n![Imagem](/images/a.png)\n^^^"`.
  - `Montar_flattens_line_breaks_and_drops_brackets_from_the_caption`: legenda `"Mapa [antigo]\ndo mundo"` → alt and caption both `"Mapa antigo do mundo"`.
  - `Inserir_at_null_position_appends_after_a_blank_line`: `Inserir("Texto.", null, "X")` == `"Texto.\n\nX\n"`.
  - `Inserir_into_empty_text`: `Inserir("", 0, "X")` == `"X\n"`; `Inserir(null, null, "X")` == `"X\n"`.
  - `Inserir_mid_line_moves_to_the_end_of_that_line`: `Inserir("Primeira linha\nSegunda", 3, "X")` == `"Primeira linha\n\nX\n\nSegunda"`.
  - `Inserir_between_paragraphs_does_not_pile_up_blank_lines`: `Inserir("A\n\nB", 2, "X")` == `"A\n\nX\n\nB"`.
  - `Inserir_clamps_a_position_past_the_end`: `Inserir("A", 99, "X")` == `"A\n\nX\n"`.

- [ ] **Step 2: Run and see them fail.** `dotnet test tests/RuinaRPG.Tests.Client --filter ImagemNoMarkdownTests` → FAIL (type not found).

- [ ] **Step 3: Implement.** `Inserir` rule: clamp `posicao` to `[0, len]` (null → len); move it forward to the next `\n` at/after it (or len); `antes = texto[..p].TrimEnd('\n')`, `depois = texto[p..].TrimStart('\n')`; result = `(antes == "" ? "" : antes + "\n\n") + trecho + (depois == "" ? "\n" : "\n\n" + depois)`. Caption sanitizing: replace `\r`/`\n` with spaces, remove `[` and `]`, collapse runs of spaces, trim.

- [ ] **Step 4: Run and see them pass.** Same filter → PASS.

- [ ] **Step 5: Commit** — `feat(auditoria): montar e inserir imagem no Markdown do Livro de Regras`.

---

### Task 3: Client — "Inserir imagem" in Auditoria: Livro de Regras

**Files:**
- Create: `src/RuinaRPG.Client/wwwroot/js/cursor.js` (+ `<script src="js/cursor.js"></script>` in `wwwroot/index.html`, next to `focus.js`)
- Create: `src/RuinaRPG.Client/Shared/InserirImagemNoLivro.razor`
- Modify: `src/RuinaRPG.Client/Pages/AuditoriaLivroDeRegras.razor`
- Modify: `Docs/Requisitos/Requisitos - Auditoria de Regras.md` (new **R0022**)
- Test: `tests/RuinaRPG.Tests.Client/Pages/AuditoriaLivroDeRegrasTests.cs`

**Interfaces:**
- Consumes: `ImagemNoMarkdown.Montar/Inserir`, enums (Task 2); slug `"afinidades"` (Task 1); `POST images` multipart field `file` → `ImageUploadResponse(Id, Url)` (existing; copy the error mapping of `HistoriaEditor.UploadInlineImageAsync`: 400 → `ReadErrorMessageAsync()`, 413 → "A imagem excede o tamanho máximo permitido.", else "Não foi possível enviar a imagem.").
- Produces:
  - JS `window.ruinaCursor.estado(host)` → `{ texto: string, posicao: number } | null` — `host.querySelector('textarea')`'s `value` and `selectionStart`; `null` when no textarea.
  - `public record EstadoDoCursor(string Texto, int Posicao);` (in `InserirImagemNoLivro.razor`'s `@code` or beside it) — the .NET side of that call: `JS.InvokeAsync<EstadoDoCursor?>("ruinaCursor.estado", Campo)`; tests set it up with `JSInterop.Setup<EstadoDoCursor?>("ruinaCursor.estado", _ => true).SetResult(...)`.
  - `InserirImagemNoLivro` parameters: `ElementReference Campo` (the wrapper `div` around the slug's `MudTextField`), `string? TextoSalvo` (fallback when JS returns null), `EventCallback<string> OnInserido` (new full text), `EventCallback<string> OnError`.

- [ ] **Step 1: Docs first.** Auditoria **R0022** — "O Auditor insere imagens no texto do Livro de Regras": button "Inserir imagem" under the boxes of Sistema Básico, As Estrelas and Afinidades (not Graus & Círculos — its text is also rewritten by the Efeitos sync, R0008); opens an inline panel with arquivo (same formats/size as the other uploads), Alinhamento (Esquerda / Centro / Direita, padrão Centro), Largura (Pequena / Média / Grande / Largura total, padrão Média), Legenda (opcional); "Inserir" uploads, inserts at the cursor (end of the cursor's line; end of text when there is no cursor) and saves; position on the page = position in the text; a refused upload shows the reason and changes nothing. Link it from Livro de Regras R0011.

- [ ] **Step 2: Write failing bUnit tests** (fake handler routing by method+path; `JSInterop` loose by default — use `JSInterop.Setup<…>("ruinaCursor.estado", _ => true)` where a value is needed).
  - `Afinidades_is_labeled_and_only_Graus_e_Circulos_has_no_Inserir_imagem`: list returns the 4 slugs; markup contains `Afinidades`; exactly 3 buttons with text "Inserir imagem".
  - `Inserir_puts_the_figure_at_the_cursor_of_the_current_text_and_saves_it`: JS returns `{ texto: "A\n\nB digitado", posicao: 1 }`; upload returns `Url = "/images/n.png"`; choose Direita + Grande + legenda "Mapa", pick a file (bUnit `InputFile` upload), click "Inserir" → the PUT to `rulebook-documents/afinidades` carries `"A\n\n{.rr-imagem .rr-imagem-direita .rr-imagem-grande}\n^^^\n![Mapa](/images/n.png)\n^^^ Mapa\n\nB digitado"`.
  - `A_refused_upload_shows_the_API_message_and_saves_nothing`: upload → 400 `"Formato de imagem não suportado. Use WebP, JPEG, JPG, PNG ou GIF."` → markup shows it; no PUT sent.
  - `Without_a_textarea_the_figure_goes_at_the_end_of_the_saved_text`: JS returns null → PUT body = `ImagemNoMarkdown.Inserir(savedText, null, snippet)`.

- [ ] **Step 3: Run and see them fail.** `dotnet test tests/RuinaRPG.Tests.Client --filter AuditoriaLivroDeRegrasTests` → FAIL.

- [ ] **Step 4: Implement.** `Label`: add `"afinidades" => "Afinidades"`. Wrap each `MudTextField` in `<div @ref=…>` (keep refs in a `Dictionary<string, ElementReference>` by slug); render `<InserirImagemNoLivro>` for every slug except `"graus-e-circulos"`, with `OnInserido` → existing `UpdateAsync(slug, texto)` and `OnError` → `_errorMessage`. Component: an outlined "Inserir imagem" button (`Icons.Material.Filled.AddPhotoAlternate`) toggles an inline `MudPaper` with `MudFileUpload`/`InputFile` (accept `image/*`, max `RichTextEditor.MaxUploadBytes`), two `MudSelect`s, legenda `MudTextField`, and "Inserir" (disabled until a file is picked) + "Cancelar". On Inserir: read `ruinaCursor.estado(Campo)` **before** uploading, upload, on success `OnInserido(ImagemNoMarkdown.Inserir(estado?.texto ?? TextoSalvo, estado?.posicao, Montar(...)))` and close/reset the panel; on failure `OnError(message)` and keep the panel open.

- [ ] **Step 5: Run and see them pass.** Same filter → PASS; then the whole `dotnet test tests/RuinaRPG.Tests.Client` → PASS (incl. `LivroDeRegrasTests` and the `RedeDeSeguranca` snapshots). `dotnet build` → 0 warnings. Wikilinks checker → clean.

- [ ] **Step 6: Commit** — `feat(auditoria): inserir imagem no texto do Livro de Regras`.

---

### Task 4: End-to-end check in the running app

- [ ] **Step 1:** Run the app (use the `run` skill / Development stack, not the Production stack at 192.168.80.16). As the Rules Auditor: on Afinidades, insert one image Esquerda/Pequena with legenda in the middle of the text and one Direita/Média; on Sistema Básico insert one Centro/Total. Confirm Graus & Círculos has no button.
- [ ] **Step 2:** In the Livro de Regras: tab order Sistema Básico, Características, **Afinidades**, Graus & Círculos…; Matriz centered at full width in Afinidades and absent from Graus & Círculos; floats wrap text and stay inside their card; at ~375px width the images stack full width with no horizontal scroll. Restore defaults afterwards.
- [ ] **Step 3:** Fix anything found (TDD for behavior, CSS directly), commit, push `release/2.3.0`. Do not open the PR (only at the end of the version).
