using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;
using SomelTechProject.Models;

namespace SomelTechProject.Controllers
{
    public class PlanosController : Controller
    {
        private readonly SomelTechContext _ctx;

        public PlanosController(SomelTechContext ctx) => _ctx = ctx;

        // /Planos?tipo=empresarial|residencial|movel
        public async Task<IActionResult> Index(string? tipo)
        {
            tipo = (tipo ?? "").Trim().ToLowerInvariant();

            var typeMap = await _ctx.PlanTypes
                .AsNoTracking()
                .ToDictionaryAsync(p => p.PlanTypeId, p => p.Name);

            IQueryable<Plano> query = _ctx.Planos.AsNoTracking().Where(p => p.Ativo);

            if (!string.IsNullOrEmpty(tipo))
            {
                string dbName = tipo switch
                {
                    "empresarial" => "EMPRESARIAL",
                    "residencial" => "RESIDENCIAL",
                    "movel" or "móvel" => "MOVEL",
                    _ => ""
                };

                if (!string.IsNullOrEmpty(dbName))
                {
                    var planTypeId = await _ctx.PlanTypes
                        .Where(t => t.Name == dbName)
                        .Select(t => t.PlanTypeId)
                        .FirstOrDefaultAsync();

                    if (planTypeId != 0)
                        query = query.Where(p => p.PlanTypeId == planTypeId);
                }
            }

            var planos = await query
                .OrderBy(p => p.PlanTypeId)
                .ThenBy(p => p.PrecoMensal)
                .ToListAsync();

            ViewBag.Tipo = tipo;
            ViewBag.TypeMap = typeMap;
            return View(planos);
        }

        // /Planos/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var plano = await _ctx.Planos
                .AsNoTracking()
                .Include(p => p.PlanType)
                .FirstOrDefaultAsync(p => p.PlanoId == id);

            if (plano == null) return NotFound();

            // Carrega "Planos semelhantes" (mesmo tipo, ativos, exceto o atual)
            var semelhantes = await _ctx.Planos
                .AsNoTracking()
                .Where(p => p.PlanTypeId == plano.PlanTypeId && p.PlanoId != id && p.Ativo)
                .OrderBy(p => p.PrecoMensal)
                .Take(9)
                .ToListAsync();

            ViewBag.Similares = semelhantes;

            return View(plano);
        }
    }
}
