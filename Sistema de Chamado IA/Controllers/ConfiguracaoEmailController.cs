using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using SistemaChamadoIA.Models.Entities;
using SistemaChamadoIA.Models.ViewModel;
using SistemaChamadoIA.Repositories;
using SistemaChamadoIA.Services;

namespace SistemaChamadoIA.Controllers
{
    public class ConfiguracaoEmailController : Controller
    {
        private readonly IConfiguracaoEmailRepository _configuracaoEmailRepository;
        private readonly IEmailTicketService _emailTicketService;
        private readonly IDataProtector _protector;
        private readonly ILogger<ConfiguracaoEmailController> _logger;

        public ConfiguracaoEmailController(
            IConfiguracaoEmailRepository configuracaoEmailRepository,
            IEmailTicketService emailTicketService,
            IDataProtectionProvider dataProtectionProvider,
            ILogger<ConfiguracaoEmailController> logger)
        {
            _configuracaoEmailRepository = configuracaoEmailRepository;
            _emailTicketService = emailTicketService;
            _protector = dataProtectionProvider.CreateProtector("SistemaChamadoIA.ConfiguracaoEmail");
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var configuracoes = await _configuracaoEmailRepository.ObterTodosAsync();
            return View(configuracoes);
        }

        public async Task<IActionResult> Create()
        {
            var existentes = await _configuracaoEmailRepository.ObterTodosAsync();

            if (existentes.Any())
            {
                return RedirectToAction(nameof(Edit), new { id = existentes.First().Id });
            }

            var viewModel = new ConfiguracaoEmailViewModel
            {
                Ativo = true,
                UsaSsl = true
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ConfiguracaoEmailViewModel viewModel)
        {
            try
            {
                var existentes = await _configuracaoEmailRepository.ObterTodosAsync();

                if (existentes.Any())
                {
                    TempData["Aviso"] = "Já existe uma configuração cadastrada. Você foi redirecionado para edição.";
                    return RedirectToAction(nameof(Edit), new { id = existentes.First().Id });
                }

                if (string.IsNullOrWhiteSpace(viewModel.Senha))
                    ModelState.AddModelError(nameof(viewModel.Senha), "Informe a senha.");

                if (!ModelState.IsValid)
                    return View(viewModel);

                var entidade = new ConfiguracaoEmail
                {
                    Email = viewModel.Email,
                    SenhaCriptografada = _protector.Protect(viewModel.Senha!),
                    ServidorImap = viewModel.ServidorImap,
                    PortaImap = viewModel.PortaImap,
                    UsaSsl = viewModel.UsaSsl,
                    Ativo = viewModel.Ativo,
                    CriadoEm = DateTime.Now,
                    AtualizadoEm = DateTime.Now
                };

                await _configuracaoEmailRepository.AdicionarAsync(entidade);
                await _configuracaoEmailRepository.SalvarAsync();

                TempData["Sucesso"] = "Configuração de e-mail criada com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar configuração de e-mail.");
                TempData["Erro"] = "Ocorreu um erro ao salvar a configuração de e-mail.";
                return View(viewModel);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var configuracao = await _configuracaoEmailRepository.ObterPorIdAsync(id);

            if (configuracao == null)
                return NotFound();

            var viewModel = new ConfiguracaoEmailViewModel
            {
                Id = configuracao.Id,
                Email = configuracao.Email,
                Senha = string.Empty,
                ServidorImap = configuracao.ServidorImap,
                PortaImap = configuracao.PortaImap,
                UsaSsl = configuracao.UsaSsl,
                Ativo = configuracao.Ativo
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ConfiguracaoEmailViewModel viewModel)
        {
            try
            {
                if (id != viewModel.Id)
                    return NotFound();

                var configuracao = await _configuracaoEmailRepository.ObterPorIdAsync(id);

                if (configuracao == null)
                    return NotFound();

                // Senha é opcional na edição
                if (string.IsNullOrWhiteSpace(viewModel.Senha))
                {
                    ModelState.Remove(nameof(viewModel.Senha));
                }

                if (!ModelState.IsValid)
                    return View(viewModel);

                configuracao.Email = viewModel.Email;
                configuracao.ServidorImap = viewModel.ServidorImap;
                configuracao.PortaImap = viewModel.PortaImap;
                configuracao.UsaSsl = viewModel.UsaSsl;
                configuracao.Ativo = viewModel.Ativo;
                configuracao.AtualizadoEm = DateTime.Now;

                if (!string.IsNullOrWhiteSpace(viewModel.Senha))
                {
                    configuracao.SenhaCriptografada = _protector.Protect(viewModel.Senha);
                }

                _configuracaoEmailRepository.Atualizar(configuracao);
                await _configuracaoEmailRepository.SalvarAsync();

                TempData["Sucesso"] = "Configuração de e-mail atualizada com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar configuração de e-mail. Id: {Id}", id);
                TempData["Erro"] = "Ocorreu um erro ao atualizar a configuração de e-mail.";
                return View(viewModel);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var configuracao = await _configuracaoEmailRepository.ObterPorIdAsync(id);

            if (configuracao == null)
                return NotFound();

            return View(configuracao);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var configuracao = await _configuracaoEmailRepository.ObterPorIdAsync(id);

                if (configuracao == null)
                    return NotFound();

                _configuracaoEmailRepository.Remover(configuracao);
                await _configuracaoEmailRepository.SalvarAsync();

                TempData["Sucesso"] = "Configuração de e-mail excluída com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir configuração de e-mail. Id: {Id}", id);
                TempData["Erro"] = "Ocorreu um erro ao excluir a configuração de e-mail.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TestarConexao()
        {
            try
            {
                var resultado = await _emailTicketService.TestarConexaoAsync();

                if (resultado)
                {
                    TempData["Sucesso"] = "Conexão com o e-mail testada com sucesso.";
                }
                else
                {
                    TempData["Aviso"] = "Nenhuma configuração de e-mail encontrada ou não foi possível conectar.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao testar conexão de e-mail.");
                TempData["Erro"] = "Ocorreu um erro ao testar a conexão.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}