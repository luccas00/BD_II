using PokerNoSql.Web.Models;

namespace PokerNoSql.Web.Services;

public sealed class PokerEngine
{
    private static readonly string[] NomesBots =
    [
        "Bot Alpha", "Bot Bravo", "Bot Charlie", "Bot Delta", "Bot Echo"
    ];

    public Mao GerarMaoSimulada(Jogador jogador, Mesa mesa, NovaMaoRequest request)
    {
        ValidarInicio(jogador, mesa);
        ArgumentNullException.ThrowIfNull(request);

        var maximoBots = Math.Max(2, Math.Min(5, mesa.LimiteJogadores - 1));
        var quantidadeBots = Math.Clamp(request.QuantidadeBots, 2, maximoBots);
        var baralho = CriarBaralho();
        Embaralhar(baralho);
        var participantes = CriarParticipantes(jogador, mesa, quantidadeBots);

        DistribuirCartasPrivadas(participantes, baralho);

        var comunitarias = Comprar(baralho, 5);
        var acoes = new List<AcaoPoker>();
        var contribuicoes = participantes.ToDictionary(x => x.IdJogador_REF, _ => 0m);
        var ativos = participantes.Select(x => x.IdJogador_REF).ToHashSet();
        var ordem = 1;

        // No modo de simulação, os dois primeiros bots pagam os blinds.
        ApostarSimulacao(participantes[1], mesa.SmallBlind, "small-blind", "pre-flop", acoes, contribuicoes, ref ordem);
        ApostarSimulacao(participantes[2], mesa.BigBlind, "big-blind", "pre-flop", acoes, contribuicoes, ref ordem);

        AplicarAcaoHumanaSimulada(
            participantes[0], mesa, request, ativos, acoes, contribuicoes, ref ordem);

        AplicarAcoesBotsPreFlopSimulada(
            participantes.Skip(1).ToList(), mesa, ativos, acoes, contribuicoes, ref ordem);

        SimularRodada("flop", participantes, mesa, ativos, acoes, contribuicoes, ref ordem, 1);
        SimularRodada("turn", participantes, mesa, ativos, acoes, contribuicoes, ref ordem, 2);
        SimularRodada("river", participantes, mesa, ativos, acoes, contribuicoes, ref ordem, 3);

        foreach (var participante in participantes)
        {
            var avaliacao = AvaliarMelhorMao(participante.CartasPrivadas, comunitarias);
            participante.PontuacaoFinal = avaliacao.Pontuacao;
            participante.Classificacao = avaliacao.Classificacao;
            participante.ValorApostado = contribuicoes[participante.IdJogador_REF];
        }

        if (ativos.Count == 0)
        {
            ativos.Add(participantes[1].IdJogador_REF);
            participantes[1].Desistiu = false;
        }

        var elegiveis = participantes.Where(x => ativos.Contains(x.IdJogador_REF)).ToList();
        var maiorPontuacao = elegiveis.Max(x => x.PontuacaoFinal);
        var vencedores = elegiveis.Where(x => x.PontuacaoFinal == maiorPontuacao).ToList();
        var pote = contribuicoes.Values.Sum();
        var premioIndividual = vencedores.Count == 0 ? 0 : pote / vencedores.Count;

        foreach (var participante in participantes)
        {
            var venceu = vencedores.Any(x => x.IdJogador_REF == participante.IdJogador_REF);
            participante.ValorGanho = venceu ? premioIndividual : 0;
            participante.StackFinal = participante.StackInicial - participante.ValorApostado + participante.ValorGanho;
            participante.StackAtual = participante.StackFinal;

            participante.Resultado = participante.Desistiu
                ? "desistiu"
                : venceu
                    ? vencedores.Count == 1 ? "venceu" : "empatou"
                    : "perdeu";
        }

        var nomesVencedores = string.Join(", ", vencedores.Select(x => x.Nome));
        var classificacaoVencedora = vencedores.First().Classificacao;
        var descricao = vencedores.Count == 1
            ? $"{nomesVencedores} venceu com {classificacaoVencedora}."
            : $"Empate entre {nomesVencedores}, com {classificacaoVencedora}.";

        return new Mao
        {
            Modo = "simulada",
            IdMesa_REF = mesa.Id,
            NomeMesa = mesa.Nome,
            IdJogadorHumano_REF = jogador.Id,
            DataHoraInicio = DateTime.UtcNow.AddMinutes(-Random.Shared.Next(1, 5)),
            DataHoraFim = DateTime.UtcNow,
            PoteAtual = pote,
            PoteFinal = pote,
            RodadaAtual = "showdown",
            Status = "finalizada",
            Vencedor_REF = vencedores.First().IdJogador_REF,
            NomeVencedor = nomesVencedores,
            ClassificacaoVencedora = classificacaoVencedora,
            ResultadoDescricao = descricao,
            CartasComunitarias = comunitarias,
            Participantes = participantes,
            Acoes = acoes
        };
    }

    public Mao IniciarMaoInterativa(Jogador jogador, Mesa mesa, IniciarPartidaRequest request)
    {
        ValidarInicio(jogador, mesa);
        ArgumentNullException.ThrowIfNull(request);

        if (jogador.Saldo < mesa.SmallBlind)
        {
            throw new InvalidOperationException("O jogador não possui fichas suficientes para pagar o small blind.");
        }

        var maximoBots = Math.Max(2, Math.Min(5, mesa.LimiteJogadores - 1));
        var quantidadeBots = Math.Clamp(request.QuantidadeBots, 2, maximoBots);
        var baralho = CriarBaralho();
        Embaralhar(baralho);
        var participantes = CriarParticipantes(jogador, mesa, quantidadeBots);

        foreach (var participante in participantes)
        {
            participante.StackAtual = participante.StackInicial;
        }

        DistribuirCartasPrivadas(participantes, baralho);

        var mao = new Mao
        {
            Modo = "interativa",
            IdMesa_REF = mesa.Id,
            NomeMesa = mesa.Nome,
            IdJogadorHumano_REF = jogador.Id,
            DataHoraInicio = DateTime.UtcNow,
            RodadaAtual = "pre-flop",
            Status = "em_andamento",
            BaralhoRestante = baralho,
            Participantes = participantes
        };

        // Para tornar a mão realmente jogável, o humano inicia no small blind
        // e o primeiro bot no big blind.
        ApostarInterativo(mao, participantes[0], mesa.SmallBlind, "small-blind");
        ApostarInterativo(mao, participantes[1], mesa.BigBlind, "big-blind");
        mao.MaiorApostaAtual = participantes.Max(x => x.ApostaRodada);

        return mao;
    }

    public void AplicarAcaoInterativa(Mao mao, Mesa mesa, AcaoPartidaRequest request)
    {
        ArgumentNullException.ThrowIfNull(mao);
        ArgumentNullException.ThrowIfNull(mesa);
        ArgumentNullException.ThrowIfNull(request);

        if (!mao.EhInterativa || !mao.EmAndamento)
        {
            throw new InvalidOperationException("Esta mão não está disponível para receber ações.");
        }

        var humano = mao.Participantes.FirstOrDefault(x => x.IdJogador_REF == mao.IdJogadorHumano_REF && !x.EhBot)
            ?? throw new InvalidOperationException("O jogador humano da mão não foi encontrado.");

        if (humano.Desistiu || humano.EstaAllIn)
        {
            throw new InvalidOperationException("O jogador não pode executar outra ação nesta mão.");
        }

        var acao = request.Acao.Trim().ToLowerInvariant();
        var valorParaPagar = Math.Max(0, mao.MaiorApostaAtual - humano.ApostaRodada);

        switch (acao)
        {
            case "fold":
                humano.Desistiu = true;
                RegistrarAcaoInterativa(mao, humano, "fold", 0);
                break;

            case "check":
                if (valorParaPagar > 0)
                {
                    throw new InvalidOperationException($"Existe uma aposta de {valorParaPagar:N2} fichas para pagar. Use Call, Raise, All-in ou Fold.");
                }

                RegistrarAcaoInterativa(mao, humano, "check", 0);
                break;

            case "call":
                if (valorParaPagar <= 0)
                {
                    RegistrarAcaoInterativa(mao, humano, "check", 0);
                }
                else
                {
                    ApostarInterativo(mao, humano, valorParaPagar, "call");
                }
                break;

            case "raise":
                var minimoRaise = mao.MaiorApostaAtual + mesa.BigBlind;
                var maximoRaise = humano.ApostaRodada + humano.StackAtual;

                if (request.ValorRaise < minimoRaise)
                {
                    throw new InvalidOperationException($"O raise mínimo nesta rodada é {minimoRaise:N2} fichas.");
                }

                if (request.ValorRaise > maximoRaise)
                {
                    throw new InvalidOperationException($"Seu stack permite apostar no máximo {maximoRaise:N2} fichas nesta rodada.");
                }

                ApostarInterativo(
                    mao,
                    humano,
                    request.ValorRaise - humano.ApostaRodada,
                    "raise");
                mao.MaiorApostaAtual = Math.Max(mao.MaiorApostaAtual, humano.ApostaRodada);
                break;

            case "all-in":
                ApostarInterativo(mao, humano, humano.StackAtual, "all-in");
                mao.MaiorApostaAtual = Math.Max(mao.MaiorApostaAtual, humano.ApostaRodada);
                break;

            default:
                throw new InvalidOperationException("Selecione uma ação válida.");
        }

        ExecutarAcoesBotsInterativas(mao);

        var ativos = ObterAtivos(mao);
        if (ativos.Count == 1)
        {
            FinalizarPorDesistencia(mao, ativos[0]);
            return;
        }

        if (humano.Desistiu || humano.EstaAllIn || ativos.All(x => x.EstaAllIn))
        {
            CompletarCartasComunitarias(mao);
            FinalizarShowdown(mao);
            return;
        }

        AvancarRodada(mao);
    }

    private static void ValidarInicio(Jogador jogador, Mesa mesa)
    {
        ArgumentNullException.ThrowIfNull(jogador);
        ArgumentNullException.ThrowIfNull(mesa);

        if (jogador.Saldo <= 0)
        {
            throw new InvalidOperationException("O jogador não possui saldo para iniciar uma mão.");
        }

        if (!mesa.Status.Equals("ativa", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("A mesa selecionada não está ativa.");
        }
    }

    private static List<ParticipanteMao> CriarParticipantes(Jogador jogador, Mesa mesa, int quantidadeBots)
    {
        var participantes = new List<ParticipanteMao>
        {
            new()
            {
                IdJogador_REF = jogador.Id,
                Nome = jogador.Nome,
                EhBot = false,
                Posicao = 1,
                StackInicial = jogador.Saldo
            }
        };

        var stackBot = Math.Max(1000m, mesa.BigBlind * 100);
        for (var i = 0; i < quantidadeBots; i++)
        {
            participantes.Add(new ParticipanteMao
            {
                IdJogador_REF = $"BOT{i + 1:000}",
                Nome = NomesBots[i],
                EhBot = true,
                Posicao = i + 2,
                StackInicial = stackBot
            });
        }

        return participantes;
    }

    private static void DistribuirCartasPrivadas(List<ParticipanteMao> participantes, List<Carta> baralho)
    {
        for (var volta = 0; volta < 2; volta++)
        {
            foreach (var participante in participantes)
            {
                participante.CartasPrivadas.Add(ComprarUma(baralho));
            }
        }
    }

    private static void ExecutarAcoesBotsInterativas(Mao mao)
    {
        foreach (var bot in mao.Participantes.Where(x => x.EhBot && !x.Desistiu && !x.EstaAllIn).OrderBy(x => x.Posicao))
        {
            var valorParaPagar = Math.Max(0, mao.MaiorApostaAtual - bot.ApostaRodada);
            var forca = EstimarForcaParcial(bot.CartasPrivadas, mao.CartasComunitarias);
            var ativosAntes = ObterAtivos(mao).Count;

            var chanceFold = valorParaPagar <= 0
                ? 0
                : forca switch
                {
                    <= 1 => 42,
                    2 => 24,
                    3 => 10,
                    _ => 3
                };

            // O último bot pode desistir para o humano, mas nunca deixa a mão sem vencedor
            // quando o jogador humano já abandonou a rodada.
            var humanoAtivo = mao.Participantes.Any(x => !x.EhBot && !x.Desistiu);
            var podeDesistir = ativosAntes > 2 || (ativosAntes == 2 && humanoAtivo);
            if (chanceFold > 0 && podeDesistir && Random.Shared.Next(100) < chanceFold)
            {
                bot.Desistiu = true;
                RegistrarAcaoInterativa(mao, bot, "fold", 0);
                continue;
            }

            if (valorParaPagar > 0)
            {
                ApostarInterativo(mao, bot, valorParaPagar, "call");
            }
            else
            {
                RegistrarAcaoInterativa(mao, bot, "check", 0);
            }
        }
    }

    private static int EstimarForcaParcial(IReadOnlyList<Carta> privadas, IReadOnlyList<Carta> comunitarias)
    {
        var todas = privadas.Concat(comunitarias).ToList();
        var grupos = todas.GroupBy(x => x.Forca).Select(x => x.Count()).OrderByDescending(x => x).ToList();
        var mesmoNaipe = todas.GroupBy(x => x.Naipe, StringComparer.OrdinalIgnoreCase).Max(x => x.Count());

        if (grupos.FirstOrDefault() >= 3 || mesmoNaipe >= 4)
        {
            return 4;
        }

        if (grupos.Count(x => x >= 2) >= 2)
        {
            return 3;
        }

        if (grupos.FirstOrDefault() == 2)
        {
            return 2;
        }

        if (privadas.Any(x => x.Forca >= 12))
        {
            return 1;
        }

        return 0;
    }

    private static void AvancarRodada(Mao mao)
    {
        foreach (var participante in mao.Participantes)
        {
            participante.ApostaRodada = 0;
        }

        mao.MaiorApostaAtual = 0;

        switch (mao.RodadaAtual)
        {
            case "pre-flop":
                mao.CartasComunitarias.AddRange(Comprar(mao.BaralhoRestante, 3));
                mao.RodadaAtual = "flop";
                break;

            case "flop":
                mao.CartasComunitarias.Add(ComprarUma(mao.BaralhoRestante));
                mao.RodadaAtual = "turn";
                break;

            case "turn":
                mao.CartasComunitarias.Add(ComprarUma(mao.BaralhoRestante));
                mao.RodadaAtual = "river";
                break;

            case "river":
                FinalizarShowdown(mao);
                break;

            default:
                throw new InvalidOperationException("A rodada atual da mão é inválida.");
        }
    }

    private static void CompletarCartasComunitarias(Mao mao)
    {
        while (mao.CartasComunitarias.Count < 5)
        {
            mao.CartasComunitarias.Add(ComprarUma(mao.BaralhoRestante));
        }

        mao.RodadaAtual = "showdown";
    }

    private static void FinalizarPorDesistencia(Mao mao, ParticipanteMao vencedor)
    {
        var pote = mao.PoteAtual;
        vencedor.ValorGanho = pote;
        vencedor.StackAtual += pote;
        vencedor.Classificacao = "Vitória por desistência";
        vencedor.PontuacaoFinal = long.MaxValue;

        foreach (var participante in mao.Participantes)
        {
            participante.StackFinal = participante.StackAtual;
            participante.Resultado = participante.IdJogador_REF == vencedor.IdJogador_REF
                ? "venceu"
                : participante.Desistiu ? "desistiu" : "perdeu";
        }

        mao.PoteFinal = pote;
        mao.Vencedor_REF = vencedor.IdJogador_REF;
        mao.NomeVencedor = vencedor.Nome;
        mao.ClassificacaoVencedora = vencedor.Classificacao;
        mao.ResultadoDescricao = $"{vencedor.Nome} venceu porque todos os adversários desistiram.";
        ConcluirMao(mao);
    }

    private static void FinalizarShowdown(Mao mao)
    {
        CompletarCartasComunitarias(mao);
        var ativos = ObterAtivos(mao);

        foreach (var participante in mao.Participantes)
        {
            var avaliacao = AvaliarMelhorMao(participante.CartasPrivadas, mao.CartasComunitarias);
            participante.PontuacaoFinal = avaliacao.Pontuacao;
            participante.Classificacao = participante.Desistiu ? "Desistiu" : avaliacao.Classificacao;
        }

        var maiorPontuacao = ativos.Max(x => x.PontuacaoFinal);
        var vencedores = ativos.Where(x => x.PontuacaoFinal == maiorPontuacao).ToList();
        var premioIndividual = mao.PoteAtual / vencedores.Count;

        foreach (var participante in mao.Participantes)
        {
            var venceu = vencedores.Any(x => x.IdJogador_REF == participante.IdJogador_REF);
            participante.ValorGanho = venceu ? premioIndividual : 0;
            participante.StackAtual += participante.ValorGanho;
            participante.StackFinal = participante.StackAtual;
            participante.Resultado = participante.Desistiu
                ? "desistiu"
                : venceu
                    ? vencedores.Count == 1 ? "venceu" : "empatou"
                    : "perdeu";
        }

        var nomesVencedores = string.Join(", ", vencedores.Select(x => x.Nome));
        var classificacaoVencedora = vencedores[0].Classificacao;

        mao.PoteFinal = mao.PoteAtual;
        mao.Vencedor_REF = vencedores[0].IdJogador_REF;
        mao.NomeVencedor = nomesVencedores;
        mao.ClassificacaoVencedora = classificacaoVencedora;
        mao.ResultadoDescricao = vencedores.Count == 1
            ? $"{nomesVencedores} venceu com {classificacaoVencedora}."
            : $"Empate entre {nomesVencedores}, com {classificacaoVencedora}.";
        ConcluirMao(mao);
    }

    private static void ConcluirMao(Mao mao)
    {
        mao.Status = "finalizada";
        mao.RodadaAtual = "showdown";
        mao.DataHoraFim = DateTime.UtcNow;
        mao.MaiorApostaAtual = 0;
        mao.BaralhoRestante.Clear();
    }

    private static List<ParticipanteMao> ObterAtivos(Mao mao) =>
        mao.Participantes.Where(x => !x.Desistiu).ToList();

    private static void ApostarInterativo(Mao mao, ParticipanteMao participante, decimal valorSolicitado, string tipoAcao)
    {
        var valor = Math.Min(Math.Max(0, valorSolicitado), participante.StackAtual);
        participante.StackAtual -= valor;
        participante.ApostaRodada += valor;
        participante.ValorApostado += valor;
        mao.PoteAtual += valor;

        if (participante.StackAtual == 0 && valor > 0)
        {
            participante.EstaAllIn = true;
            if (tipoAcao is not "small-blind" and not "big-blind")
            {
                tipoAcao = "all-in";
            }
        }

        mao.MaiorApostaAtual = Math.Max(mao.MaiorApostaAtual, participante.ApostaRodada);
        RegistrarAcaoInterativa(mao, participante, tipoAcao, valor);
    }

    private static void RegistrarAcaoInterativa(Mao mao, ParticipanteMao participante, string tipoAcao, decimal valor)
    {
        mao.Acoes.Add(new AcaoPoker
        {
            IdJogador_REF = participante.IdJogador_REF,
            Nome = participante.Nome,
            TipoAcao = tipoAcao,
            Rodada = mao.RodadaAtual,
            Valor = valor,
            Ordem = mao.Acoes.Count + 1,
            DataHora = DateTime.UtcNow
        });
    }

    private static void AplicarAcaoHumanaSimulada(
        ParticipanteMao humano,
        Mesa mesa,
        NovaMaoRequest request,
        HashSet<string> ativos,
        List<AcaoPoker> acoes,
        Dictionary<string, decimal> contribuicoes,
        ref int ordem)
    {
        var acao = request.AcaoJogador.Trim().ToLowerInvariant();

        switch (acao)
        {
            case "fold":
                RegistrarAcaoSimulada(humano, "fold", "pre-flop", 0, acoes, ref ordem);
                humano.Desistiu = true;
                ativos.Remove(humano.IdJogador_REF);
                break;

            case "check":
                RegistrarAcaoSimulada(humano, "check", "pre-flop", 0, acoes, ref ordem);
                break;

            case "call":
                ApostarSimulacao(humano, mesa.BigBlind, "call", "pre-flop", acoes, contribuicoes, ref ordem);
                break;

            case "all-in":
                ApostarSimulacao(humano, humano.StackInicial, "all-in", "pre-flop", acoes, contribuicoes, ref ordem);
                break;

            default:
                var alvoRaise = Math.Max(request.ApostaJogador, mesa.BigBlind * 2);
                ApostarSimulacao(humano, alvoRaise, "raise", "pre-flop", acoes, contribuicoes, ref ordem);
                break;
        }
    }

    private static void AplicarAcoesBotsPreFlopSimulada(
        List<ParticipanteMao> bots,
        Mesa mesa,
        HashSet<string> ativos,
        List<AcaoPoker> acoes,
        Dictionary<string, decimal> contribuicoes,
        ref int ordem)
    {
        var maiorAposta = contribuicoes.Values.Max();

        foreach (var bot in bots)
        {
            if (!ativos.Contains(bot.IdJogador_REF))
            {
                continue;
            }

            var sorteio = Random.Shared.Next(100);
            if (sorteio < 12 && ativos.Count > 2)
            {
                RegistrarAcaoSimulada(bot, "fold", "pre-flop", 0, acoes, ref ordem);
                bot.Desistiu = true;
                ativos.Remove(bot.IdJogador_REF);
                continue;
            }

            if (sorteio >= 82)
            {
                var alvo = maiorAposta + mesa.BigBlind * Random.Shared.Next(1, 4);
                var adicional = Math.Max(0, alvo - contribuicoes[bot.IdJogador_REF]);
                ApostarSimulacao(bot, adicional, "raise", "pre-flop", acoes, contribuicoes, ref ordem);
                maiorAposta = Math.Max(maiorAposta, contribuicoes[bot.IdJogador_REF]);
                continue;
            }

            var valorCall = Math.Max(0, maiorAposta - contribuicoes[bot.IdJogador_REF]);
            ApostarSimulacao(bot, valorCall, valorCall == 0 ? "check" : "call", "pre-flop", acoes, contribuicoes, ref ordem);
        }
    }

    private static void SimularRodada(
        string rodada,
        List<ParticipanteMao> participantes,
        Mesa mesa,
        HashSet<string> ativos,
        List<AcaoPoker> acoes,
        Dictionary<string, decimal> contribuicoes,
        ref int ordem,
        int multiplicador)
    {
        if (ativos.Count <= 1)
        {
            return;
        }

        var ativosNaRodada = participantes.Where(x => ativos.Contains(x.IdJogador_REF)).ToList();
        var existeAposta = Random.Shared.Next(100) < 65;
        var valorAposta = existeAposta ? mesa.BigBlind * multiplicador : 0;
        var agressor = existeAposta ? ativosNaRodada[Random.Shared.Next(ativosNaRodada.Count)] : null;

        foreach (var participante in ativosNaRodada)
        {
            if (!ativos.Contains(participante.IdJogador_REF))
            {
                continue;
            }

            if (agressor?.IdJogador_REF == participante.IdJogador_REF)
            {
                ApostarSimulacao(participante, valorAposta, "bet", rodada, acoes, contribuicoes, ref ordem);
                continue;
            }

            if (existeAposta)
            {
                var podeDesistir = participante.EhBot && ativos.Count > 2;
                if (podeDesistir && Random.Shared.Next(100) < 14)
                {
                    RegistrarAcaoSimulada(participante, "fold", rodada, 0, acoes, ref ordem);
                    participante.Desistiu = true;
                    ativos.Remove(participante.IdJogador_REF);
                    continue;
                }

                ApostarSimulacao(participante, valorAposta, "call", rodada, acoes, contribuicoes, ref ordem);
            }
            else
            {
                RegistrarAcaoSimulada(participante, "check", rodada, 0, acoes, ref ordem);
            }
        }
    }

    private static void ApostarSimulacao(
        ParticipanteMao participante,
        decimal valorSolicitado,
        string tipoAcao,
        string rodada,
        List<AcaoPoker> acoes,
        Dictionary<string, decimal> contribuicoes,
        ref int ordem)
    {
        var jaApostado = contribuicoes[participante.IdJogador_REF];
        var disponivel = Math.Max(0, participante.StackInicial - jaApostado);
        var valor = Math.Min(Math.Max(0, valorSolicitado), disponivel);

        contribuicoes[participante.IdJogador_REF] += valor;
        RegistrarAcaoSimulada(participante,
            valor == disponivel && disponivel > 0 && tipoAcao is not "small-blind" and not "big-blind"
                ? "all-in"
                : tipoAcao,
            rodada,
            valor,
            acoes,
            ref ordem);
    }

    private static void RegistrarAcaoSimulada(
        ParticipanteMao participante,
        string tipoAcao,
        string rodada,
        decimal valor,
        List<AcaoPoker> acoes,
        ref int ordem)
    {
        acoes.Add(new AcaoPoker
        {
            IdJogador_REF = participante.IdJogador_REF,
            Nome = participante.Nome,
            TipoAcao = tipoAcao,
            Rodada = rodada,
            Valor = valor,
            Ordem = ordem++,
            DataHora = DateTime.UtcNow
        });
    }

    private static List<Carta> CriarBaralho()
    {
        var valores = new[]
        {
            ("2", 2), ("3", 3), ("4", 4), ("5", 5), ("6", 6), ("7", 7),
            ("8", 8), ("9", 9), ("10", 10), ("J", 11), ("Q", 12), ("K", 13), ("A", 14)
        };
        var naipes = new[] { "Copas", "Espadas", "Ouros", "Paus" };

        return valores.SelectMany(valor => naipes.Select(naipe => new Carta
        {
            Valor = valor.Item1,
            Forca = valor.Item2,
            Naipe = naipe
        })).ToList();
    }

    private static void Embaralhar(List<Carta> baralho)
    {
        for (var i = baralho.Count - 1; i > 0; i--)
        {
            var j = Random.Shared.Next(i + 1);
            (baralho[i], baralho[j]) = (baralho[j], baralho[i]);
        }
    }

    private static Carta ComprarUma(List<Carta> baralho)
    {
        if (baralho.Count == 0)
        {
            throw new InvalidOperationException("O baralho não possui mais cartas disponíveis.");
        }

        var carta = baralho[^1];
        baralho.RemoveAt(baralho.Count - 1);
        return carta;
    }

    private static List<Carta> Comprar(List<Carta> baralho, int quantidade)
    {
        var cartas = new List<Carta>(quantidade);
        for (var i = 0; i < quantidade; i++)
        {
            cartas.Add(ComprarUma(baralho));
        }

        return cartas;
    }

    private static ResultadoAvaliacao AvaliarMelhorMao(
        IReadOnlyList<Carta> privadas,
        IReadOnlyList<Carta> comunitarias)
    {
        var cartas = privadas.Concat(comunitarias).ToList();
        ResultadoAvaliacao? melhor = null;

        for (var a = 0; a < cartas.Count - 4; a++)
            for (var b = a + 1; b < cartas.Count - 3; b++)
                for (var c = b + 1; c < cartas.Count - 2; c++)
                    for (var d = c + 1; d < cartas.Count - 1; d++)
                        for (var e = d + 1; e < cartas.Count; e++)
                        {
                            var avaliacao = AvaliarCinco([cartas[a], cartas[b], cartas[c], cartas[d], cartas[e]]);
                            if (melhor is null || avaliacao.Pontuacao > melhor.Value.Pontuacao)
                            {
                                melhor = avaliacao;
                            }
                        }

        return melhor ?? new ResultadoAvaliacao(0, "Carta alta");
    }

    private static ResultadoAvaliacao AvaliarCinco(IReadOnlyList<Carta> cartas)
    {
        var valores = cartas.Select(x => x.Forca).OrderByDescending(x => x).ToList();
        var grupos = valores.GroupBy(x => x)
            .Select(x => new { Valor = x.Key, Quantidade = x.Count() })
            .OrderByDescending(x => x.Quantidade)
            .ThenByDescending(x => x.Valor)
            .ToList();

        var flush = cartas.Select(x => x.Naipe).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 1;
        var maiorSequencia = ObterMaiorSequencia(valores);
        var straight = maiorSequencia > 0;

        if (flush && straight)
        {
            return CriarResultado(8, "Straight flush", maiorSequencia);
        }

        var quadra = grupos.FirstOrDefault(x => x.Quantidade == 4);
        if (quadra is not null)
        {
            var kicker = grupos.First(x => x.Quantidade == 1).Valor;
            return CriarResultado(7, "Quadra", quadra.Valor, kicker);
        }

        var trincas = grupos.Where(x => x.Quantidade == 3).ToList();
        var pares = grupos.Where(x => x.Quantidade >= 2).ToList();
        if (trincas.Count > 0 && pares.Any(x => x.Valor != trincas[0].Valor))
        {
            var par = pares.First(x => x.Valor != trincas[0].Valor);
            return CriarResultado(6, "Full house", trincas[0].Valor, par.Valor);
        }

        if (flush)
        {
            return CriarResultado(5, "Flush", valores.ToArray());
        }

        if (straight)
        {
            return CriarResultado(4, "Sequência", maiorSequencia);
        }

        if (trincas.Count > 0)
        {
            var kickers = grupos.Where(x => x.Valor != trincas[0].Valor)
                .Select(x => x.Valor)
                .OrderByDescending(x => x)
                .Take(2);
            return CriarResultado(3, "Trinca", new[] { trincas[0].Valor }.Concat(kickers).ToArray());
        }

        var paresExatos = grupos.Where(x => x.Quantidade == 2).OrderByDescending(x => x.Valor).ToList();
        if (paresExatos.Count >= 2)
        {
            var kicker = grupos.Where(x => x.Quantidade == 1).Max(x => x.Valor);
            return CriarResultado(2, "Dois pares", paresExatos[0].Valor, paresExatos[1].Valor, kicker);
        }

        if (paresExatos.Count == 1)
        {
            var kickers = grupos.Where(x => x.Quantidade == 1)
                .Select(x => x.Valor)
                .OrderByDescending(x => x)
                .Take(3);
            return CriarResultado(1, "Um par", new[] { paresExatos[0].Valor }.Concat(kickers).ToArray());
        }

        return CriarResultado(0, "Carta alta", valores.ToArray());
    }

    private static int ObterMaiorSequencia(IEnumerable<int> valores)
    {
        var distintos = valores.Distinct().OrderByDescending(x => x).ToList();
        if (distintos.Contains(14))
        {
            distintos.Add(1);
        }

        for (var i = 0; i <= distintos.Count - 5; i++)
        {
            if (distintos[i] - distintos[i + 4] == 4)
            {
                return distintos[i];
            }
        }

        return 0;
    }

    private static ResultadoAvaliacao CriarResultado(int categoria, string nome, params int[] desempates)
    {
        long pontuacao = categoria;
        for (var i = 0; i < 5; i++)
        {
            pontuacao *= 15;
            if (i < desempates.Length)
            {
                pontuacao += desempates[i];
            }
        }

        return new ResultadoAvaliacao(pontuacao, nome);
    }

    private readonly record struct ResultadoAvaliacao(long Pontuacao, string Classificacao);
}
