using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;
using SomelTechProject.Models;

namespace SomelTechProject.Controllers
{
    public class SupportController : Controller
    {
        private readonly SomelTechContext _ctx;
        public SupportController(SomelTechContext ctx) => _ctx = ctx;

        // Página única com abas: Chat IA e FAQ
        [HttpGet]
        public async Task<IActionResult> Index(string? termo = null, string? tab = null)
        {
            // FAQ inicial (mais comuns e lista completa / com busca)
            var baseQuery = _ctx.FAQ.AsNoTracking().Where(f => f.Ativa);

            // Populares: usamos a coluna ORDEM para ranquear (maior ordem = mais popular)
            var populares = await baseQuery
                .OrderByDescending(f => f.Ordem)
                .ThenBy(f => f.Categoria)
                .Take(6)
                .ToListAsync();

            var listQuery = baseQuery;
            if (!string.IsNullOrWhiteSpace(termo))
                listQuery = listQuery.Where(f => f.Pergunta.Contains(termo) || f.Resposta.Contains(termo));

            var lista = await listQuery
                .OrderBy(f => f.Categoria)
                .ThenBy(f => f.Ordem)
                .Take(100)
                .ToListAsync();

            ViewBag.Termo = termo ?? string.Empty;
            ViewBag.Populares = populares;
            ViewBag.Tab = string.IsNullOrWhiteSpace(tab) ? "chat" : tab.ToLower();

            return View(lista);
        }

        // Busca FAQ (retorna HTML com pergunta + resposta visíveis)
        [HttpGet]
        public async Task<IActionResult> Search(string termo)
        {
            var q = _ctx.FAQ.AsNoTracking().Where(f => f.Ativa);

            if (!string.IsNullOrWhiteSpace(termo))
                q = q.Where(f => f.Pergunta.Contains(termo) || f.Resposta.Contains(termo));

            var faqs = await q
                .OrderBy(f => f.Categoria)
                .ThenBy(f => f.Ordem)
                .Take(100)
                .ToListAsync();

            var html = string.Join("", faqs.Select(f => $@"
<div class=""faq-card shadow-sm rounded p-3 mb-3"">
  <div class=""d-flex align-items-center mb-2"">
    <span class=""badge text-bg-secondary me-2"">{System.Net.WebUtility.HtmlEncode(f.Categoria)}</span>
    <h6 class=""mb-0"">{System.Net.WebUtility.HtmlEncode(f.Pergunta)}</h6>
  </div>
  <div class=""faq-answer"">{f.Resposta}</div>
</div>"));

            if (faqs.Count == 0)
                html = @"<div class=""alert alert-warning"">Nenhuma pergunta encontrada.</div>";

            return Content(html, "text/html");
        }

        // Envia mensagem para IA (mock – substitua depois por OpenAI)
        [HttpPost]
        public async Task<IActionResult> EnviarMensagem(long? sessaoId, string mensagem)
        {
            if (string.IsNullOrWhiteSpace(mensagem))
                return BadRequest();

            long clienteId = 0;
            var claim = User?.Claims?.FirstOrDefault(c => c.Type == "clienteId")?.Value;
            long.TryParse(claim, out clienteId);

            // cria sessão se necessário
            IASessao? sessao = null;
            if (sessaoId is null || sessaoId <= 0)
            {
                sessao = new IASessao
                {
                    ClienteId = clienteId > 0 ? clienteId : 1,
                    Origem = "SUPORTE",
                    CriadoEm = DateTime.UtcNow
                };
                _ctx.IASessoes.Add(sessao);
                await _ctx.SaveChangesAsync();
            }
            else
            {
                sessao = await _ctx.IASessoes.FirstOrDefaultAsync(s => s.SessaoId == sessaoId.Value);
                if (sessao == null)
                {
                    sessao = new IASessao
                    {
                        ClienteId = clienteId > 0 ? clienteId : 1,
                        Origem = "SUPORTE",
                        CriadoEm = DateTime.UtcNow
                    };
                    _ctx.IASessoes.Add(sessao);
                    await _ctx.SaveChangesAsync();
                }
            }

            // grava mensagem do usuário
            _ctx.IAMensagens.Add(new IAMensagem
            {
                SessaoId = sessao.SessaoId,
                Papel = "USER",
                Conteudo = mensagem,
                CriadoEm = DateTime.UtcNow
            });

            // resposta simples (trocar por LLM)
            var resposta = RespostaBasica(mensagem);

            _ctx.IAMensagens.Add(new IAMensagem
            {
                SessaoId = sessao.SessaoId,
                Papel = "ASSISTANT",
                Conteudo = resposta,
                CriadoEm = DateTime.UtcNow
            });

            await _ctx.SaveChangesAsync();

            return Json(new { sessaoId = sessao.SessaoId, resposta });
        }

        private string RespostaBasica(string pergunta)
        {
            var p = pergunta.ToLowerInvariant();
            if (p.Contains("plano")) return "Você pode ver/alterar seus planos em Minha Conta → Planos.";
            if (p.Contains("fatura") || p.Contains("boleto")) return "Acesse Minha Conta → Faturas para consultar e pagar.";
            if (p.Contains("pagar") || p.Contains("pagamento")) return "Abra a fatura e escolha PIX, Cartão ou Boleto.";
            if (p.Contains("cancel")) return "Para cancelar: Minha Conta → Assinaturas → Cancelar.";
            return "Posso ajudar com planos, faturas, pagamentos, cadastro e suporte. Pode detalhar sua dúvida?";
        }
    }
}
