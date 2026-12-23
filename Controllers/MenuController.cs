using Microsoft.AspNetCore.Mvc;
using PideYa.Models;

namespace PideYa.Controllers;

public sealed class MenuController(CatalogoProductos catalogo) : Controller
{
    [HttpGet]
    public IActionResult Index() => View(catalogo.Listar(soloActivos: true));
}
