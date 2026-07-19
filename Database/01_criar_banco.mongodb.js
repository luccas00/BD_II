/*
 * Projeto Prático - CSI603 Banco de Dados II
 * Poker NoSQL
 * Etapa 4: criação das collections e índices
 *
 * Execução: MongoDB Shell (mongosh), MongoDB Compass ou Atlas Data Explorer.
 * O script é idempotente: pode ser executado mais de uma vez.
 */

const nomeBanco = "poker_simulator";
db = db.getSiblingDB(nomeBanco);

const collections = ["jogadores", "mesas", "maos", "transacoes"];
const existentes = db.getCollectionNames();

collections.forEach((nome) => {
  if (!existentes.includes(nome)) {
    db.createCollection(nome);
    print(`Collection criada: ${nome}`);
  } else {
    print(`Collection já existe: ${nome}`);
  }
});

// Índices equivalentes aos criados pela aplicação C#.
db.jogadores.createIndex(
  { Nome: 1 },
  { name: "idx_jogadores_nome" }
);

db.mesas.createIndex(
  { DataCriacao: -1 },
  { name: "idx_mesas_data_criacao" }
);

db.maos.createIndex(
  { DataHoraInicio: -1 },
  { name: "idx_maos_data_inicio" }
);

db.maos.createIndex(
  { "Participantes.IdJogador_REF": 1 },
  { name: "idx_maos_participantes_jogador" }
);

db.transacoes.createIndex(
  { "Referencia.IdMao_REF": 1 },
  { name: "idx_transacoes_mao" }
);

print(`Banco preparado: ${nomeBanco}`);
