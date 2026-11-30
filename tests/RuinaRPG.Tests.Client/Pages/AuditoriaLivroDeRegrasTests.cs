using Bunit;
using Microsoft.AspNetCore.Components.Forms;
using RuinaRPG.Client.Shared;
using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using RuinaRPG.Client.Pages;
using RuinaRPG.Contracts.Rules;
using RuinaRPG.Tests.Client.Shared;
using Xunit;

namespace RuinaRPG.Tests.Client.Pages;

public class AuditoriaLivroDeRegrasTests : MudBunitContext
{
    [Fact]
    public void Every_editable_document_is_labeled_with_its_Livro_de_Regras_tab_name_not_its_slug()
    {
        Services.AddScoped(_ => FakeHttpMessageHandler.CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new List<RulebookDocumentOverrideResponse>
            {
                new("sistema-basico", "# Sistema", true),
                new("graus-e-circulos", "# Graus", true),
                new("estrelas-alkerianas", "# Sina", true),
            }),
        }));

        var cut = Render<AuditoriaLivroDeRegras>();

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("As Estrelas"));
        cut.Markup.Should().Contain("Sistema Básico").And.Contain("Graus &amp; Círculos").And.NotContain("Tabela de Níveis");
        cut.Markup.Should().NotContain(">estrelas-alkerianas<");
    }

    private static readonly string[] Slugs = { "sistema-basico", "graus-e-circulos", "estrelas-alkerianas", "afinidades" };

    private sealed record Capturado(List<string> Puts);

    private (Capturado, Func<HttpRequestMessage, HttpResponseMessage>) Api(HttpResponseMessage? upload = null)
    {
        var cap = new Capturado(new List<string>());
        HttpResponseMessage Responder(HttpRequestMessage r)
        {
            var path = r.RequestUri!.AbsolutePath;
            if (r.Method == HttpMethod.Get)
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = JsonContent.Create(Slugs.Select(sl => new RulebookDocumentOverrideResponse(sl, sl == "afinidades" ? "salvo" : "# " + sl, true)).ToList()),
                };
            if (r.Method == HttpMethod.Post && path.EndsWith("/images"))
                return upload ?? new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new { id = "i1", url = "/images/n.png" }) };
            if (r.Method == HttpMethod.Put)
            {
                cap.Puts.Add(path + "|" + r.Content!.ReadAsStringAsync().Result);
                return new HttpResponseMessage(HttpStatusCode.OK);
            }
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
        return (cap, Responder);
    }

    [Fact]
    public void Afinidades_is_labeled_and_only_Graus_e_Circulos_has_no_Inserir_imagem()
    {
        var (_, api) = Api();
        Services.AddScoped(_ => FakeHttpMessageHandler.CreateClient(api));

        var cut = Render<AuditoriaLivroDeRegras>();

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Afinidades"));
        cut.FindAll("button").Count(b => b.TextContent.Contains("Inserir imagem")).Should().Be(3);
    }

    private async Task PreencherEInserirAsync(IRenderedComponent<AuditoriaLivroDeRegras> cut, bool completo, int? bytes = null)
    {
        // The Afinidades box is the last one.
        cut.WaitForAssertion(() => cut.FindAll("button").Count(b => b.TextContent.Contains("Inserir imagem")).Should().Be(3));
        cut.FindAll("button").Last(b => b.TextContent.Contains("Inserir imagem")).Click();
        cut.WaitForAssertion(() => cut.FindComponents<InputFile>().Should().NotBeEmpty());
        if (completo)
        {
            var selects = cut.FindComponents<MudBlazor.MudSelect<AlinhamentoDaImagem>>();
            await cut.InvokeAsync(() => selects.Single().Instance.ValueChanged.InvokeAsync(AlinhamentoDaImagem.Direita));
            var larguras = cut.FindComponents<MudBlazor.MudSelect<LarguraDaImagem>>();
            await cut.InvokeAsync(() => larguras.Single().Instance.ValueChanged.InvokeAsync(LarguraDaImagem.Grande));
            var legenda = cut.FindComponents<MudBlazor.MudTextField<string>>().Last(t => t.Instance.Label!.StartsWith("Legenda"));
            await cut.InvokeAsync(() => legenda.Instance.ValueChanged.InvokeAsync("Mapa"));
        }
        await cut.InvokeAsync(() => cut.FindComponent<InputFile>().UploadFiles(bytes is null ? InputFileContent.CreateFromText("conteudo", "mapa.png") : InputFileContent.CreateFromBinary(new byte[bytes.Value], "mapa.png")));
        cut.WaitForAssertion(() => cut.FindAll("button").Single(b => b.TextContent.Trim() == "Inserir").HasAttribute("disabled").Should().BeFalse());
        cut.FindAll("button").Single(b => b.TextContent.Trim() == "Inserir").Click();
    }

    [Fact]
    public async Task Inserir_puts_the_figure_at_the_cursor_of_the_current_text_and_saves_it()
    {
        var (cap, api) = Api();
        Services.AddScoped(_ => FakeHttpMessageHandler.CreateClient(api));
        JSInterop.Setup<InserirImagemNoLivro.EstadoDoCursor?>("ruinaCursor.estado", _ => true).SetResult(new InserirImagemNoLivro.EstadoDoCursor("A\n\nB digitado", 1));

        var cut = Render<AuditoriaLivroDeRegras>();
        await PreencherEInserirAsync(cut, completo: true);

        cut.WaitForAssertion(() => cap.Puts.Should().ContainSingle());
        var esperado = "A\n\n{.rr-imagem .rr-imagem-direita .rr-imagem-grande}\n^^^\n![Mapa](/images/n.png)\n^^^ Mapa\n\nB digitado";
        cap.Puts[0].Should().StartWith("/api/rulebook-documents/afinidades|");
        System.Text.Json.JsonDocument.Parse(cap.Puts[0].Split('|', 2)[1]).RootElement.GetProperty("markdownText").GetString().Should().Be(esperado);
    }

    [Fact]
    public async Task An_oversize_image_shows_the_size_message_sends_nothing_and_keeps_the_panel_open()
    {
        var (cap, api) = Api();
        var requisicoes = new List<string>();
        Services.AddScoped(_ => FakeHttpMessageHandler.CreateClient(r => { requisicoes.Add(r.Method + " " + r.RequestUri!.AbsolutePath); return api(r); }));
        JSInterop.Setup<InserirImagemNoLivro.EstadoDoCursor?>("ruinaCursor.estado", _ => true).SetResult(null);

        var cut = Render<AuditoriaLivroDeRegras>();
        await PreencherEInserirAsync(cut, completo: false, bytes: RuinaRPG.Client.Shared.Fields.RichTextEditor.MaxUploadBytes + 1);

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("A imagem excede o tamanho máximo permitido."));
        requisicoes.Should().NotContain(x => x.StartsWith("POST") && x.EndsWith("/images"));
        requisicoes.Should().NotContain(x => x.StartsWith("PUT"));
        cap.Puts.Should().BeEmpty();
        cut.FindComponents<InputFile>().Should().NotBeEmpty();
    }

    [Fact]
    public async Task A_refused_upload_shows_the_API_message_and_saves_nothing()
    {
        var (cap, api) = Api(new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = JsonContent.Create("Formato de imagem não suportado. Use WebP, JPEG, JPG, PNG ou GIF."),
        });
        Services.AddScoped(_ => FakeHttpMessageHandler.CreateClient(api));

        var cut = Render<AuditoriaLivroDeRegras>();
        await PreencherEInserirAsync(cut, completo: false);

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Formato de imagem não suportado. Use WebP, JPEG, JPG, PNG ou GIF."));
        cap.Puts.Should().BeEmpty();
    }

    [Fact]
    public async Task Without_a_textarea_the_figure_goes_at_the_end_of_the_saved_text()
    {
        var (cap, api) = Api();
        Services.AddScoped(_ => FakeHttpMessageHandler.CreateClient(api));
        JSInterop.Setup<InserirImagemNoLivro.EstadoDoCursor?>("ruinaCursor.estado", _ => true).SetResult(null);

        var cut = Render<AuditoriaLivroDeRegras>();
        await PreencherEInserirAsync(cut, completo: false);

        cut.WaitForAssertion(() => cap.Puts.Should().ContainSingle());
        var trecho = ImagemNoMarkdown.Montar("/images/n.png", AlinhamentoDaImagem.Centro, LarguraDaImagem.Media, null);
        System.Text.Json.JsonDocument.Parse(cap.Puts[0].Split('|', 2)[1]).RootElement.GetProperty("markdownText").GetString()
            .Should().Be(ImagemNoMarkdown.Inserir("salvo", null, trecho));
    }
}
