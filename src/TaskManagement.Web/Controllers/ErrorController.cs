using Microsoft.AspNetCore.Mvc;

namespace TaskManagement.Web.Controllers;

[IgnoreAntiforgeryToken]
public sealed class ErrorController : Controller
{
    [Route("/error/{code:int}")]
    public IActionResult Index(int code) => View("Error", code);
}
