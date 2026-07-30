using Compartilhar.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Compartilhar.Services;
namespace Compartilhar.Controllers
{
    public class DoadoresController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IEmailSender _emailSender;

        public DoadoresController(AppDbContext context, IEmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        // GET: Login
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel input)
        {
            if (!ModelState.IsValid)
                return View(input);


            string email = input.Email.Trim().ToLowerInvariant();


            string perfil = string.Empty;
            string displayName = email;

            var doador = await _context.TabelaDoadores.FirstOrDefaultAsync(d => d.Email == email);
            if (doador != null && BCrypt.Net.BCrypt.Verify(input.Senha, doador.Senha))
            {
                perfil = "Doador";
                displayName = string.IsNullOrWhiteSpace(doador.NomeEstabelecimento) ? email : doador.NomeEstabelecimento;
            }
            else
            {
                var receptor = await _context.TabelaReceptores.FirstOrDefaultAsync(r => r.Email == email);
                if (receptor != null && BCrypt.Net.BCrypt.Verify(input.Senha, receptor.Senha))
                {
                    perfil = "Receptor";
                    displayName = string.IsNullOrWhiteSpace(receptor.Nome) ? email : receptor.Nome;
                }
            }

            if (string.IsNullOrEmpty(perfil))
            {
                ViewBag.Mensagem = "E-mail ou senha inválidos.";
                return View(input);
            }


            var claims = new List<Claim>
            {
               new Claim(ClaimTypes.NameIdentifier, email),
               new Claim(ClaimTypes.Name, displayName),
               new Claim("Perfil", perfil)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var props = new AuthenticationProperties
            {
                AllowRefresh = true,
                IsPersistent = input.LembrarMe,
                ExpiresUtc = DateTime.UtcNow.AddMinutes(30)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props);


            TempData["TipoAcao"] = "Logado";
            if (perfil == "Doador")
            {
                return RedirectToAction("Index", "Doadores");
            }
            else if (perfil == "Receptor")
            {
                return RedirectToAction("Index", "Receptores");
            }
            return RedirectToAction("Index", "PaginaTemporaria");
        }

        // GET: Doadores
        public async Task<IActionResult> Index()
        {
           
            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized();
            }

            //var doadorLogadoId = int.Parse(userIdClaim.Value);
            //var doadorLogadoId = 1;
            var doador = await _context.TabelaDoadores
                //.Include(d => d.Doacoes)
                .FirstOrDefaultAsync(d => d.Email == email);

            if (doador == null)
            {
                return NotFound();
            }


            var ultimasDoacoes = doador.Doacoes
                .Where(d => d.Status == Status.Agendada)
                //.OrderByDescending(d => d.Status == 0)
                .Take(3)
                .ToList();
            ViewBag.DoacoesAgendadas = ultimasDoacoes;

            ViewBag.Endereco = doador?.Endereco ?? "Endereço não encontrado";

            return View(doador);
        }

        // GET: Doadores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doador = await _context.TabelaDoadores
                .Include(d => d.Doacoes)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (doador == null)
            {
                return NotFound();
            }

            return View(doador);
        }


        // GET: Doadores/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Doadores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NomeEstabelecimento,TipoEstabelecimento,Email,CNPJ,Telefone,Endereco,Bairro,Cidade,Senha,Descricao,HorarioAbertura,HorarioFechamento")] Doador doador)
        {
            if (!ModelState.IsValid)
                return View(doador);


            doador.Email = doador.Email.Trim().ToLowerInvariant();
            doador.CNPJ = NormalizeCnpj(doador.CNPJ);
            if (!string.IsNullOrWhiteSpace(doador.Telefone))
                doador.Telefone = doador.Telefone.Trim();


            if (await _context.TabelaDoadores.AnyAsync(d => d.Email == doador.Email))
            {
                ModelState.AddModelError("Email", "Já existe uma conta com esse e-mail.");
                return View(doador);
            }
            if (await _context.TabelaDoadores.AnyAsync(d => d.CNPJ == doador.CNPJ))
            {
                ModelState.AddModelError("CNPJ", "Já existe um cadastro com esse CNPJ.");
                return View(doador);
            }


            doador.Senha = BCrypt.Net.BCrypt.HashPassword(doador.Senha);

            try
            {
                _context.TabelaDoadores.Add(doador);
                await _context.SaveChangesAsync();
                //desativado temporiariamente para evitar dependencia do Resend em desenvolvimento
                //await _emailSender.SendWelcomeEmailAsync(doador.Email, doador.NomeEstabelecimento);
            }
            catch (DbUpdateException)
            {

                ModelState.AddModelError(string.Empty, "Não foi possível concluir o cadastro. Verifique os dados e tente novamente.");
                return View(doador);
            }


            var claims = new List<Claim>
            {
               new Claim(ClaimTypes.NameIdentifier, doador.Email),
               new Claim(ClaimTypes.Name, doador.NomeEstabelecimento),
               new Claim("Perfil", "Doador")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
            {
                IsPersistent = false,
                ExpiresUtc = DateTime.UtcNow.AddMinutes(30)
            });

            TempData["TipoAcao"] = "Cadastrado";
            return RedirectToAction("Index", "PaginaTemporaria");
        }

        private static string NormalizeCnpj(string cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj)) return string.Empty;
            var chars = cnpj.Where(char.IsDigit).ToArray();
            return new string(chars);
        }

        // GET: Doadores/Edit/
        public async Task<IActionResult> Edit()
        {
            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Doadores");

            var doador = await _context.TabelaDoadores.FirstOrDefaultAsync(d => d.Email == email);
            if (doador == null)
                return NotFound();

            return View(doador);
        }

        [HttpPost, ActionName("Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPost()
        {
            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Doadores");

            var doador = await _context.TabelaDoadores
                .FirstOrDefaultAsync(d => d.Email == email);

            if (doador == null)
                return NotFound();
           
            ModelState.Remove("Email");
            ModelState.Remove("Senha");
            ModelState.Remove("CNPJ");
                        
            if (await TryUpdateModelAsync<Doador>(
                doador,
                "",
                d => d.NomeEstabelecimento,
                d => d.Telefone,
                d => d.Descricao,
                d => d.Endereco,
                d => d.Bairro,
                d => d.Cidade,
                d => d.HorarioAbertura,
                d => d.HorarioFechamento
            ))
            {
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Sucesso"] = "Dados atualizados com sucesso!";
                    return RedirectToAction(nameof(Edit));
                }
                catch
                {
                    TempData["Erro"] = "Ocorreu um erro ao tentar atualizar os dados.";
                }
            }

            return View(doador);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RedefinirSenha(string SenhaAtual, string NovaSenha, string RepetirSenha)
        {
            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Doadores");

            var doador = await _context.TabelaDoadores.FirstOrDefaultAsync(d => d.Email == email);
            if (doador == null)
                return NotFound();

            if (string.IsNullOrEmpty(SenhaAtual) || string.IsNullOrEmpty(NovaSenha) || string.IsNullOrEmpty(RepetirSenha))
            {
                TempData["ErroSenha"] = "Todos os campos de senha são obrigatórios.";
                return RedirectToAction(nameof(Edit));
            }

            if (NovaSenha != RepetirSenha)
            {
                TempData["ErroSenha"] = "A nova senha e a repetição não coincidem.";
                return RedirectToAction(nameof(Edit));
            }

            if (!BCrypt.Net.BCrypt.Verify(SenhaAtual, doador.Senha))
            {
                TempData["ErroSenha"] = "A senha atual digitada está incorreta.";
                return RedirectToAction(nameof(Edit));
            }

            doador.Senha = BCrypt.Net.BCrypt.HashPassword(NovaSenha);
            _context.Update(doador);
            await _context.SaveChangesAsync();

            TempData["SucessoSenha"] = "Senha atualizada com sucesso!";
            return RedirectToAction(nameof(Edit));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GerenciarConta(string acao)
        {
            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Doadores");

            var doador = await _context.TabelaDoadores.FirstOrDefaultAsync(d => d.Email == email);
            if (doador == null)
                return NotFound();

            if (acao == "excluir")
            {
                _context.TabelaDoadores.Remove(doador);
                await _context.SaveChangesAsync();

                await HttpContext.SignOutAsync();

                TempData["SucessoExclusao"] = "Sua conta foi excluída com sucesso!";

                return RedirectToAction("Index", "Landing");
            }

            return RedirectToAction(nameof(Edit));
        }


        private bool DoadorExists(int id)
        {
            return _context.TabelaDoadores.Any(e => e.Id == id);
        }



        public async Task<IActionResult> MinhasDoacoes(string filtro)
        {

            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized();
            }

            var doador = await _context.TabelaDoadores
                .Include(d => d.Doacoes)
                .ThenInclude(d => d.Categoria)
                .FirstOrDefaultAsync(d => d.Email == email);
            if (doador == null)
            { 
                return NotFound();
            }

            if (!string.IsNullOrEmpty(filtro) && filtro != "Todas")
            {
                doador.Doacoes = doador.Doacoes
                    .Where(d => d.Status.ToString().Equals(filtro, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

           
            ViewBag.Filtro = filtro ?? "Todas";

            return View(doador);
        }


        public async Task<IActionResult> MinhasMetricas()
        {

            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized();
            }

            var doador = await _context.TabelaDoadores
                .Include(d => d.Doacoes)
                .FirstOrDefaultAsync(d => d.Email == email);
            if (doador == null)
            {
                return NotFound();
            }

            var doacoes = doador.Doacoes.ToList();
            var categoriaIds = doacoes
                .GroupBy(d => d.CategoriaId)
                .Select(g => g.Key)
                .ToList();
            var categoriaNomesDict = await _context.TabelaCategorias
                .Where(c => categoriaIds.Contains(c.CategoriaId))
                .ToDictionaryAsync(c => c.CategoriaId, c => c.Nome);

            var viewModel = new MetricasDoadorViewModel
            {
                Doador = doador,
                TotalDoacoes = doacoes.Count(),
                TotalAtivas = doacoes.Count(d => d.Status == Status.Ativa),
                TotalAgendada = doacoes.Count(d => d.Status == Status.Agendada),
                TotalExpirada = doacoes.Count(d => d.Status == Status.Expirada),
                TotalRetirada = doacoes.Count(d => d.Status == Status.Retirada),
                TotalCancelada = doacoes.Count(d => d.Status == Status.Cancelada),
                TaxaSucesso = doacoes.Count() > 0 ? (decimal)doacoes.Count(d => d.Status == Status.Retirada) / doacoes.Count() * 100 : 0,
                TotalDePessoas = doacoes
                    .Where(d => d.ReceptorId.HasValue)
                    .Select(d => d.ReceptorId!.Value)
                    .Distinct()
                    .Count(),

                DoacoesPorCategoria = doacoes
                    .GroupBy(d => d.CategoriaId)
                    .Select(g => new { CategoriaId = g.Key, Total = g.Count() })  
                    .OrderByDescending(x => x.Total)
                    .ToDictionary(x => x.CategoriaId, x => x.Total),
                
                CategoriaNomes = categoriaNomesDict,

                DoacoesPorMes = doacoes
                    .Where(d => d.DataCriacao >= DateTime.Now.AddMonths(-12))
                    .GroupBy(d => d.DataCriacao.ToString("MMMM yyyy", new CultureInfo("pt-BR")))
                    .OrderBy(g => g.Key)
                    .ToDictionary(g => g.Key, g => g.Count())
            };

            return View(viewModel);
        }
    }
}
