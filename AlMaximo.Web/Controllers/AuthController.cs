using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using AlMaximo.Web.Repositories;
using AlMaximo.Web.Models.ViewModels;

namespace AlMaximo.Web.Controllers;

public class AuthController : Controller
{
    private readonly UsuarioRepository _usuarioRepository;

    public AuthController(UsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Producto");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel modelo)
    {
        if (!ModelState.IsValid)
            return View(modelo);

        var usuario = _usuarioRepository.ObtenerPorEmail(modelo.s_Email);

        if (usuario == null)
        {
            ModelState.AddModelError("", "Credenciales incorrectas.");
            return View(modelo);
        }

        // Verificar password con manejo de excepción
        bool passwordValido = false;
        try
        {
            passwordValido = BCrypt.Net.BCrypt.Verify(modelo.s_Password, usuario.s_Password);
        }
        catch
        {
            passwordValido = false;
        }

        if (!passwordValido)
        {
            ModelState.AddModelError("", "Credenciales incorrectas.");
            return View(modelo);
        }

        if (!usuario.b_Activo)
        {
            ModelState.AddModelError("", "Usuario inactivo. Contacta al administrador.");
            return View(modelo);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.PK_iUsuario.ToString()),
            new Claim(ClaimTypes.Name, usuario.s_Nombre),
            new Claim(ClaimTypes.Email, usuario.s_Email)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return RedirectToAction("Index", "Producto");
    }

    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}