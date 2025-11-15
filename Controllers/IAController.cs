using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;
using SomelTechProject.Models;

namespace SomelTechProject.Controllers
{
    public class IAController : Controller
    {
        private readonly SomelTechContext _ctx;
        public IAController(SomelTechContext ctx) => _ctx = ctx;

        [HttpGet]
        public async Task<IActionResult> Chat()
        {
            var clienteId = User?.Claims?.FirstOrDefault(c => c.Type == "clienteId")?.Value;
            long.TryParse(clienteId, out var cid);

            var sessao = new IASessao
            {
                ClienteId = cid > 0 ? cid : 1,
                Origem = "SUPORTE",
                CriadoEm = DateTime.UtcNow
            };
            _ctx.IASessoes.Add(sessao);
            await _ctx.SaveChangesAsync();

            ViewBag.SessaoId = sessao.SessaoId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> EnviarMensagem(long sessaoId, string mensagem)
        {
            if (string.IsNullOrWhiteSpace(mensagem))
                return BadRequest();

            // salva mensagem do usuário
            _ctx.IAMensagens.Add(new IAMensagem
            {
                SessaoId = sessaoId,
                Papel = "USER",
                Conteudo = mensagem,
                CriadoEm = DateTime.UtcNow
            });

            // resposta fictícia da IA (pode integrar com OpenAI aqui)
            string resposta = ObterRespostaBasica(mensagem);

            _ctx.IAMensagens.Add(new IAMensagem
            {
                SessaoId = sessaoId,
                Papel = "ASSISTANT",
                Conteudo = resposta,
                CriadoEm = DateTime.UtcNow
            });

            await _ctx.SaveChangesAsync();

            return Json(new { resposta });
        }

        // lógica simples de fallback — substitua depois por integração GPT
        private string ObterRespostaBasica(string pergunta)
        {
            pergunta = pergunta.ToLower();

            if (pergunta.Contains("plano")) return "Você pode visualizar e alterar seus planos em 'Minha Conta' → 'Planos'.";
            if (pergunta.Contains("fatura")) return "Para ver suas faturas, acesse 'Minha Conta' → 'Faturas'.";
            if (pergunta.Contains("pagar")) return "Os pagamentos podem ser feitos por PIX, cartão ou boleto diretamente na fatura.";
            if (pergunta.Contains("cancelar")) return "Lamentamos 😢. Para cancelar, vá em 'Minha Conta' → 'Assinaturas' → 'Cancelar'.";
            return "Desculpe, não entendi bem. Poderia reformular sua pergunta?";
        }
    }
}
