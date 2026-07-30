using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Compartilhar.Controllers
{
    [Authorize]
    public class PaginaTemporariaController : Controller
    {
        public IActionResult Index()
        {
            var nome = User.Identity?.Name ?? "Usuário";
            var perfil = User.FindFirst("Perfil")?.Value ?? "Desconhecido";
            var tipoAcao = TempData["TipoAcao"] as string ?? "Logado";

            ViewBag.Nome = nome;
            ViewBag.Perfil = perfil;
            ViewBag.TipoAcao = tipoAcao;

            return View();
        }
    }
}
