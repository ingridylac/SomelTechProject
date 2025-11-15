using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using SomelTechProject.Models;
using SomelTechProject.ViewModels;
using SomelTechProject.Data;

namespace SomelTechProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SomelTechContext _ctx;

        public HomeController(ILogger<HomeController> logger, SomelTechContext ctx)
        {
            _logger = logger;
            _ctx = ctx;
        }

        // Home
        [HttpGet]
        public IActionResult Index() => View();

        // Sobre (mantemos rota, mas conteúdo pode estar na Home/Index)
        [HttpGet]
        public IActionResult About() => RedirectToAction(nameof(Index), new { anchor = "sobre" });

        // Privacidade
        [HttpGet]
        public IActionResult Privacy() => View();

        // Contato (GET)
        [HttpGet]
        public IActionResult Contact() => View(new ContactVM());

        // Contato (POST) -> registra Notificação + abre sessão da IA (sem tickets)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            try
            {
                // 1) Tenta localizar cliente logado via claim; se não, procura por e-mail; se não, cria "externo"
                long clienteId = 0;

                var claim = User?.Claims?.FirstOrDefault(c => c.Type == "clienteId")?.Value;
                if (long.TryParse(claim, out var cid) && cid > 0)
                {
                    clienteId = cid;
                }
                else
                {
                    var cliente = await _ctx.Clientes
                        .AsNoTracking()
                        .FirstOrDefaultAsync(c => c.Email == vm.Email);

                    if (cliente == null)
                    {
                        // cria cliente externo mínimo para manter o vínculo do contato
                        var novo = new Cliente
                        {
                            Nome = vm.Nome.Trim(),
                            TipoPessoa = 'F',
                            CpfCnpj = $"EXT-{DateTime.UtcNow.Ticks}", // atende UNIQUE
                            Email = vm.Email.Trim(),
                            Telefone = string.IsNullOrWhiteSpace(vm.Telefone) ? null : vm.Telefone.Trim(),
                            Status = true,
                            CriadoEm = DateTime.UtcNow
                        };
                        _ctx.Clientes.Add(novo);
                        await _ctx.SaveChangesAsync();
                        clienteId = novo.ClienteId;
                    }
                    else
                    {
                        clienteId = cliente.ClienteId;
                    }
                }

                // 2) Registra como Notificação (histórico do contato)
                var notif = new Notificacao
                {
                    ClienteId = clienteId > 0 ? clienteId : 1, // fallback para um cliente "sistema" se desejar
                    Tipo = "SUPORTE",
                    Canal = "EMAIL",
                    Titulo = $"[Contato] {vm.Assunto}".Trim(),
                    Corpo = $"Nome: {vm.Nome}\nE-mail: {vm.Email}\n\nMensagem:\n{vm.Mensagem}",
                    Lido = false,
                    CriadoEm = DateTime.UtcNow,
                    EnviadoEm = null
                };
                _ctx.Notificacoes.Add(notif);

                // 3) Abre sessão da IA e registra a primeira mensagem do usuário
                var sessao = new IASessao
                {
                    ClienteId = clienteId > 0 ? clienteId : 1,
                    Origem = "SUPORTE",
                    CriadoEm = DateTime.UtcNow
                };
                _ctx.IASessoes.Add(sessao);
                await _ctx.SaveChangesAsync(); // obtém SessaoId/NotificacaoId

                _ctx.IAMensagens.Add(new IAMensagem
                {
                    SessaoId = sessao.SessaoId,
                    Papel = "USER",
                    Conteudo = $"[Contato via formulário]\nAssunto: {vm.Assunto}\n\n{vm.Mensagem}",
                    CriadoEm = DateTime.UtcNow
                });

                await _ctx.SaveChangesAsync();

                _logger.LogInformation(
                    "Contato registrado como Notificação #{NotificacaoId} e IASessao #{SessaoId}",
                    notif.NotificacaoId, sessao.SessaoId);

                TempData["MsgOk"] = "Mensagem enviada! Abrimos um atendimento no Assistente Virtual. Você pode continuar a conversa no chat.";
                // Leva para a página unificada de suporte (aba Chat)
                return RedirectToAction("Index", "Support", new { tab = "chat" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Falha ao processar contato via formulário.");
                TempData["MsgError"] = "Não foi possível enviar sua mensagem agora. Tente novamente mais tarde.";
                return View(vm);
            }
        }

        // Erros
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
