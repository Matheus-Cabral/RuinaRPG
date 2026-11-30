using System.Text.RegularExpressions;

namespace RuinaRPG.Client.Shared;

public enum AlinhamentoDaImagem { Esquerda, Centro, Direita }

public enum LarguraDaImagem { Pequena, Media, Grande, Total }

/// <summary>
/// Monta o trecho Markdown de uma imagem do Livro de Regras (classes <c>.rr-imagem*</c> e bloco <c>^^^</c>,
/// renderizados pelo servidor) e o insere num texto na posição do cursor.
/// </summary>
public static class ImagemNoMarkdown
{
    private const string AltPadrao = "Imagem";

    public static string Montar(string url, AlinhamentoDaImagem alinhamento, LarguraDaImagem largura, string? legenda)
    {
        var texto = SanitizarLegenda(legenda);
        var alt = texto.Length == 0 ? AltPadrao : texto;
        var classes = $"{{.rr-imagem .rr-imagem-{alinhamento.ToString().ToLowerInvariant()} .rr-imagem-{largura.ToString().ToLowerInvariant()}}}";
        var legendaLinha = texto.Length == 0 ? "^^^" : $"^^^ {texto}";

        return string.Join('\n', classes, "^^^", $"![{alt}]({url})", legendaLinha);
    }

    /// <summary>
    /// Insere <paramref name="trecho"/> após a linha da posição (ou no fim, se nula), com uma linha em branco
    /// antes e depois, sem acumular linhas em branco extras. Devolve o texto completo.
    /// </summary>
    public static string Inserir(string? texto, int? posicao, string trecho)
    {
        texto ??= "";
        var p = Math.Clamp(posicao ?? texto.Length, 0, texto.Length);
        var fimDaLinha = texto.IndexOf('\n', p);
        p = fimDaLinha < 0 ? texto.Length : fimDaLinha;

        var antes = texto[..p].TrimEnd('\n');
        var depois = texto[p..].TrimStart('\n');

        return (antes.Length == 0 ? "" : antes + "\n\n")
            + trecho
            + (depois.Length == 0 ? "\n" : "\n\n" + depois);
    }

    // A legenda vai numa única linha e sem colchetes, senão quebraria o alt e a linha ^^^.
    private static string SanitizarLegenda(string? legenda)
    {
        var limpa = (legenda ?? "").Replace('\r', ' ').Replace('\n', ' ').Replace("[", "").Replace("]", "");
        return Regex.Replace(limpa, " {2,}", " ").Trim();
    }
}
