using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

public class AdminController : Controller
{
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(string usuario, string contrasena)
    {
        if (usuario == "admin" && contrasena == "1234")
        {
            TempData["SuccessMessage"] = "Bienvenido al panel administrativo.";
            return RedirectToAction(nameof(Dashboard));
        }

        ViewBag.Error = "Usuario o contraseña incorrectos.";
        return View();
    }

    public IActionResult Dashboard()
    {
        return View();
    }
}