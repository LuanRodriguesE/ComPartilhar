using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Compartilhar.Models;

namespace Compartilhar.Controllers
{
    public class AvaliacoesController(AppDbContext context) : Controller
    {
        private readonly AppDbContext _context = context;

        // GET: Avaliacoes
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.TabelaAvaliacoes.Include(a => a.Doador).Include(a => a.Receptor);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Avaliacoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var avaliacao = await _context.TabelaAvaliacoes
                .Include(a => a.Doador)
                .Include(a => a.Receptor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (avaliacao == null)
            {
                return NotFound();
            }

            return View(avaliacao);
        }

        // GET: Avaliacoes/Create
        public IActionResult Create(int doadorId, int receptorId)
        {
            Avaliacao model = new()
            {
                DoadorId = doadorId,
                ReceptorId = receptorId,
                Doador = new Doador(), // Inicialização obrigatória
                Receptor = new Receptor(), // Inicialização obrigatória
                Comentario = string.Empty, // Inicialização obrigatória
                Titulo = string.Empty, // Inicialização obrigatória
                DataAvaliacao = DateTime.Now // Opcional, mas pode ser útil
            };

            return View(model);
        }


        // POST: Avaliacoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Avaliacao avaliacao)
        {
            if (ModelState.IsValid)
            {
                _context.Add(avaliacao);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(avaliacao);
        }

        // GET: Avaliacoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var avaliacao = await _context.TabelaAvaliacoes.FindAsync(id);
            if (avaliacao == null)
            {
                return NotFound();
            }
            ViewData["DoadorId"] = new SelectList(_context.TabelaDoadores, "Id", "CNPJ", avaliacao.DoadorId);
            ViewData["ReceptorId"] = new SelectList(_context.TabelaReceptores, "Id", "Bairro", avaliacao.ReceptorId);
            return View(avaliacao);
        }

        // POST: Avaliacoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DoadorId,ReceptorId,Nota,Comentario,Titulo,DataAvaliacao")] Avaliacao avaliacao)
        {
            if (id != avaliacao.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(avaliacao);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AvaliacaoExists(avaliacao.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["DoadorId"] = new SelectList(_context.TabelaDoadores, "Id", "CNPJ", avaliacao.DoadorId);
            ViewData["ReceptorId"] = new SelectList(_context.TabelaReceptores, "Id", "Bairro", avaliacao.ReceptorId);
            return View(avaliacao);
        }

        // GET: Avaliacoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var avaliacao = await _context.TabelaAvaliacoes
                .Include(a => a.Doador)
                .Include(a => a.Receptor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (avaliacao == null)
            {
                return NotFound();
            }

            return View(avaliacao);
        }

        // POST: Avaliacoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var avaliacao = await _context.TabelaAvaliacoes.FindAsync(id);
            if (avaliacao != null)
            {
                _context.TabelaAvaliacoes.Remove(avaliacao);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AvaliacaoExists(int id)
        {
            return _context.TabelaAvaliacoes.Any(e => e.Id == id);
        }
    }
}
