using MongoDB.Driver;
using PokerNoSql.Web.Models;

namespace PokerNoSql.Web.Data;

public sealed class PokerRepository
{
    private readonly MongoContext _context;

    public PokerRepository(MongoContext context)
    {
        _context = context;
    }

    public async Task PrepararDadosDemonstracaoAsync()
    {
        await CriarIndicesAsync();

        if (await _context.Jogadores.CountDocumentsAsync(_ => true) == 0)
        {
            await _context.Jogadores.InsertManyAsync(
            [
                new Jogador { Nome = "Jogador Principal", Pais = "Brasil", Saldo = 1500, Nivel = "intermediario" },
                new Jogador { Nome = "Marina", Pais = "Brasil", Saldo = 1200, Nivel = "iniciante" },
                new Jogador { Nome = "Davi", Pais = "Brasil", Saldo = 2000, Nivel = "avancado" }
            ]);
        }

        if (await _context.Mesas.CountDocumentsAsync(_ => true) == 0)
        {
            await _context.Mesas.InsertManyAsync(
            [
                new Mesa
                {
                    Nome = "Mesa Universitária",
                    Tipo = "cash",
                    Status = "ativa",
                    SmallBlind = 5,
                    BigBlind = 10,
                    LimiteJogadores = 4
                },
                new Mesa
                {
                    Nome = "High Stakes",
                    Tipo = "cash",
                    Status = "ativa",
                    SmallBlind = 25,
                    BigBlind = 50,
                    LimiteJogadores = 6
                }
            ]);
        }
    }

    private async Task CriarIndicesAsync()
    {
        var jogadorNome = new CreateIndexModel<Jogador>(
            Builders<Jogador>.IndexKeys.Ascending(x => x.Nome));

        var mesaData = new CreateIndexModel<Mesa>(
            Builders<Mesa>.IndexKeys.Descending(x => x.DataCriacao));

        var maoData = new CreateIndexModel<Mao>(
            Builders<Mao>.IndexKeys.Descending(x => x.DataHoraInicio));

        var maoJogador = new CreateIndexModel<Mao>(
            Builders<Mao>.IndexKeys.Ascending("Participantes.IdJogador_REF"));

        var transacaoMao = new CreateIndexModel<Transacao>(
            Builders<Transacao>.IndexKeys.Ascending("Referencia.IdMao_REF"));

        await _context.Jogadores.Indexes.CreateOneAsync(jogadorNome);
        await _context.Mesas.Indexes.CreateOneAsync(mesaData);
        await _context.Maos.Indexes.CreateOneAsync(maoData);
        await _context.Maos.Indexes.CreateOneAsync(maoJogador);
        await _context.Transacoes.Indexes.CreateOneAsync(transacaoMao);
    }

    // Jogadores
    public Task<List<Jogador>> ListarJogadoresAsync() =>
        _context.Jogadores.Find(_ => true).SortBy(x => x.Nome).ToListAsync();

    public Task<Jogador?> ObterJogadorAsync(string id) =>
        _context.Jogadores.Find(x => x.Id == id).FirstOrDefaultAsync();

    public Task CriarJogadorAsync(Jogador jogador) =>
        _context.Jogadores.InsertOneAsync(jogador);

    public Task AtualizarJogadorAsync(Jogador jogador) =>
        _context.Jogadores.ReplaceOneAsync(x => x.Id == jogador.Id, jogador);

    public Task ExcluirJogadorAsync(string id) =>
        _context.Jogadores.DeleteOneAsync(x => x.Id == id);

    // Mesas
    public Task<List<Mesa>> ListarMesasAsync() =>
        _context.Mesas.Find(_ => true).SortByDescending(x => x.DataCriacao).ToListAsync();

    public Task<Mesa?> ObterMesaAsync(string id) =>
        _context.Mesas.Find(x => x.Id == id).FirstOrDefaultAsync();

    public Task CriarMesaAsync(Mesa mesa) =>
        _context.Mesas.InsertOneAsync(mesa);

    public Task AtualizarMesaAsync(Mesa mesa) =>
        _context.Mesas.ReplaceOneAsync(x => x.Id == mesa.Id, mesa);

    public Task ExcluirMesaAsync(string id) =>
        _context.Mesas.DeleteOneAsync(x => x.Id == id);

    // Mãos e histórico
    public Task<Mao?> ObterMaoAsync(string id) =>
        _context.Maos.Find(x => x.Id == id).FirstOrDefaultAsync();

    public Task<List<Mao>> ListarMaosAsync(int limite = 100) =>
        _context.Maos.Find(_ => true)
            .SortByDescending(x => x.DataHoraInicio)
            .Limit(limite)
            .ToListAsync();

    public Task<List<Mao>> ListarMaosPorJogadorAsync(string idJogador, int limite = 100)
    {
        var filtro = Builders<Mao>.Filter.ElemMatch(
            x => x.Participantes,
            participante => participante.IdJogador_REF == idJogador);

        return _context.Maos.Find(filtro)
            .SortByDescending(x => x.DataHoraInicio)
            .Limit(limite)
            .ToListAsync();
    }

    public Task CriarMaoEmAndamentoAsync(Mao mao) =>
        _context.Maos.InsertOneAsync(mao);

    public Task AtualizarMaoAsync(Mao mao) =>
        _context.Maos.ReplaceOneAsync(x => x.Id == mao.Id, mao);

    public async Task SalvarResultadoMaoAsync(Mao mao, string idJogadorHumano)
    {
        await _context.Maos.InsertOneAsync(mao);
        await AplicarResultadoJogadorAsync(mao, idJogadorHumano);
    }

    public async Task FinalizarMaoInterativaAsync(Mao mao, string idJogadorHumano)
    {
        await _context.Maos.ReplaceOneAsync(x => x.Id == mao.Id, mao);
        await AplicarResultadoJogadorAsync(mao, idJogadorHumano);
    }

    private async Task AplicarResultadoJogadorAsync(Mao mao, string idJogadorHumano)
    {
        var filtroTransacao = Builders<Transacao>.Filter.And(
            Builders<Transacao>.Filter.Eq(x => x.IdJogador_REF, idJogadorHumano),
            Builders<Transacao>.Filter.Eq("Referencia.IdMao_REF", mao.Id));

        if (await _context.Transacoes.CountDocumentsAsync(filtroTransacao) > 0)
        {
            return;
        }

        var participante = mao.Participantes.FirstOrDefault(x => x.IdJogador_REF == idJogadorHumano);
        var jogador = await ObterJogadorAsync(idJogadorHumano);

        if (participante is null || jogador is null)
        {
            return;
        }

        var resultadoLiquido = participante.ResultadoLiquido;
        jogador.Saldo = Math.Max(0, participante.StackFinal);
        jogador.Estatisticas.TotalMaosJogadas++;

        if (participante.Resultado is "venceu" or "empatou")
        {
            jogador.Estatisticas.TotalVitorias++;
        }

        if (resultadoLiquido >= 0)
        {
            jogador.Estatisticas.TotalGanhos += resultadoLiquido;
        }
        else
        {
            jogador.Estatisticas.TotalPerdas += Math.Abs(resultadoLiquido);
        }

        if (participante.ValorGanho > jogador.Estatisticas.MaiorPoteVencido)
        {
            jogador.Estatisticas.MaiorPoteVencido = participante.ValorGanho;
        }

        await AtualizarJogadorAsync(jogador);

        await _context.Transacoes.InsertOneAsync(new Transacao
        {
            IdJogador_REF = jogador.Id,
            Tipo = "resultado_mao",
            Valor = resultadoLiquido,
            Status = "confirmada",
            Referencia = new ReferenciaTransacao
            {
                IdMao_REF = mao.Id,
                Descricao = $"Resultado da mão {mao.Modo} na mesa {mao.NomeMesa}"
            }
        });
    }

    public async Task<DashboardViewModel> ObterDashboardAsync()
    {
        var ultimasMaos = await _context.Maos.Find(_ => true)
            .SortByDescending(x => x.DataHoraInicio)
            .Limit(5)
            .ToListAsync();

        var maiorPote = await _context.Maos.Find(_ => true)
            .SortByDescending(x => x.PoteFinal)
            .Limit(1)
            .FirstOrDefaultAsync();

        var jogadores = await _context.Jogadores.Find(_ => true).ToListAsync();

        return new DashboardViewModel
        {
            TotalJogadores = jogadores.Count,
            TotalMesas = await _context.Mesas.CountDocumentsAsync(_ => true),
            TotalMaos = await _context.Maos.CountDocumentsAsync(_ => true),
            MaiorPote = maiorPote?.PoteFinal ?? 0,
            TotalFichas = jogadores.Sum(x => x.Saldo),
            UltimasMaos = ultimasMaos,
            Ranking = jogadores
                .OrderByDescending(x => x.Estatisticas.TotalVitorias)
                .ThenByDescending(x => x.Saldo)
                .Take(5)
                .ToList()
        };
    }
}
