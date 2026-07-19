# Modelagens Mermaid — Poker NoSQL

Arquivos preparados de acordo com a implementação atual do projeto ASP.NET Core MVC e do banco `poker_simulator`.

## Arquivos obrigatórios para o trabalho

### `01_modelo_conceitual_er.mmd`

Modelo conceitual em notação Entidade-Relacionamento equivalente, usando cardinalidades no padrão Crow's Foot.

Use como:

> Figura 1 — Modelo conceitual do sistema.

### `02_modelo_logico_alto_nivel.mmd`

Apresenta as quatro collections e as decisões principais de incorporação e referência:

- `jogadores`;
- `mesas`;
- `maos`;
- `transacoes`.

Use como:

> Figura 2 — Projeto lógico NoSQL de alto nível.

### `03_modelo_logico_baixo_nivel.mmd`

Apresenta campos, arrays, documentos incorporados e referências da estrutura persistida pelo código C#.

Use como:

> Figura 3 — Projeto lógico NoSQL de baixo nível.

## Diagramas complementares

### `04_arquitetura_aplicacao.mmd`

Mostra a arquitetura ASP.NET Core MVC, `PokerEngine`, repositório, driver oficial e MongoDB Atlas.

Pode ser usado no artigo ou na apresentação.

### `05_fluxo_simulacao_mao.mmd`

Mostra a sequência completa desde o formulário de nova mão até a gravação em `maos`, atualização de `jogadores` e inserção em `transacoes`.

É especialmente útil no vídeo.

## Como gerar as imagens

1. Abra o Mermaid Live Editor.
2. Apague o exemplo exibido.
3. Copie o conteúdo de um arquivo `.mmd`.
4. Cole no editor.
5. Exporte preferencialmente como **SVG**.
6. Para o artigo em LaTeX, também é possível exportar como PNG em alta resolução.

## justifitiva da ferramenta

> Os diagramas foram elaborados com a ferramenta Mermaid. O modelo conceitual utiliza notação entidade-relacionamento equivalente, com cardinalidades no padrão Crow's Foot. Os modelos lógicos utilizam diagramas de fluxo e de classes para representar collections, documentos incorporados, arrays e referências por identificador no MongoDB.

## Observação sobre participantes bots

A collection `jogadores` armazena os jogadores cadastrados pela interface. Durante a simulação, bots são criados em memória e persistidos somente como subdocumentos de `Participantes` dentro de `maos`. Por isso, uma participação pode representar um jogador cadastrado ou um bot gerado pela aplicação.

## Observação sobre nomes dos campos

Os nomes do modelo lógico de baixo nível seguem as propriedades atualmente persistidas pelo `MongoDB.Driver`, como `Nome`, `Saldo`, `Participantes` e `IdJogador_REF`. O identificador BSON é representado por `_id`.
