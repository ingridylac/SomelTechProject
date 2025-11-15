using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;
using SomelTechProject.Models;
using SomelTechProject.ViewModels;

namespace SomelTechProject.Controllers
{
    public class FaturasController : Controller
    {
        private readonly SomelTechContext _ctx;
        public FaturasController(SomelTechContext ctx) => _ctx = ctx;

        // GET: /Faturas
        public async Task<IActionResult> Index([FromQuery] FaturaFiltroVM f)
        {
            var query = _ctx.Faturas
                .AsNoTracking()
                .Include(x => x.Assinatura).ThenInclude(a => a.Cliente)
                .Include(x => x.Status)
                .OrderByDescending(x => x.Vencimento)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(f.Busca))
            {
                var q = f.Busca.Trim();
                query = query.Where(x =>
                    x.Assinatura!.Cliente!.Nome.Contains(q) ||
                    x.Competencia.Contains(q));
            }

            if (f.StatusId.HasValue)
                query = query.Where(x => x.StatusId == f.StatusId.Value);

            if (f.De.HasValue)
                query = query.Where(x => x.Vencimento >= f.De.Value.Date);

            if (f.Ate.HasValue)
                query = query.Where(x => x.Vencimento <= f.Ate.Value.Date);

            if (f.ClienteId.HasValue)
                query = query.Where(x => x.Assinatura!.ClienteId == f.ClienteId.Value);

            var itens = await query.Take(500).ToListAsync();

            // sumários
            var total = itens.Sum(i => i.Valor - i.Descontos);
            var emAbertoIds = await _ctx.InvoiceStatus.Where(s => s.Name == "ABERTA" || s.Name == "VENCIDA")
                                .Select(s => s.StatusId).ToListAsync();
            var totalAberto = itens.Where(i => emAbertoIds.Contains(i.StatusId))
                                   .Sum(i => i.Valor - i.Descontos);

            // combos
            var statusList = await _ctx.InvoiceStatus.AsNoTracking().OrderBy(s => s.StatusId).ToListAsync();
            ViewBag.StatusList = new SelectList(statusList, "StatusId", "Name", f.StatusId);

            var clientes = await _ctx.Clientes.AsNoTracking().OrderBy(c => c.Nome).ToListAsync();
            ViewBag.Clientes = new SelectList(clientes, "ClienteId", "Nome", f.ClienteId);

            ViewBag.Total = total;
            ViewBag.TotalAberto = totalAberto;

            return View(new Tuple<IEnumerable<Fatura>, FaturaFiltroVM>(itens, f));
        }

        // GET: /Faturas/Details/5
        public async Task<IActionResult> Details(long id)
        {
            var f = await _ctx.Faturas
                .Include(x => x.Assinatura)!.ThenInclude(a => a.Cliente)
                .Include(x => x.Status)
                .FirstOrDefaultAsync(x => x.FaturaId == id);

            if (f == null) return NotFound();

            // pagamentos aprovados
            var pagamentos = await _ctx.Pagamentos
                .AsNoTracking()
                .Where(p => p.FaturaId == id && p.Status == "APROVADO")
                .OrderByDescending(p => p.DataPagamento)
                .ToListAsync();

            ViewBag.Pagamentos = pagamentos;

            // saldo em aberto
            var totalPago = pagamentos.Sum(p => p.ValorPago);
            ViewBag.Saldo = (f.Valor - f.Descontos) - totalPago;

            return View(f);
        }

        // POST: /Faturas/GerarMensal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GerarMensal(long assinaturaId, string competencia, string? returnUrl = null)
        {
            if (string.IsNullOrWhiteSpace(competencia))
            {
                TempData["MsgError"] = "Informe a competência no formato AAAA-MM.";
                return Redirect(returnUrl ?? Url.Action("Index", "Faturas")!);
            }

            // chama a SP
            await _ctx.Database.ExecuteSqlRawAsync("EXEC dbo.sp_GerarFaturaMensal @p0, @p1",
                parameters: new object[] { assinaturaId, competencia });

            TempData["MsgOk"] = $"Fatura gerada para {competencia}.";
            return Redirect(returnUrl ?? Url.Action("Index", "Faturas")!);
        }

        // POST: /Faturas/GerarAno
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GerarAno(long assinaturaId, int ano, string? returnUrl = null)
        {
            if (ano < 2000 || ano > 2100)
            {
                TempData["MsgError"] = "Ano inválido.";
                return Redirect(returnUrl ?? Url.Action("Index", "Faturas")!);
            }

            for (int mes = 1; mes <= 12; mes++)
            {
                var comp = $"{ano}-{mes:D2}";
                await _ctx.Database.ExecuteSqlRawAsync("EXEC dbo.sp_GerarFaturaMensal @p0, @p1",
                    parameters: new object[] { assinaturaId, comp });
            }

            TempData["MsgOk"] = $"Faturas de {ano} geradas.";
            return Redirect(returnUrl ?? Url.Action("Index", "Faturas")!);
        }

        // POST: /Faturas/PagarPix
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PagarPix(long faturaId)
        {
            var f = await _ctx.Faturas
                .Include(x => x.Assinatura)
                .FirstOrDefaultAsync(x => x.FaturaId == faturaId);

            if (f == null) return NotFound();

            // calcula saldo
            var totalPago = await _ctx.Pagamentos
                .Where(p => p.FaturaId == faturaId && p.Status == "APROVADO")
                .SumAsync(p => (decimal?)p.ValorPago) ?? 0m;

            var saldo = (f.Valor - f.Descontos) - totalPago;
            if (saldo <= 0)
            {
                TempData["MsgOk"] = "Fatura já está quitada.";
                return RedirectToAction(nameof(Details), new { id = faturaId });
            }

            var transacao = $"PIX-{Guid.NewGuid().ToString("N")[..12]}";
            await _ctx.Database.ExecuteSqlRawAsync(
                "EXEC dbo.sp_RegistrarPagamentoPix @p0, @p1, @p2",
                parameters: new object[] { faturaId, saldo, transacao });

            TempData["MsgOk"] = $"Pagamento PIX registrado (R$ {saldo:N2}).";
            return RedirectToAction(nameof(Details), new { id = faturaId });
        }
    }
}
