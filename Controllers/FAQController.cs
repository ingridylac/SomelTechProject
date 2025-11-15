using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;

namespace SomelTechProject.Controllers
{
    public class FAQController : Controller
    {
        private readonly SomelTechContext _ctx;
        public FAQController(SomelTechContext ctx) => _ctx = ctx;

        public async Task<IActionResult> Index(string? termo)
        {
            var query = _ctx.FAQ.AsQueryable().Where(f => f.Ativa);

            if (!string.IsNullOrWhiteSpace(termo))
                query = query.Where(f => f.Pergunta.Contains(termo) || f.Resposta.Contains(termo));

            var lista = await query
                .OrderBy(f => f.Categoria)
                .ThenBy(f => f.Ordem)
                .ToListAsync();

            ViewBag.Termo = termo;
            return View(lista);
        }
    }
}
