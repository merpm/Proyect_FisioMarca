using Microsoft.AspNetCore.Mvc;

namespace FisioMarca.Web.Controllers;

public sealed class PhysiotherapistController : BaseController
{
    public PhysiotherapistController(
        IHttpClientFactory httpClientFactory)
        : base(httpClientFactory)
    {
    }

    [HttpGet]
    public IActionResult Index()
    {
        var authorization = RequireRole("PHYSIOTHERAPIST");

        if (authorization != null)
            return authorization;

        ViewBag.UserName =
            HttpContext.Session.GetString("UserName");

        return View();
    }
}