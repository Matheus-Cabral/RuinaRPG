using FluentAssertions;
using RuinaRPG.Client.Shared;
using Xunit;

namespace RuinaRPG.Tests.Client.Shared;

public class ImagemNoMarkdownTests
{
    [Fact]
    public void Montar_with_caption()
    {
        ImagemNoMarkdown.Montar("/images/a.png", AlinhamentoDaImagem.Direita, LarguraDaImagem.Media, "Mapa")
            .Should().Be("{.rr-imagem .rr-imagem-direita .rr-imagem-media}\n^^^\n![Mapa](/images/a.png)\n^^^ Mapa");
    }

    [Fact]
    public void Montar_without_caption_uses_Imagem_as_alt_and_a_bare_closing_fence()
    {
        ImagemNoMarkdown.Montar("/images/a.png", AlinhamentoDaImagem.Centro, LarguraDaImagem.Total, "  ")
            .Should().Be("{.rr-imagem .rr-imagem-centro .rr-imagem-total}\n^^^\n![Imagem](/images/a.png)\n^^^");
    }

    [Fact]
    public void Montar_flattens_line_breaks_and_drops_brackets_from_the_caption()
    {
        var resultado = ImagemNoMarkdown.Montar("/images/a.png", AlinhamentoDaImagem.Esquerda, LarguraDaImagem.Pequena, "Mapa [antigo]\ndo mundo");

        resultado.Should().Be("{.rr-imagem .rr-imagem-esquerda .rr-imagem-pequena}\n^^^\n![Mapa antigo do mundo](/images/a.png)\n^^^ Mapa antigo do mundo");
    }

    [Fact]
    public void Inserir_at_null_position_appends_after_a_blank_line()
    {
        ImagemNoMarkdown.Inserir("Texto.", null, "X").Should().Be("Texto.\n\nX\n");
    }

    [Fact]
    public void Inserir_into_empty_text()
    {
        ImagemNoMarkdown.Inserir("", 0, "X").Should().Be("X\n");
        ImagemNoMarkdown.Inserir(null, null, "X").Should().Be("X\n");
    }

    [Fact]
    public void Inserir_mid_line_moves_to_the_end_of_that_line()
    {
        ImagemNoMarkdown.Inserir("Primeira linha\nSegunda", 3, "X").Should().Be("Primeira linha\n\nX\n\nSegunda");
    }

    [Fact]
    public void Inserir_between_paragraphs_does_not_pile_up_blank_lines()
    {
        ImagemNoMarkdown.Inserir("A\n\nB", 2, "X").Should().Be("A\n\nX\n\nB");
    }

    [Fact]
    public void Inserir_clamps_a_position_past_the_end()
    {
        ImagemNoMarkdown.Inserir("A", 99, "X").Should().Be("A\n\nX\n");
    }
}
