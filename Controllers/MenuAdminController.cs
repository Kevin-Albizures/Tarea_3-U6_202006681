using Microsoft.AspNetCore.Mvc;
using PideYa.Models;

namespace PideYa.Controllers;

public sealed class MenuAdminController(CatalogoProductos catalogo) : Controller
{
    [HttpGet]
    public IActionResult Index() => View(catalogo.Listar());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id)
    {
        if (!catalogo.CambiarEstado(id))
            return NotFound();

        return RedirectToAction(nameof(Index));
    }
}
