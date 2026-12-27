using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MiniPideYa.Application.Services;
using MiniPideYa.Web.Models;

namespace MiniPideYa.Web.Controllers;

public class HomeController : Controller
{
    private readonly IPedidoService _pedidoService;

    public HomeController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var catalogo = await _pedidoService.ObtenerCatalogoAsync(ct);
        ViewBag.TotalProductos = catalogo.Count;
        ViewBag.TotalCategorias = catalogo.Select(p => p.Categoria).Distinct().Count();
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
