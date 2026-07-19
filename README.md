# ♠ Poker NoSQL - Simulador de Poker utilizando MongoDB

> Trabalho Prático da disciplina **Banco de Dados II** – Universidade Federal de Ouro Preto (UFOP)

## Integrantes

- **Luccas Carneiro** – 20.1.8015
- **Thiago Ker** – 23.1.1111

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

# Diagramas

Todos os diagramas utilizados no desenvolvimento encontram-se disponíveis na pasta:

```
wwwroot/images/diagramas
```

São disponibilizados:

- Modelo Conceitual
- Modelo Lógico (Alto Nível)
- Modelo Lógico (Baixo Nível)
- Arquitetura da Aplicação
- Fluxo da Simulação de uma Mão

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