/* Consultas úteis para a apresentação e validação do banco. */

db = db.getSiblingDB("poker_simulator");

print("1) Últimas mãos:");
db.maos.find(
  {},
  { NomeMesa: 1, Modo: 1, Status: 1, RodadaAtual: 1, PoteFinal: 1, NomeVencedor: 1 }
).sort({ DataHoraInicio: -1 }).limit(5);

print("2) Mãos com participação de um jogador:");
db.maos.find({ "Participantes.IdJogador_REF": "demo-jogador-luccas" });

print("3) Ações da mão de demonstração:");
db.maos.aggregate([
  { $match: { _id: "demo-mao-001" } },
  { $unwind: "$Acoes" },
  { $sort: { "Acoes.Ordem": 1 } },
  { $project: { _id: 0, Rodada: "$Acoes.Rodada", Jogador: "$Acoes.Nome", Acao: "$Acoes.TipoAcao", Valor: "$Acoes.Valor" } }
]);

print("4) Ranking por vitórias:");
db.jogadores.find(
  {},
  { Nome: 1, Saldo: 1, "Estatisticas.TotalVitorias": 1 }
).sort({ "Estatisticas.TotalVitorias": -1, Saldo: -1 });

print("5) Transações ligadas a uma mão:");
db.transacoes.find({ "Referencia.IdMao_REF": "demo-mao-001" });
