using Microsoft.AspNetCore.Mvc;
using PokerNoSql.Web.Data;
using PokerNoSql.Web.Models;

namespace PokerNoSql.Web.Controllers;

public sealed class MesasController : Controller
{
    private readonly PokerRepository _repository;

    public MesasController(PokerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index() => View(await _repository.ListarMesasAsync());

    public IActionResult Criar() => View(new Mesa());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(Mesa mesa)
    {
        ValidarMesa(mesa);
        if (!ModelState.IsValid)
        {
            return View(mesa);
        }

        mesa.Id = Guid.NewGuid().ToString("N");
        mesa.DataCriacao = DateTime.UtcNow;
        mesa.JogadoresSentados = new List<JogadorSentado>();

        await _repository.CriarMesaAsync(mesa);
        TempData["Sucesso"] = "Mesa criada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(string id)
    {
        var mesa = await _repository.ObterMesaAsync(id);
        return mesa is null ? NotFound() : View(mesa);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(string id, Mesa formulario)
    {
        var mesa = await _repository.ObterMesaAsync(id);
        if (mesa is null)
        {
            return NotFound();
        }

        ValidarMesa(formulario);
        if (!ModelState.IsValid)
        {
            formulario.Id = id;
            formulario.DataCriacao = mesa.DataCriacao;
            formulario.JogadoresSentados = mesa.JogadoresSentados;
            return View(formulario);
        }

        mesa.Nome = formulario.Nome.Trim();
        mesa.Tipo = formulario.Tipo;
        mesa.Status = formulario.Status;
        mesa.SmallBlind = formulario.SmallBlind;
        mesa.BigBlind = formulario.BigBlind;
        mesa.LimiteJogadores = formulario.LimiteJogadores;

        await _repository.AtualizarMesaAsync(mesa);
        TempData["Sucesso"] = "Mesa atualizada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Excluir(string id)
    {
        var mesa = await _repository.ObterMesaAsync(id);
        return mesa is null ? NotFound() : View(mesa);
    }

    [HttpPost, ActionName("Excluir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusao(string id)
    {
        await _repository.ExcluirMesaAsync(id);
        TempData["Sucesso"] = "Mesa excluída. As mãos anteriores continuam no histórico.";
        return RedirectToAction(nameof(Index));
    }

    private void ValidarMesa(Mesa mesa)
    {
        if (mesa.BigBlind <= mesa.SmallBlind)
        {
            ModelState.AddModelError(nameof(mesa.BigBlind), "O big blind deve ser maior que o small blind.");
        }

        if (mesa.Tipo is not ("cash" or "torneio"))
        {
            ModelState.AddModelError(nameof(mesa.Tipo), "Selecione um tipo válido.");
        }

        if (mesa.Status is not ("ativa" or "inativa"))
        {
            ModelState.AddModelError(nameof(mesa.Status), "Selecione um status válido.");
        }
    }
}
