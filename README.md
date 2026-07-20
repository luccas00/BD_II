# ♠ Poker NoSQL - Simulador de Poker utilizando MongoDB

> Trabalho Prático da disciplina **Banco de Dados II** – Universidade Federal de Ouro Preto (UFOP)

- [Apresentação YouTube](https://youtu.be/zyHhPe_RFco)

## Integrantes

- **Luccas Carneiro** – 20.1.8015
- **Thiago Ker** – 23.2.8019

---

# Sobre o projeto

Poker NoSQL é uma aplicação desenvolvida em **ASP.NET Core MVC** utilizando **MongoDB Atlas** como banco de dados NoSQL.

O objetivo do projeto é demonstrar, na prática, a modelagem de documentos, agregados e referências em um banco orientado a documentos através da simulação de partidas de Poker Texas Hold'em.

Diferentemente de um CRUD tradicional, o sistema registra uma partida completa, armazenando todas as informações necessárias para posterior consulta, análise e histórico.

O projeto foi desenvolvido para atender aos requisitos do Trabalho Prático da disciplina de Banco de Dados II.

---

# Objetivos

- Demonstrar a utilização de um banco NoSQL em uma aplicação real.
- Aplicar conceitos de documentos incorporados (Embedded Documents).
- Aplicar referências entre documentos.
- Registrar o histórico completo de uma partida.
- Demonstrar consultas e persistência utilizando o driver oficial do MongoDB.
- Implementar uma interface web para manipulação dos dados.

---

# Tecnologias utilizadas

- ASP.NET Core MVC (.NET)
- C#
- MongoDB Atlas
- MongoDB.Driver
- Bootstrap 5
- HTML5
- CSS3
- JavaScript

---

# Funcionalidades

## Cadastro

- Cadastro de jogadores
- Cadastro de mesas
- Edição
- Exclusão
- Consulta

---

## Dashboard

O Dashboard apresenta uma visão geral do sistema contendo:

- quantidade de jogadores
- quantidade de mesas
- quantidade de mãos
- quantidade de transações
- estatísticas gerais

---

## Simulação rápida

O sistema possui um modo de geração automática de partidas.

Ao executar uma simulação rápida, o sistema:

- cria participantes
- distribui cartas
- gera ações
- determina o vencedor
- calcula o pote
- grava toda a mão no MongoDB

Esse modo foi desenvolvido para popular rapidamente o banco de dados durante os testes.

---

## Partida interativa

Além da simulação automática, o sistema permite jogar uma mão real de Poker.

Nesta modalidade o usuário disputa contra bots controlados pelo sistema.

Durante a partida são registrados:

- cartas privadas
- cartas comunitárias
- apostas
- folds
- checks
- calls
- raises
- vencedor
- classificação da mão
- histórico completo

Cada ação realizada atualiza o documento correspondente no MongoDB.

---

# Estrutura do banco NoSQL

O projeto utiliza as seguintes collections:

- jogadores
- mesas
- maos
- transacoes

A collection **maos** representa o principal agregado da aplicação.

Cada documento armazena praticamente toda a informação necessária para representar uma partida completa.

Entre os documentos incorporados encontram-se:

- participantes
- cartas privadas
- cartas comunitárias
- ações realizadas

Enquanto isso, entidades independentes continuam sendo relacionadas por referências:

- Jogador
- Mesa

Essa abordagem reduz consultas desnecessárias e segue boas práticas de modelagem orientada a documentos.

---

# Arquitetura

A aplicação segue o padrão MVC.

```
Views
        │
Controllers
        │
Services
        │
Repositories
        │
MongoDB Atlas
```

A lógica do jogo permanece isolada da camada de persistência, permitindo maior organização e facilidade de manutenção.

---

# Estrutura do projeto

```
PokerNoSql.Web
│
├── Controllers
├── Models
├── Services
├── Repositories
├── Views
├── wwwroot
│
├── appsettings.json
└── Program.cs
```

---

# Diagramas Mermaid — Poker NoSQL

São disponibilizados:

- Modelo Conceitual
- Modelo Lógico (Alto Nível)
- Modelo Lógico (Baixo Nível)
- Arquitetura da Aplicação
- Fluxo da Simulação de uma Mão

## 01_modelo_conceitual_er.mmd

```mermaid
erDiagram
    JOGADOR {
        string id PK
        string nome
        string pais
        decimal saldo
        string nivel
        datetime dataCadastro
        int totalMaosJogadas
        int totalVitorias
        decimal maiorPoteVencido
        decimal totalGanhos
        decimal totalPerdas
    }

    MESA {
        string id PK
        string nome
        string tipo
        string status
        decimal smallBlind
        decimal bigBlind
        int limiteJogadores
        datetime dataCriacao
    }

    ASSENTO_MESA {
        int posicao
        decimal stackAtual
    }

    MAO {
        string id PK
        datetime dataHoraInicio
        datetime dataHoraFim
        decimal poteFinal
        string status
        string nomeVencedor
        string classificacaoVencedora
        string resultadoDescricao
    }

    PARTICIPACAO {
        boolean ehBot
        int posicao
        decimal stackInicial
        decimal stackFinal
        decimal valorApostado
        string resultado
        decimal valorGanho
        boolean desistiu
        long pontuacaoFinal
        string classificacao
    }

    ACAO {
        string tipoAcao
        string rodada
        decimal valor
        int ordem
        datetime dataHora
    }

    CARTA {
        string valor
        string naipe
        int forca
    }

    TRANSACAO {
        string id PK
        string tipo
        decimal valor
        datetime dataHora
        string status
        string descricao
    }

    JOGADOR ||--o{ ASSENTO_MESA : ocupa
    MESA ||--o{ ASSENTO_MESA : possui

    MESA ||--o{ MAO : hospeda
    MAO ||--|{ PARTICIPACAO : possui
    JOGADOR o|--o{ PARTICIPACAO : realiza

    PARTICIPACAO ||--|{ CARTA : recebe_privadas
    MAO ||--|{ CARTA : revela_comunitarias

    PARTICIPACAO ||--o{ ACAO : executa
    MAO ||--o{ ACAO : registra

    JOGADOR ||--o{ TRANSACAO : possui
    MAO o|--o{ TRANSACAO : origina
```

## 02_modelo_logico_alto_nivel.mmd

```mermaid
flowchart TB
    DB["Banco de dados: poker_simulator"]:::database

    J["Collection: jogadores<br/><br/>Dados do jogador<br/>Estatisticas incorporadas"]:::collection
    M["Collection: mesas<br/><br/>Configuração da mesa<br/>JogadoresSentados incorporados"]:::collection
    H["Collection: maos<br/><br/>CartasComunitarias incorporadas<br/>Participantes incorporados<br/>CartasPrivadas incorporadas<br/>Acoes incorporadas"]:::aggregate
    T["Collection: transacoes<br/><br/>Resultado financeiro<br/>Referencia incorporada"]:::collection

    DB --> J
    DB --> M
    DB --> H
    DB --> T

    H -. "IdMesa_REF" .-> M
    H -. "Participantes[].IdJogador_REF" .-> J
    M -. "JogadoresSentados[].IdJogador_REF" .-> J
    T -. "IdJogador_REF" .-> J
    T -. "Referencia.IdMao_REF" .-> H

    N["As associações entre collections são referências por identificador.<br/>Os dados acessados em conjunto são incorporados no mesmo documento."]:::note
    H --- N

    classDef database fill:#202938,stroke:#111827,color:#ffffff,stroke-width:2px;
    classDef collection fill:#e8f1ff,stroke:#2563eb,color:#111827,stroke-width:2px;
    classDef aggregate fill:#dcfce7,stroke:#16a34a,color:#111827,stroke-width:3px;
    classDef note fill:#fff7d6,stroke:#ca8a04,color:#111827,stroke-dasharray: 5 5;
```

## 03_modelo_logico_baixo_nivel.mmd

```mermaid
classDiagram
    direction LR

    class JogadorDocument {
        <<collection jogadores>>
        +string _id
        +string Nome
        +string Pais
        +decimal Saldo
        +string Nivel
        +datetime DataCadastro
        +EstatisticasJogador Estatisticas
    }

    class EstatisticasJogador {
        <<embedded document>>
        +int TotalMaosJogadas
        +int TotalVitorias
        +decimal MaiorPoteVencido
        +decimal TotalGanhos
        +decimal TotalPerdas
    }

    class MesaDocument {
        <<collection mesas>>
        +string _id
        +string Nome
        +string Tipo
        +string Status
        +decimal SmallBlind
        +decimal BigBlind
        +int LimiteJogadores
        +datetime DataCriacao
        +JogadorSentado[] JogadoresSentados
    }

    class JogadorSentado {
        <<embedded document>>
        +string IdJogador_REF
        +string Nome
        +int Posicao
        +decimal StackAtual
    }

    class MaoDocument {
        <<collection maos>>
        +string _id
        +string IdMesa_REF
        +string NomeMesa
        +datetime DataHoraInicio
        +datetime DataHoraFim
        +decimal PoteFinal
        +string Status
        +string Vencedor_REF
        +string NomeVencedor
        +string ClassificacaoVencedora
        +string ResultadoDescricao
        +Carta[] CartasComunitarias
        +ParticipanteMao[] Participantes
        +AcaoPoker[] Acoes
    }

    class Carta {
        <<embedded document>>
        +string Valor
        +string Naipe
        +int Forca
    }

    class ParticipanteMao {
        <<embedded document>>
        +string IdJogador_REF
        +string Nome
        +boolean EhBot
        +int Posicao
        +decimal StackInicial
        +decimal StackFinal
        +decimal ValorApostado
        +string Resultado
        +decimal ValorGanho
        +boolean Desistiu
        +Carta[] CartasPrivadas
        +long PontuacaoFinal
        +string Classificacao
    }

    class AcaoPoker {
        <<embedded document>>
        +string IdJogador_REF
        +string Nome
        +string TipoAcao
        +string Rodada
        +decimal Valor
        +int Ordem
        +datetime DataHora
    }

    class TransacaoDocument {
        <<collection transacoes>>
        +string _id
        +string IdJogador_REF
        +string Tipo
        +decimal Valor
        +datetime DataHora
        +string Status
        +ReferenciaTransacao Referencia
    }

    class ReferenciaTransacao {
        <<embedded document>>
        +string IdMao_REF
        +string Descricao
    }

    JogadorDocument *-- "1" EstatisticasJogador : Estatisticas
    MesaDocument *-- "0..*" JogadorSentado : JogadoresSentados

    MaoDocument *-- "5" Carta : CartasComunitarias
    MaoDocument *-- "3..6" ParticipanteMao : Participantes
    ParticipanteMao *-- "2" Carta : CartasPrivadas
    MaoDocument *-- "0..*" AcaoPoker : Acoes

    TransacaoDocument *-- "1" ReferenciaTransacao : Referencia

    MaoDocument ..> MesaDocument : IdMesa_REF
    ParticipanteMao ..> JogadorDocument : IdJogador_REF
    JogadorSentado ..> JogadorDocument : IdJogador_REF
    AcaoPoker ..> JogadorDocument : IdJogador_REF
    TransacaoDocument ..> JogadorDocument : IdJogador_REF
    ReferenciaTransacao ..> MaoDocument : IdMao_REF
```

## 04_arquitetura_aplicacao.mmd

```mermaid
flowchart LR
    U["Usuário<br/>Navegador"]:::actor

    subgraph WEB["ASP.NET Core MVC"]
        V["Views Razor<br/>Bootstrap"]:::ui
        C["Controllers<br/>Home, Jogadores, Mesas,<br/>Poker e Historico"]:::app
        E["PokerEngine<br/>Baralho, bots, apostas<br/>e avaliação da mão"]:::service
        R["PokerRepository<br/>Inserção, consulta,<br/>atualização e exclusão"]:::service
        MC["MongoContext<br/>MongoDB.Driver"]:::driver
        MD["Models<br/>Jogador, Mesa, Mao,<br/>Transacao e subdocumentos"]:::model
    end

    A[("MongoDB Atlas<br/>poker_simulator")]:::database

    U --> V
    V --> C
    C --> E
    C --> R
    E --> MD
    R --> MD
    R --> MC
    MC --> A
    C --> V

    classDef actor fill:#f3f4f6,stroke:#374151,color:#111827,stroke-width:2px;
    classDef ui fill:#e0f2fe,stroke:#0284c7,color:#111827,stroke-width:2px;
    classDef app fill:#ede9fe,stroke:#7c3aed,color:#111827,stroke-width:2px;
    classDef service fill:#dcfce7,stroke:#16a34a,color:#111827,stroke-width:2px;
    classDef driver fill:#fef3c7,stroke:#d97706,color:#111827,stroke-width:2px;
    classDef model fill:#fce7f3,stroke:#db2777,color:#111827,stroke-width:2px;
    classDef database fill:#202938,stroke:#111827,color:#ffffff,stroke-width:2px;
```

## 05_fluxo_simulacao_mao.mmd

```mermaid
sequenceDiagram
    autonumber

    actor Usuario
    participant View as View Nova Mão
    participant Controller as PokerController
    participant Repository as PokerRepository
    participant Engine as PokerEngine
    participant Mongo as MongoDB Atlas

    Usuario->>View: Seleciona jogador, mesa, bots e ação
    View->>Controller: Envia NovaMaoRequest

    Controller->>Repository: ObterJogadorAsync(IdJogador)
    Repository->>Mongo: Consulta jogadores
    Mongo-->>Repository: Documento Jogador

    Controller->>Repository: ObterMesaAsync(IdMesa)
    Repository->>Mongo: Consulta mesas
    Mongo-->>Repository: Documento Mesa

    Controller->>Engine: GerarMaoSimulada(jogador, mesa, request)

    activate Engine
    Engine->>Engine: Valida saldo e status da mesa
    Engine->>Engine: Cria e embaralha baralho
    Engine->>Engine: Cria bots e distribui cartas
    Engine->>Engine: Registra blinds e ações
    Engine->>Engine: Simula flop, turn e river
    Engine->>Engine: Avalia combinações
    Engine->>Engine: Calcula pote, vencedor e stacks finais
    Engine-->>Controller: Documento Mao completo
    deactivate Engine

    Controller->>Repository: SalvarResultadoMaoAsync(mao, jogador)

    activate Repository
    Repository->>Mongo: Insere documento em maos
    Repository->>Mongo: Atualiza saldo e estatísticas em jogadores
    Repository->>Mongo: Insere resultado em transacoes
    Mongo-->>Repository: Operações confirmadas
    Repository-->>Controller: Concluído
    deactivate Repository

    Controller-->>View: Redireciona para detalhes/histórico
    View-->>Usuario: Exibe cartas, ações, pote e vencedor
```

---

# Como executar

## 1 Clone o projeto

```bash
git clone <repositorio>
```

---

## 2 Configure o MongoDB Atlas

Edite o arquivo:

```
appsettings.json
```

Configure:

```json
{
  "MongoDb": {
    "ConnectionString": "...",
    "DatabaseName": "poker_online"
  }
}
```

---

## 3 Execute

```bash
dotnet restore
dotnet run
```

ou utilize o Visual Studio.

---

# Estrutura das collections

## jogadores

Armazena:

- informações cadastrais
- saldo
- estatísticas

---

## mesas

Armazena:

- blinds
- limite de jogadores
- participantes sentados
- status

---

## maos

Principal documento da aplicação.

Contém:

- participantes
- cartas privadas
- cartas comunitárias
- ações
- pote
- vencedor
- classificação

---

## transacoes

Registra movimentações financeiras decorrentes das partidas.

---

# Requisitos atendidos

- Banco de dados NoSQL
- Persistência utilizando MongoDB
- Interface Web
- CRUD
- Modelagem Conceitual
- Modelagem Lógica
- Simulação de dados
- Registro histórico das partidas
- Documentos incorporados
- Referências entre documentos

---

# Possíveis evoluções

- Torneios completos
- Ranking de jogadores
- Multiplayer
- Autenticação
- Inteligência artificial para bots
- Estatísticas avançadas
- Dashboard analítico

---

# Licença

Projeto desenvolvido exclusivamente para fins acadêmicos.

Banco de Dados II — Universidade Federal de Ouro Preto (UFOP).