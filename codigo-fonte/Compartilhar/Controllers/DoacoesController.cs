using Compartilhar.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Compartilhar.Controllers
{
    public class DoacoesController : Controller
    {
        private readonly AppDbContext _context;

        public DoacoesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Doacoes
        public async Task<IActionResult> Index()
        {
            int doadorLogadoId = 2; // Exemplo de ID fixo para testes
            var doacoes = await _context.TabelaDoacoes
                .Include(d => d.Categoria)
                .Where(d => d.DoadorId == doadorLogadoId)
                .OrderByDescending(d => d.DataCriacao)
                .ToListAsync();

            return View(doacoes);
        }

        // GET: Doacoes/Create
        public IActionResult Create()
        {
            int doadorLogadoId = 2; // Valor fixo de teste

            var novaDoacao = new Doacao
            {
                DoadorId = doadorLogadoId
            };

            ViewBag.Categorias = new SelectList(_context.TabelaCategorias, "CategoriaId", "Nome");
            ViewBag.TiposCategorias = _context.TabelaCategorias.ToDictionary(c => c.CategoriaId, c => (int)c.Tipo);
            var tipos = new[] { "Padaria", "Mercado", "Restaurante", "Roupas" };
            ViewBag.TipoEstabelecimento = new SelectList(tipos, novaDoacao.TipoEstabelecimento);

            return View(novaDoacao);
        }


        // POST: Doacoes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doacao doacao, IFormFile? ImagemUpload)
        {
            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doador = await _context.TabelaDoadores.FirstOrDefaultAsync(d => d.Email == email);
            if (doador == null) return Unauthorized();

            if (!ModelState.IsValid)
            {
                ViewBag.Categorias = new SelectList(_context.TabelaCategorias, "CategoriaId", "Nome", doacao.CategoriaId);
                ViewBag.TiposCategorias = _context.TabelaCategorias.ToDictionary(c => c.CategoriaId, c => (int)c.Tipo);
                return View(doacao);
            }

            doacao.DoadorId = doador.Id;
            doacao.DataCriacao = DateTime.Now;
            doacao.Status = Status.Ativa;

            var categoriaSelecionada = await _context.TabelaCategorias.FirstOrDefaultAsync(c => c.CategoriaId == doacao.CategoriaId);

            if (categoriaSelecionada != null)
            {
                if (categoriaSelecionada.Tipo == TipoCategoria.Roupa)
                {
                    doacao.UnidadeMedida = null;
                    doacao.Validade = null;
                }
                else if (categoriaSelecionada.Tipo == TipoCategoria.Alimento)
                {
                    doacao.Tamanho = null;
                    doacao.Genero = null;
                    doacao.FaixaEtaria = null;
                }
                else
                {
                    doacao.Tamanho = null;
                    doacao.Genero = null;
                    doacao.FaixaEtaria = null;
                    doacao.UnidadeMedida = null;
                    doacao.Validade = null;
                }
            }


            // Salvar imagem no banco
            if (ImagemUpload != null && ImagemUpload.Length > 0)
            {
                using var ms = new MemoryStream();
                await ImagemUpload.CopyToAsync(ms);
                doacao.ImagemDados = ms.ToArray();
                doacao.ImagemTipo = ImagemUpload.ContentType;
            }

            _context.Add(doacao);
            await _context.SaveChangesAsync();
            return RedirectToAction("MinhasDoacoes", "Doadores");
        }



        //Filtro de Categorias
        public async Task<IActionResult> Filtrar(int? categoriaId, TipoEstabelecimento? tipo)
        {
            var query = _context.TabelaDoacoes
                .Include(d => d.Doador)
                .Include(d => d.Categoria)
                .AsQueryable();

            // 🔹 Filtro por categoria (se passado)
            if (categoriaId.HasValue)
                query = query.Where(d => d.CategoriaId == categoriaId.Value);

            // 🔹 Filtro por tipo de estabelecimento (novo)
            if (tipo.HasValue)
                query = query.Where(d => d.TipoEstabelecimento == tipo.Value);

            // 🔹 Apenas doações ativas
            var doacoes = await query
                .Where(d => d.Status == Status.Ativa)
                .ToListAsync();

            // 🔹 Envia dados adicionais para a view
            ViewBag.CategoriaSelecionada = categoriaId;
            ViewBag.TabelaCategorias = await _context.TabelaCategorias.ToListAsync();

            return View(doacoes);
        }

        public async Task<IActionResult> Solicitar(int id)
        {
            var email = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var receptor = await _context.TabelaReceptores
                .FirstOrDefaultAsync(r => r.Email == email);

            if (receptor == null)
                return Unauthorized();

            var doacao = await _context.TabelaDoacoes
                .Include(d => d.Doador)
                .FirstOrDefaultAsync(d => d.DoacaoId == id);

            if (doacao == null)
                return NotFound();

            // Já foi solicitada por outro receptor?
            if (doacao.Status != Status.Ativa)
            {
                TempData["Erro"] = "Esta doação já foi solicitada.";
                return RedirectToAction("Index", "Receptores");
            }

            // --- AQUI OCORRE A TRANSIÇÃO ---
            doacao.Status = Status.Agendada;
            doacao.ReceptorId = receptor.Id;

            _context.Update(doacao);
            await _context.SaveChangesAsync();

            // Após agendar → Vai para o carrinho do receptor
            return RedirectToAction("Carrinho", "Receptores");
        }




        // GET: Doacoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var doacao = await _context.TabelaDoacoes
                .Include(d => d.Categoria)
                .Include(d => d.Doador)
                .FirstOrDefaultAsync(m => m.DoacaoId == id);

            if (doacao == null)
                return NotFound();

            return View(doacao);
        }

        // GET: Doacoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var doacao = await _context.TabelaDoacoes
                .Include(d => d.Categoria)
                .FirstOrDefaultAsync(m => m.DoacaoId == id);

            if (doacao == null)
                return NotFound();

            return View(doacao);
        }

        // POST: Doacoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doacao = await _context.TabelaDoacoes.FindAsync(id);
            if (doacao != null)
            {
                _context.TabelaDoacoes.Remove(doacao);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DoacaoExists(int id)
        {
            return _context.TabelaDoacoes.Any(e => e.DoacaoId == id);
        }


        [HttpPost]
        public async Task<IActionResult> CancelarStatus(int id)
        {
            var doacao = await _context.TabelaDoacoes.FindAsync(id);
            if (doacao == null) return NotFound();
            doacao.Status = Status.Cancelada;
            await _context.SaveChangesAsync();
            TempData["Mensagem"] = "Doação cancelada com sucesso!";
            return RedirectToAction("MinhasDoacoes", "Doadores", new { filtro = "Todas" });

        }

        [HttpPost]
        public async Task<IActionResult> FinalizarDoacao(int id, string codigo)
        {
            var doacao = await _context.TabelaDoacoes.FindAsync(id);

            if (doacao == null)
                return NotFound();

            // Se não tiver código gerado → não pode finalizar
            if (string.IsNullOrEmpty(doacao.CodigoRetirada))
            {
                TempData["ErroFinalizar"] = "Esta doação ainda não possui código de retirada.";
                return RedirectToAction("MinhasDoacoes", "Doadores");
            }

            // Código incorreto
            if (doacao.CodigoRetirada != codigo)
            {
                TempData["ErroFinalizar"] = "O código informado está incorreto.";
                return RedirectToAction("MinhasDoacoes", "Doadores");
            }

            // Código correto → finaliza
            doacao.Status = Status.Retirada;

            await _context.SaveChangesAsync();

            TempData["SucessoFinalizar"] = "Doação finalizada com sucesso!";
            return RedirectToAction("MinhasDoacoes", "Doadores");
        }

    }
}
