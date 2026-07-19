using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PokerNoSql.Web.Data;
using PokerNoSql.Web.Models;

namespace PokerNoSql.Web.Controllers;

public sealed class HomeController : Controller
{
    private readonly PokerRepository _repository;
    private readonly ILogger<HomeController> _logger;

    public HomeController(PokerRepository repository, ILogger<HomeController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _repository.ObterDashboardAsync());
    }

    public IActionResult Sobre()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PrepararDemo()
    {
        await _repository.PrepararDadosDemonstracaoAsync();
        TempData["Sucesso"] = "Dados de demonstração preparados com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
