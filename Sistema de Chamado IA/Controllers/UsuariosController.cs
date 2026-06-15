using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaChamadoIA.Data;
using SistemaChamadoIA.Models.Entities;
using SistemaChamadoIA.Models.Enums;
using SistemaChamadoIA.Services;

namespace SistemaChamadoIA.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly AppDbContext _context; // apenas para carregar Departamentos por enquanto

        public UsuariosController(IUsuarioService usuarioService, AppDbContext context)
        {
            _usuarioService = usuarioService;
            _context = context;
        }

        // GET: /Usuarios
        public async Task<IActionResult> Index()
        {
            var usuarios = await _usuarioService.ObterTodosAsync();
            return View(usuarios);
        }

        // GET: /Usuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var usuario = await _usuarioService.ObterPorIdAsync(id.Value);
            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // GET: /Usuarios/Create
        public IActionResult Create()
        {
            PopularDepartamentosEDropdownPerfil();
            return View();
        }

        // POST: /Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            if (!ModelState.IsValid)
            {
                PopularDepartamentosEDropdownPerfil();
                return View(usuario);
            }

            await _usuarioService.CriarAsync(usuario);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var usuario = await _usuarioService.ObterPorIdAsync(id.Value);
            if (usuario == null)
                return NotFound();

            PopularDepartamentosEDropdownPerfil();
            return View(usuario);
        }

        // POST: /Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Usuario usuario)
        {
            if (id != usuario.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                PopularDepartamentosEDropdownPerfil();
                return View(usuario);
            }

            // preservar CriadoEm
            var existente = await _usuarioService.ObterPorIdAsync(id);
            if (existente == null)
                return NotFound();

            usuario.CriadoEm = existente.CriadoEm;

            await _usuarioService.AtualizarAsync(usuario);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Usuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var usuario = await _usuarioService.ObterPorIdAsync(id.Value);
            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // POST: /Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _usuarioService.RemoverAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private void PopularDepartamentosEDropdownPerfil()
        {
            var departamentos = _context.Departamentos
                .Where(d => d.Ativo)
                .OrderBy(d => d.Nome)
                .ToList();

            ViewBag.Departamentos = new SelectList(departamentos, "Id", "Nome");

            var perfis = Enum.GetValues(typeof(PerfilUsuario))
                .Cast<PerfilUsuario>()
                .Select(p => new
                {
                    Id = (int)p,
                    Nome = p.ToString()
                })
                .ToList();

            ViewBag.Perfis = new SelectList(perfis, "Id", "Nome");
        }
    }
}