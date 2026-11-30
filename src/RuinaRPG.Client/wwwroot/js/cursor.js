// Lê o texto e a posição do cursor do <textarea> dentro de um contêiner (o campo Markdown da Auditoria do
// Livro de Regras). Devolve null quando não há textarea.
window.ruinaCursor = {
    estado: function (host) {
        const area = host ? host.querySelector('textarea') : null;
        if (!area) return null;
        return { texto: area.value, posicao: area.selectionStart };
    }
};
