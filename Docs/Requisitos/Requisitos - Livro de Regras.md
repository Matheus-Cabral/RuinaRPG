> Esta página corresponde ao bloco "Consulta de regras" do "[[01 - Visão Geral]]" — substitui a entrada de menu que antes apontava para o "[[Requisitos - Compêndio de Regras]]" (ver a nota de status naquele documento).

  

> **Natureza do conteúdo**: assim como o Compêndio, o Livro de Regras não é curado por cada GM — é o mesmo conteúdo para todo mundo, extraído de documentos em `Docs/Sistema RPG`. Só o Auditor de Regras o altera, pelas páginas de "[[Requisitos - Auditoria de Regras]]": o texto dos documentos ([[Requisitos - Auditoria de Regras#**R0002** - O Auditor de Regras pode editar o texto do Livro de Regras.|Auditoria R0002]]) e os catálogos que montam as abas de Características, Históricos, Equipagem e Tabela de Níveis.

  

> **Modelo de acesso**: GM e jogadores têm acesso de leitura — e, ao contrário do Compêndio, também visitantes não autenticados (ver "[[Requisitos - Login e Cadastro]]"), pelo menu lateral ou por um botão em destaque na Landing Page. A exceção é a aba Habilidades Passivas (R0010), disponível só para usuários autenticados.

  

# **R0001** - O Livro de Regras deve exibir, em abas, o conteúdo completo de oito documentos do sistema.

**Descrição**: Cada aba renderiza o Markdown de um documento inteiro (não um trecho, ao contrário do Compêndio) como HTML formatado, nesta ordem (a primeira aba, Sistema Básico, é a que abre por padrão). Para usuários autenticados, uma oitava aba, Habilidades Passivas (R0010), aparece logo depois de Graus & Círculos:

- "[[Ruína RPG - Sistema Básico]]"
- "[[Características]]"
- "[[Afinidades]]"
- "[[GRAUS & CÍRCULOS]]"
- "[[Tabela de Níveis]]" (aba montada a partir da tabela editada em "[[Requisitos - Auditoria de Regras]]" R0013, não do Markdown)
- "[[As estrelas alkerianas]]" (aba exibida como **As Estrelas**)
- "[[Historico]]"
- "[[Equipagem]]"

  

# **R0002** - A aba de Graus & Círculos deve incluir a imagem de referência do sistema de magia.

**Descrição**: A imagem `Escolas_de_Magia.png` (`Docs/Sistema RPG`) aparece no topo dessa aba, antes das seções de Grau/Círculo — não tem uma seção correspondente no documento fonte (não existe seção "Escolas de Magia"), então funciona como material de referência para o documento inteiro, não anexada a uma seção específica. A `Matriz_Elemental.png`, que antes ficava aqui, passou para a aba Afinidades (R0011).

  

# **R0003** - O conteúdo do Livro de Regras é somente leitura.

**Descrição**: Nas abas do Livro de Regras ninguém edita, cria ou exclui conteúdo; ele muda só pelas páginas do Auditor de Regras ("[[Requisitos - Auditoria de Regras]]").

  

# **R0004** - Cada aba deve ser dividida em seções navegáveis, não um bloco único de texto corrido.

**Descrição**: Cada documento é dividido em seções a partir de um nível de título (ver a tabela abaixo), e cada seção é exibida como um cartão separado:

| Aba | Nível de divisão | Seções resultantes |
|---|---|---|
| Sistema Básico | `##` | 7 (uma por seção numerada do documento) |
| Graus & Círculos | `#` | 9 (uma por Grau/Círculo; os efeitos de cada Grau, que são `##`, continuam dentro do cartão do próprio Grau) |
| Afinidades | `##` | uma por seção `##` do texto (o padrão não tem nenhuma) |
| Tabela de Níveis | — | nenhuma (gerada da tabela da Auditoria, R0013 — "Nível \| Bônus", com os bônus de cada nível um por linha e "—" para nível sem bônus; e, só se o Auditor marcar a opção em R0013 (padrão: desmarcada), uma segunda tabela, "Limites e progressão", só com as colunas Por nível que têm algum valor) |
| Características | — | uma por característica (vem do catálogo de Características da Auditoria, não do Markdown; ver R0005) |
| As Estrelas | `#` | 11 (Sina + uma por Estrela; os usos de Sina e as tendências de cada Estrela, que são `##`/listas, continuam dentro do cartão do próprio Sina/Estrela) |
| Históricos | — | uma por Histórico (ver R0007 abaixo; vem do catálogo de Históricos — não do Markdown, mesmo tratamento de R0004 para Características) |
| Equipagem | — | uma por kit (ver R0008 abaixo; vem do catálogo de kits — não do Markdown) |

Para as abas com seções (Sistema Básico, Afinidades, Graus & Círculos e As Estrelas), um sumário fixo ao lado do conteúdo lista o título de cada seção; clicar em uma entrada rola a página até aquela seção. Conteúdo anterior ao primeiro título de divisão (ex: a tabela de custo de Grau, em Graus & Círculos) continua sendo exibido no topo da aba, antes do sumário e das seções.

  

# **R0005** - A aba de Características deve ser uma lista filtrável por nome, não prosa corrida.

**Descrição**: Características tem mais de 50 entradas — um sumário lateral não é útil nesse volume. Em vez disso, a aba exibe um campo de busca no topo; digitar filtra a lista pelo nome da característica (busca parcial, sem diferenciar maiúsculas/minúsculas). As características continuam agrupadas por "Positivas" e "Negativas" (títulos `#` do documento fonte), cada uma exibida como seu próprio cartão.

  

# **R0006** - A aba As Estrelas deve incluir a imagem do calendário Alkeriano.

**Descrição**: A imagem `Calendario alkeriano.jpeg` (`Docs/`) aparece no topo dessa aba, antes do cartão de Sina e dos cartões de Estrela — mesmo tratamento de R0002: não tem seção correspondente no documento fonte, funciona como material de referência para o documento inteiro.

  

# **R0007** - A aba de Históricos reflete o catálogo de Históricos em tempo real.

**Descrição**: Ao contrário dos documentos com sobrescrita de Markdown (R0002/R0006), a aba de Históricos não tem uma sobrescrita de texto própria — ela é montada diretamente a partir do catálogo de Históricos (ver "[[Requisitos - Auditoria de Regras]]"). Uma edição salva ali aparece nessa aba imediatamente, sem precisar de nenhuma ação adicional do Auditor. O parágrafo introdutório de "[[Historico]]" (o texto explicando o que são Históricos e a regra do +6/+3) continua vindo do documento fonte, exibido no topo da aba antes dos cartões de cada Histórico.

  

# **R0008** - A aba de Equipagem reflete o catálogo de kits em tempo real.

**Descrição**: Mesmo tratamento de R0007, mas para o catálogo de kits de Equipagem inicial: a aba não tem sobrescrita de texto própria — ela é montada diretamente a partir do catálogo de kits ("[[Requisitos - Auditoria de Regras]]" R0009). Uma edição do Auditor de Regras (nome do kit, descrição, itens, slots de escolha) aparece nessa aba imediatamente. O parágrafo introdutório de "[[Equipagem]]" continua vindo do documento fonte, exibido no topo da aba antes dos cartões de cada kit.

  

# **R0009** - O Livro de Regras deve ter um botão para voltar ao topo da página.

**Descrição**: Como as abas são longas (ver R0004), um botão flutuante no canto inferior direito aparece assim que a página é rolada para baixo e, ao ser clicado, rola de volta ao topo — onde ficam as abas. Some novamente quando a página já está no topo.

  

# **R0010** - A aba Habilidades Passivas lista as Passivas que o usuário logado pode consultar.

**Descrição**: A aba **Habilidades Passivas** fica logo depois de Graus & Círculos e só existe para usuários autenticados; um visitante vê o Livro como antes. O conteúdo depende do papel: o **GM** vê todas as Passivas do próprio banco; o **Jogador** vê as Passivas anexadas como públicas à campanha escolhida (ver "[[Requisitos - Campanha]]" R0008 e R0009). O seletor de campanha aparece só quando o Jogador participa de mais de uma; com uma, a lista carrega direto, e sem nenhuma a aba mostra uma mensagem de estado vazio. Uma lista vazia (GM sem Passivas, campanha sem Passivas públicas) também mostra mensagem.

Os filtros ficam lado a lado no topo: busca por nome, Categoria (Passiva Livre, Passiva Vocacional, Passiva de Classe), Vocação e Classe — as duas últimas com os valores presentes na lista —, todos combináveis. As Passivas aparecem sempre nos grupos **Passivas Livres**, **Passivas Vocacionais** e **Passivas de Classe**, nessa ordem, em ordem alfabética dentro de cada grupo; o título de cada grupo mostra a quantidade; grupo sem resultado some. Cada Passiva é um painel recolhível (nome e requisitos no cabeçalho, descrição ao expandir, com os requisitos por extenso ou "Sem requisitos"). Quando os filtros não encontram nada, uma mensagem própria é exibida, distinta da de lista vazia. O conteúdo vem em tempo real do "[[Requisitos - Banco de Magias e Habilidades]]" R0009, não de Markdown, e é somente leitura aqui (R0003).

  

# **R0011** - A aba Afinidades exibe o texto do Auditor e a Matriz Elemental.

**Descrição**: A aba **Afinidades** fica logo depois de Características e é um documento em Markdown com sobrescrita do Auditor de Regras ("[[Requisitos - Auditoria de Regras]]" R0002). O texto padrão vem de "[[Afinidades]]": um parágrafo introdutório e a Matriz Elemental, centralizada e na largura total. Imagens inseridas pelo Auditor ([[Requisitos - Auditoria de Regras#**R0022** - O Auditor insere imagens no texto do Livro de Regras.|Auditoria R0022]]) aparecem com o alinhamento, a largura e a legenda escolhidos, em toda aba editável exceto Graus & Círculos. Em telas estreitas as imagens deixam de flutuar e ocupam a largura toda.
