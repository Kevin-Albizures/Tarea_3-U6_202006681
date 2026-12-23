using Microsoft.AspNetCore.Mvc;

namespace PideYa.Controllers;

public sealed class ErrorController : Controller
{
    [Route("/Error")]
    public IActionResult Index()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View("Error", new Models.ErrorViewModel());
    }
}
