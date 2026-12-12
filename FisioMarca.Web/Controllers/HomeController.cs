using Microsoft.AspNetCore.Mvc;

namespace FisioMarca.Web.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var token = HttpContext.Session.GetString("AccessToken");

        if (string.IsNullOrWhiteSpace(token))
        {
            return RedirectToAction("Login", "Account");
        }

        ViewBag.UserName =
            HttpContext.Session.GetString("UserName");

        ViewBag.UserEmail =
            HttpContext.Session.GetString("UserEmail");

        ViewBag.UserRole =
            HttpContext.Session.GetString("UserRole");

        ViewBag.MustChangePassword =
            HttpContext.Session.GetString("MustChangePassword") == "True";

        return View();
    }
}