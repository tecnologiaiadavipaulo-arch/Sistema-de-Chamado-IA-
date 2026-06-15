using Microsoft.AspNetCore.Mvc;
using SistemaChamadoIA.Models.Entities;
using SistemaChamadoIA.Services;

namespace SistemaChamadoIA.Controllers
{
    public class DepartamentosController : Controller
    {
        private readonly IDepartamentoService _departamentoService;

        public DepartamentosController(IDepartamentoService departamentoService)
        {
            _departamentoService = departamentoService;
        }

        // GET: /Departamentos
        public async Task<IActionResult> Index()
        {
            var departamentos = await _departamentoService.ObterTodosAsync();
            return View(departamentos);
        }

        // GET: /Departamentos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var departamento = await _departamentoService.ObterPorIdAsync(id.Value);
            if (departamento == null)
                return NotFound();

            return View(departamento);
        }

        // GET: /Departamentos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Departamentos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Departamento departamento)
        {
            if (!ModelState.IsValid)
                return View(departamento);

            await _departamentoService.CriarAsync(departamento);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Departamentos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var departamento = await _departamentoService.ObterPorIdAsync(id.Value);
            if (departamento == null)
                return NotFound();

            return View(departamento);
        }

        // POST: /Departamentos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Departamento departamento)
        {
            if (id != departamento.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(departamento);

            await _departamentoService.AtualizarAsync(departamento);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Departamentos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var departamento = await _departamentoService.ObterPorIdAsync(id.Value);
            if (departamento == null)
                return NotFound();

            return View(departamento);
        }

        // POST: /Departamentos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _departamentoService.RemoverAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}