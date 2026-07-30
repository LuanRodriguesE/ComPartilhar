using Compartilhar.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Compartilhar.Services;
using System.Security.Cryptography;
using System.Text;

namespace Compartilhar.Controllers
{
    public class ReceptoresController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IEmailSender _emailSender;

        public ReceptoresController(AppDbContext context, IEmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        private static string GenerateRandomPassword(int length = 10)
    {
        const string validChars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz123456789!@$?";
        var bytes = new byte[length];
        RandomNumberGenerator.Fill(bytes);

        var sb = new StringBuilder(length);

        foreach (var b in bytes)
        {
            sb.Append(validChars[b % validChars.Length]);
        }

        return sb.ToString();
    }

        [HttpGet]
[AllowAnonymous]
public IActionResult ForgotPassword()
{
    return View();
}


        [HttpPost]
[AllowAnonymous]
[ValidateAntiForgeryToken]
public async Task<IActionResult> ForgotPassword(string email)
{
    if (string.IsNullOrWhiteSpace(email))
    {
        ModelState.AddModelError(string.Empty, "Informe o e-mail.");
        return View();
    }

    email = email.Trim().ToLowerInvariant();

    var receptor = await _context.TabelaReceptores
        .FirstOrDefaultAsync(r => r.Email == email);

    if (receptor == null)
    {
        
        TempData["Mensagem"] = "Se o e-mail estiver cadastrado, você receberá uma nova senha.";
        return RedirectToAction("ForgotPasswordConfirmation");
    }

    
    var newPassword = GenerateRandomPassword();

    
    receptor.Senha = BCrypt.Net.BCrypt.HashPassword(newPassword);

    await _context.SaveChangesAsync();

    
    await _emailSender.SendPasswordResetEmailAsync(receptor.Email, receptor.Nome, newPassword);

    TempData["Mensagem"] = "Se o e-mail estiver cadastrado, você receberá uma nova senha.";
    return RedirectToAction("ForgotPasswordConfirmation");
}

[HttpGet]
[AllowAnonymous]
public IActionResult ForgotPasswordConfirmation()
{
    return View();
}

        // GET: Receptores
        public async Task<IActionResult> Index()
        {
            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var doadores = await _context.TabelaDoadores.ToListAsync();
            ViewBag.Doadores = doadores;

            if (!string.IsNullOrEmpty(email))
            {
                var receptor = await _context.TabelaReceptores
                    .FirstOrDefaultAsync(r => r.Email == email);

                ViewBag.Endereco = receptor?.Endereco ?? "Endereço não encontrado";
            }
            else
            {
                ViewBag.Endereco = "Usuário não autenticado";
            }

            return View();
        }

        public async Task<IActionResult> Carrinho()
        {
            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var receptor = await _context.TabelaReceptores
                .FirstOrDefaultAsync(r => r.Email == email);

            if (receptor == null)
                return RedirectToAction("Login");

            var doacoes = await _context.TabelaDoacoes
                .Include(d => d.Doador)
                .Include(d => d.Categoria)
                .Where(d => d.ReceptorId == receptor.Id &&
                            (d.Status == Status.Agendada || d.Status == Status.Retirada))
                .ToListAsync();

            return View(doacoes);
        }

        [HttpGet]
        public async Task<IActionResult> CodigoRetirada(int id)
        {
            var doacao = await _context.TabelaDoacoes.FindAsync(id);

            if (doacao == null)
                return NotFound();

            if (string.IsNullOrEmpty(doacao.CodigoRetirada))
            {
                doacao.CodigoRetirada = CodigoHelper.GerarCodigoDigitos();
                await _context.SaveChangesAsync();
            }

            return Json(new { codigo = doacao.CodigoRetirada });
        }

        // GET: Receptores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var receptor = await _context.TabelaReceptores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (receptor == null)
            {
                return NotFound();
            }

            return View(receptor);
        }

        // GET: CadastroReceptores/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: CadastroReceptores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nome,Email,Telefone,Endereco,Bairro,Cidade,Senha")] Receptor receptor)
        {
            if (!ModelState.IsValid)
                return View(receptor);

            receptor.Email = receptor.Email.Trim().ToLowerInvariant();

            if (await _context.TabelaReceptores.AnyAsync(d => d.Email == receptor.Email))
            {
                ModelState.AddModelError("Email", "Já existe uma conta com esse e-mail.");
                return View(receptor);
            }

            if (!string.IsNullOrWhiteSpace(receptor.Telefone))
                receptor.Telefone = receptor.Telefone.Trim();

            receptor.Senha = BCrypt.Net.BCrypt.HashPassword(receptor.Senha);

            try
            {
                _context.TabelaReceptores.Add(receptor);
                await _context.SaveChangesAsync();
                //desativado temporiariamente para evitar envio de email em ambiente de teste
                //await _emailSender.SendWelcomeEmailAsync(receptor.Email, receptor.Nome);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Não foi possível concluir o cadastro. Verifique os dados e tente novamente.");
                return View(receptor);
            }


            var claims = new List<Claim>
        {
           new Claim(ClaimTypes.NameIdentifier, receptor.Email),
           new Claim(ClaimTypes.Name, receptor.Nome),
           new Claim("Perfil", "Receptor")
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

        // GET: Receptores/Edit/
        public async Task<IActionResult> Edit()
        {
            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Receptores");

            var receptor = await _context.TabelaReceptores.FirstOrDefaultAsync(r => r.Email == email);
            if (receptor == null)
                return NotFound();

            return View(receptor);
        }

        // POST: Receptores/Edit/
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.

        [HttpPost, ActionName("Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPost()
        {
            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Receptores");

            var receptor = await _context.TabelaReceptores.FirstOrDefaultAsync(r => r.Email == email);

            if (receptor == null)
                return NotFound();

            ModelState.Remove("Email");
            ModelState.Remove("Senha");      

            if (await TryUpdateModelAsync<Receptor>(
                receptor,
                "",
                r => r.Nome,
                r => r.Telefone,
                r => r.Endereco,
                r => r.Bairro,
                r => r.Cidade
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

            return View(receptor);       
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RedefinirSenha(string SenhaAtual, string NovaSenha, string RepetirSenha)
        {
            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Receptores");

            var receptor = await _context.TabelaReceptores.FirstOrDefaultAsync(r => r.Email == email);
            if (receptor == null)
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

            if (!BCrypt.Net.BCrypt.Verify(SenhaAtual, receptor.Senha))
            {
                TempData["ErroSenha"] = "A senha atual digitada está incorreta.";
                return RedirectToAction(nameof(Edit));
            }

            receptor.Senha = BCrypt.Net.BCrypt.HashPassword(NovaSenha);
            _context.Update(receptor);
            await _context.SaveChangesAsync();

            TempData["SucessoSenha"] = "Senha atualizada com sucesso!";
            return RedirectToAction(nameof(Edit));
        }

        // POST: Receptores/GerenciarConta (para exclusão)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GerenciarConta(string acao)
        {
            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Receptores");

            var receptor = await _context.TabelaReceptores.FirstOrDefaultAsync(r => r.Email == email);
            if (receptor == null)
                return NotFound();

            if (acao == "excluir")
            {
                _context.TabelaReceptores.Remove(receptor);
                await _context.SaveChangesAsync();

            
                await HttpContext.SignOutAsync();

                TempData["SucessoExclusao"] = "Sua conta de Receptor foi excluída com sucesso!";

                
                return RedirectToAction("Index", "Landing");
            }

            return RedirectToAction(nameof(Edit));
        }


        private bool ReceptorExists(int id)
        {
            return _context.TabelaReceptores.Any(e => e.Id == id);
        }
    }
}
