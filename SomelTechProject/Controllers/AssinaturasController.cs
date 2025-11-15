using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;
using SomelTechProject.Models;

namespace SomelTechProject.Controllers
{
    [Authorize(Roles = "CLIENTE,ADMIN,SUPORTE")]
    public class AssinaturasController : Controller
    {
        private readonly SomelTechContext _ctx;
        public AssinaturasController(SomelTechContext ctx) => _ctx = ctx;

        // GET: /Assinaturas/Create?planoId=123
        [HttpGet]
        public async Task<IActionResult> Create(int planoId)
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == "clienteId")?.Value;
            if (!long.TryParse(claim, out var clienteId) || clienteId <= 0)
            {
                TempData["MsgError"] = "Sua conta não está vinculada a um cliente.";
                return RedirectToAction("Dashboard", "Account");
            }

            var plano = await _ctx.Planos
                .AsNoTracking()
                .Include(p => p.PlanType)
                .FirstOrDefaultAsync(p => p.PlanoId == planoId && p.StatusPlano == "ATIVO");

            if (plano == null)
            {
                TempData["MsgError"] = "Plano não encontrado ou inativo.";
                return RedirectToAction("Index", "Planos");
            }

            ViewBag.Plano = plano;
            ViewBag.ClienteId = clienteId;
            return View(); // Views/Assinaturas/Create.cshtml
        }

        // POST: /Assinaturas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int planoId, byte diaVencimento = 10)
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == "clienteId")?.Value;
            if (!long.TryParse(claim, out var clienteId) || clienteId <= 0)
            {
                TempData["MsgError"] = "Sua conta não está vinculada a um cliente.";
                return RedirectToAction("Dashboard", "Account");
            }

            var plano = await _ctx.Planos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PlanoId == planoId && p.StatusPlano == "ATIVO");
            if (plano == null)
            {
                TempData["MsgError"] = "Plano não encontrado ou inativo.";
                return RedirectToAction("Index", "Planos");
            }

            if (diaVencimento < 1 || diaVencimento > 28)
            {
                TempData["MsgError"] = "O dia de vencimento deve estar entre 1 e 28.";
                return RedirectToAction(nameof(Create), new { planoId });
            }

            var statusAtiva = await _ctx.SubscriptionStatus.AsNoTracking()
                .Where(s => s.Name == "ATIVA")
                .Select(s => s.StatusId)
                .FirstAsync();

            var assinatura = new Assinatura
            {
                ClienteId = clienteId,
                PlanoId = planoId,
                StatusId = statusAtiva,
                DataInicio = DateTime.UtcNow, // <— DateTime
                DataFim = null,
                DiaVencimento = diaVencimento,
                PersonalizacaoJson = null
            };

            _ctx.Assinaturas.Add(assinatura);
            await _ctx.SaveChangesAsync();

            TempData["MsgOk"] = "Assinatura criada com sucesso!";
            return RedirectToAction("Dashboard", "Account");
        }

        // Lista somente as assinaturas do cliente logado
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == "clienteId")?.Value;
            if (!long.TryParse(claim, out var clienteId) || clienteId <= 0)
                return RedirectToAction("Dashboard", "Account");

            var assinaturas = await _ctx.Assinaturas
                .AsNoTracking()
                .Include(a => a.Plano).ThenInclude(p => p.PlanType)
                .Include(a => a.Status)
                .Where(a => a.ClienteId == clienteId)
                .OrderByDescending(a => a.AssinaturaId)
                .ToListAsync();

            return View(assinaturas);
        }
    }
}
