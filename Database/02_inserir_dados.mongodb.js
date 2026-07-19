/*
 * Projeto Prático - CSI603 Banco de Dados II
 * Poker NoSQL
 * Etapa 4: inserção de dados de demonstração
 *
 * O script utiliza replaceOne com upsert para poder ser executado mais de uma vez.
 * Os nomes dos campos seguem exatamente as propriedades persistidas pela aplicação C#.
 */

const nomeBanco = "poker_simulator";
db = db.getSiblingDB(nomeBanco);

const jogadorId = "demo-jogador-luccas";
const mesaId = "demo-mesa-universitaria";
const maoId = "demo-mao-001";
const transacaoId = "demo-transacao-001";

const dataCadastro = ISODate("2026-07-18T18:00:00Z");
const dataInicio = ISODate("2026-07-18T20:00:00Z");
const dataFim = ISODate("2026-07-18T20:04:00Z");

db.jogadores.replaceOne(
  { _id: jogadorId },
  {
    _id: jogadorId,
    Nome: "Luccas Carneiro",
    Pais: "Brasil",
    Saldo: NumberDecimal("1230.00"),
    Nivel: "intermediario",
    DataCadastro: dataCadastro,
    Estatisticas: {
      TotalMaosJogadas: 1,
      TotalVitorias: 1,
      MaiorPoteVencido: NumberDecimal("280.00"),
      TotalGanhos: NumberDecimal("230.00"),
      TotalPerdas: NumberDecimal("0.00")
    }
  },
  { upsert: true }
);

db.mesas.replaceOne(
  { _id: mesaId },
  {
    _id: mesaId,
    Nome: "Mesa Universitária",
    Tipo: "cash",
    Status: "ativa",
    SmallBlind: NumberDecimal("5.00"),
    BigBlind: NumberDecimal("10.00"),
    LimiteJogadores: 4,
    DataCriacao: dataCadastro,
    JogadoresSentados: []
  },
  { upsert: true }
);

db.maos.replaceOne(
  { _id: maoId },
  {
    _id: maoId,
    Modo: "simulada",
    IdMesa_REF: mesaId,
    NomeMesa: "Mesa Universitária",
    IdJogadorHumano_REF: jogadorId,
    DataHoraInicio: dataInicio,
    DataHoraFim: dataFim,
    PoteAtual: NumberDecimal("280.00"),
    PoteFinal: NumberDecimal("280.00"),
    MaiorApostaAtual: NumberDecimal("80.00"),
    RodadaAtual: "showdown",
    Status: "finalizada",
    Vencedor_REF: jogadorId,
    NomeVencedor: "Luccas Carneiro",
    ClassificacaoVencedora: "Sequência",
    ResultadoDescricao: "Luccas Carneiro venceu com Sequência.",
    BaralhoRestante: [],
    CartasComunitarias: [
      { Valor: "10", Naipe: "copas", Forca: 10 },
      { Valor: "J", Naipe: "espadas", Forca: 11 },
      { Valor: "Q", Naipe: "ouros", Forca: 12 },
      { Valor: "2", Naipe: "paus", Forca: 2 },
      { Valor: "7", Naipe: "copas", Forca: 7 }
    ],
    Participantes: [
      {
        IdJogador_REF: jogadorId,
        Nome: "Luccas Carneiro",
        EhBot: false,
        Posicao: 1,
        StackInicial: NumberDecimal("1000.00"),
        StackAtual: NumberDecimal("1230.00"),
        StackFinal: NumberDecimal("1230.00"),
        ApostaRodada: NumberDecimal("0.00"),
        ValorApostado: NumberDecimal("50.00"),
        Resultado: "venceu",
        ValorGanho: NumberDecimal("280.00"),
        Desistiu: false,
        EstaAllIn: false,
        CartasPrivadas: [
          { Valor: "A", Naipe: "copas", Forca: 14 },
          { Valor: "K", Naipe: "copas", Forca: 13 }
        ],
        PontuacaoFinal: NumberLong("5000000"),
        Classificacao: "Sequência"
      },
      {
        IdJogador_REF: "bot-1-demo",
        Nome: "Bot Ada",
        EhBot: true,
        Posicao: 2,
        StackInicial: NumberDecimal("1000.00"),
        StackAtual: NumberDecimal("920.00"),
        StackFinal: NumberDecimal("920.00"),
        ApostaRodada: NumberDecimal("0.00"),
        ValorApostado: NumberDecimal("80.00"),
        Resultado: "perdeu",
        ValorGanho: NumberDecimal("0.00"),
        Desistiu: false,
        EstaAllIn: false,
        CartasPrivadas: [
          { Valor: "Q", Naipe: "paus", Forca: 12 },
          { Valor: "9", Naipe: "copas", Forca: 9 }
        ],
        PontuacaoFinal: NumberLong("1000000"),
        Classificacao: "Par"
      },
      {
        IdJogador_REF: "bot-2-demo",
        Nome: "Bot Turing",
        EhBot: true,
        Posicao: 3,
        StackInicial: NumberDecimal("1000.00"),
        StackAtual: NumberDecimal("850.00"),
        StackFinal: NumberDecimal("850.00"),
        ApostaRodada: NumberDecimal("0.00"),
        ValorApostado: NumberDecimal("150.00"),
        Resultado: "desistiu",
        ValorGanho: NumberDecimal("0.00"),
        Desistiu: true,
        EstaAllIn: false,
        CartasPrivadas: [
          { Valor: "4", Naipe: "espadas", Forca: 4 },
          { Valor: "4", Naipe: "ouros", Forca: 4 }
        ],
        PontuacaoFinal: NumberLong("1000000"),
        Classificacao: "Par"
      }
    ],
    Acoes: [
      {
        IdJogador_REF: jogadorId,
        Nome: "Luccas Carneiro",
        TipoAcao: "small-blind",
        Rodada: "pre-flop",
        Valor: NumberDecimal("5.00"),
        Ordem: 1,
        DataHora: ISODate("2026-07-18T20:00:05Z")
      },
      {
        IdJogador_REF: "bot-1-demo",
        Nome: "Bot Ada",
        TipoAcao: "big-blind",
        Rodada: "pre-flop",
        Valor: NumberDecimal("10.00"),
        Ordem: 2,
        DataHora: ISODate("2026-07-18T20:00:08Z")
      },
      {
        IdJogador_REF: jogadorId,
        Nome: "Luccas Carneiro",
        TipoAcao: "raise",
        Rodada: "pre-flop",
        Valor: NumberDecimal("45.00"),
        Ordem: 3,
        DataHora: ISODate("2026-07-18T20:00:20Z")
      },
      {
        IdJogador_REF: "bot-1-demo",
        Nome: "Bot Ada",
        TipoAcao: "call",
        Rodada: "pre-flop",
        Valor: NumberDecimal("40.00"),
        Ordem: 4,
        DataHora: ISODate("2026-07-18T20:00:25Z")
      },
      {
        IdJogador_REF: "bot-2-demo",
        Nome: "Bot Turing",
        TipoAcao: "call",
        Rodada: "pre-flop",
        Valor: NumberDecimal("50.00"),
        Ordem: 5,
        DataHora: ISODate("2026-07-18T20:00:29Z")
      },
      {
        IdJogador_REF: "bot-2-demo",
        Nome: "Bot Turing",
        TipoAcao: "fold",
        Rodada: "turn",
        Valor: NumberDecimal("0.00"),
        Ordem: 6,
        DataHora: ISODate("2026-07-18T20:02:20Z")
      }
    ]
  },
  { upsert: true }
);

db.transacoes.replaceOne(
  { _id: transacaoId },
  {
    _id: transacaoId,
    IdJogador_REF: jogadorId,
    Tipo: "resultado_mao",
    Valor: NumberDecimal("230.00"),
    DataHora: dataFim,
    Status: "confirmada",
    Referencia: {
      IdMao_REF: maoId,
      Descricao: "Resultado da mão simulada na mesa Mesa Universitária"
    }
  },
  { upsert: true }
);

print("Dados de demonstração inseridos/atualizados com sucesso.");
print(`Jogador: ${jogadorId}`);
print(`Mesa: ${mesaId}`);
print(`Mão: ${maoId}`);
print(`Transação: ${transacaoId}`);
