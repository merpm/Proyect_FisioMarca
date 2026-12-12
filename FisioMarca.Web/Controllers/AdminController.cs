using Microsoft.AspNetCore.Mvc;

namespace FisioMarca.Web.Controllers;

public sealed class AdminController : BaseController
{
    public AdminController(
        IHttpClientFactory httpClientFactory)
        : base(httpClientFactory)
    {
    }

    [HttpGet]
    public IActionResult Index()
    {
        var authorization = RequireRole("ADMIN");

        if (authorization != null)
            return authorization;

        ViewBag.UserName =
            HttpContext.Session.GetString("UserName");

        return View();
    }
}