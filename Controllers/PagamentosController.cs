using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;
using SomelTechProject.Models;

namespace SomelTechProject.Controllers
{
    public class PagamentosController : Controller
    {
        private readonly SomelTechContext _ctx;
        public PagamentosController(SomelTechContext ctx) => _ctx = ctx;

        // GET: /Pagamentos
        public async Task<IActionResult> Index(long? faturaId, long? clienteId)
        {
            var q = _ctx.Pagamentos
                .AsNoTracking()
                .Include(p => p.Fatura)!.ThenInclude(f => f.Assinatura)!.ThenInclude(a => a.Cliente)
                .OrderByDescending(p => p.DataPagamento)
                .AsQueryable();

            if (faturaId.HasValue) q = q.Where(p => p.FaturaId == faturaId);
            if (clienteId.HasValue) q = q.Where(p => p.Fatura!.Assinatura!.ClienteId == clienteId);

            var itens = await q.Take(500).ToListAsync();

            var faturas = await _ctx.Faturas
                .Include(f => f.Assinatura)!.ThenInclude(a => a.Cliente)
                .OrderByDescending(f => f.FaturaId)
                .Select(f => new {
                    f.FaturaId,
                    Nome = $"{f.FaturaId} - {f.Assinatura!.Cliente!.Nome} ({f.Competencia})"
                }).ToListAsync();

            ViewBag.Faturas = new SelectList(faturas, "FaturaId", "Nome", faturaId);

            var clientes = await _ctx.Clientes.OrderBy(c => c.Nome).ToListAsync();
            ViewBag.Clientes = new SelectList(clientes, "ClienteId", "Nome", clienteId);

            return View(itens);
        }

        // GET: /Pagamentos/Details/5
        public async Task<IActionResult> Details(long id)
        {
            var p = await _ctx.Pagamentos
                .Include(x => x.Fatura)!.ThenInclude(f => f.Assinatura)!.ThenInclude(a => a.Cliente)
                .FirstOrDefaultAsync(x => x.PagamentoId == id);

            if (p == null) return NotFound();
            return View(p);
        }

        // GET: /Pagamentos/Create
        public async Task<IActionResult> Create(long? faturaId)
        {
            var faturas = await _ctx.Faturas
                .Include(f => f.Assinatura)!.ThenInclude(a => a.Cliente)
                .OrderByDescending(f => f.Vencimento)
                .Select(f => new {
                    f.FaturaId,
                    Nome = $"{f.FaturaId} - {f.Assinatura!.Cliente!.Nome} ({f.Competencia}) - Venc. {f.Vencimento:dd/MM}"
                }).ToListAsync();

            ViewBag.Faturas = new SelectList(faturas, "FaturaId", "Nome", faturaId);
            ViewBag.Metodos = new SelectList(new[] { "PIX", "BOLETO", "CARTAO", "TED" });
            ViewBag.Status = new SelectList(new[] { "APROVADO", "PENDENTE", "FALHOU", "ESTORNADO" }, "APROVADO");

            return View();
        }

        // POST: /Pagamentos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(long FaturaId, decimal ValorPago, string Metodo, string Status, string? TransacaoId)
        {
            if (ValorPago <= 0) ModelState.AddModelError(nameof(ValorPago), "Valor deve ser maior que zero.");
            if (!ModelState.IsValid) return await Create(FaturaId);

            var pagamento = new Pagamento
            {
                FaturaId = FaturaId,
                ValorPago = ValorPago,
                Metodo = Metodo,
                Status = Status,
                TransacaoId = string.IsNullOrWhiteSpace(TransacaoId) ? null : TransacaoId.Trim(),
                DataPagamento = DateTime.UtcNow
            };

            _ctx.Pagamentos.Add(pagamento);
            await _ctx.SaveChangesAsync();

            // Se pagamento aprovado, verifica quitação da fatura
            if (Status == "APROVADO")
            {
                var f = await _ctx.Faturas.FirstAsync(x => x.FaturaId == FaturaId);
                var totalPago = await _ctx.Pagamentos
                    .Where(p => p.FaturaId == FaturaId && p.Status == "APROVADO")
                    .SumAsync(p => (decimal?)p.ValorPago) ?? 0m;

                var valorFatura = f.Valor - f.Descontos;
                if (totalPago >= valorFatura)
                {
                    var pagaId = await _ctx.InvoiceStatus
                        .Where(s => s.Name == "PAGA")
                        .Select(s => s.StatusId)
                        .FirstAsync();

                    f.StatusId = pagaId;
                    await _ctx.SaveChangesAsync();
                }
            }

            TempData["MsgOk"] = "Pagamento registrado.";
            return RedirectToAction(nameof(Details), new { id = pagamento.PagamentoId });
        }

        // POST: /Pagamentos/Estornar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Estornar(long id)
        {
            var p = await _ctx.Pagamentos.FindAsync(id);
            if (p == null) return NotFound();

            p.Status = "ESTORNADO";
            await _ctx.SaveChangesAsync();

            TempData["MsgOk"] = "Pagamento estornado.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
