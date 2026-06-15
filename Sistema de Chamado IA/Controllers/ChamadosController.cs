using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaChamadoIA.Data;
using SistemaChamadoIA.Models.Entities;
using SistemaChamadoIA.Models.Enums;

namespace SistemaChamadoIA.Controllers
{
    public class ChamadosController : Controller
    {
        private readonly AppDbContext _context;

        public ChamadosController(AppDbContext context)
        {
            _context = context;
        }

        #region Index
        public async Task<IActionResult> Index()
        {
            var chamados = await _context.Chamados
                .Include(c => c.Departamento)
                .Include(c => c.Solicitante)
                .Include(c => c.Atendente)
                .OrderByDescending(c => c.CriadoEm)
                .ToListAsync();

            return View(chamados);
        }
        #endregion

        #region Create
        public async Task<IActionResult> Create()
        {
            await CarregarCombosAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Chamado chamado)
        {
            if (!ModelState.IsValid)
            {
                await CarregarCombosAsync();
                return View(chamado);
            }

            // Regras de negócio — campos preenchidos automaticamente na abertura
            chamado.Status = StatusChamado.Aberto;
            chamado.Origem = OrigemChamado.Portal;
            chamado.EmailOrigem = null;
            chamado.Prioridade = PrioridadeChamado.Baixa;
            chamado.CriadoEm = DateTime.Now;
            chamado.AtualizadoEm = DateTime.Now;
            chamado.ResolvidoEm = null;

            _context.Chamados.Add(chamado);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Chamado aberto com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var chamado = await _context.Chamados
                .Include(c => c.Departamento)
                .Include(c => c.Solicitante)
                .Include(c => c.Atendente)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (chamado == null) return NotFound();

            return View(chamado);
        }
        #endregion

        #region Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var chamado = await _context.Chamados.FindAsync(id);
            if (chamado == null) return NotFound();

            await CarregarCombosAsync();
            return View(chamado);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Chamado chamado)
        {
            if (id != chamado.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await CarregarCombosAsync();
                return View(chamado);
            }

            // Busca o registro original para preservar campos internos
            var original = await _context.Chamados
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (original == null) return NotFound();

            // Preserva campos internos que não podem ser alterados pelo usuário
            chamado.Origem = original.Origem;
            chamado.EmailOrigem = original.EmailOrigem;
            chamado.CriadoEm = original.CriadoEm;
            chamado.AtualizadoEm = DateTime.Now;

            // Regra de negócio — controle do ResolvidoEm
            if (chamado.Status == StatusChamado.Resolvido && original.ResolvidoEm == null)
            {
                // Marca a data de resolução quando o status for alterado para Resolvido
                chamado.ResolvidoEm = DateTime.Now;
            }
            else if (chamado.Status != StatusChamado.Resolvido)
            {
                // Limpa a data de resolução se o status voltar para outro estado
                chamado.ResolvidoEm = null;
            }
            else
            {
                // Mantém a data original se já estava resolvido
                chamado.ResolvidoEm = original.ResolvidoEm;
            }

            _context.Update(chamado);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Chamado atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var chamado = await _context.Chamados
                .Include(c => c.Departamento)
                .Include(c => c.Solicitante)
                .Include(c => c.Atendente)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (chamado == null) return NotFound();

            return View(chamado);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chamado = await _context.Chamados.FindAsync(id);
            if (chamado == null) return NotFound();

            _context.Chamados.Remove(chamado);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Chamado excluído com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Helpers
        private async Task CarregarCombosAsync()
        {
            ViewBag.Departamentos = new SelectList(
                await _context.Departamentos
                    .AsNoTracking()
                    .OrderBy(d => d.Nome)
                    .ToListAsync(),
                "Id",
                "Nome"
            );

            ViewBag.Usuarios = new SelectList(
                await _context.Usuarios
                    .AsNoTracking()
                    .OrderBy(u => u.Nome)
                    .ToListAsync(),
                "Id",
                "Nome"
            );
        }
        #endregion
    }
}