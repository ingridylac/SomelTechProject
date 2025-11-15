using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;
using SomelTechProject.Models;

namespace SomelTechProject.Controllers
{
    public class ClientesController : Controller
    {
        private readonly SomelTechContext _ctx;
        public ClientesController(SomelTechContext ctx) => _ctx = ctx;

        // Público que tentar ir para /Clientes cai no Dashboard
        [HttpGet]
        public IActionResult Index()
        {
            if (User?.Identity?.IsAuthenticated ?? false)
                return RedirectToAction("Dashboard", "Account");

            return RedirectToAction("Login", "Account");
        }

        // ====== CRUD restrito a ADMIN ======
        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<IActionResult> AdminList()
        {
            var lista = await _ctx.Clientes.AsNoTracking()
                .OrderBy(c => c.Nome).ToListAsync();
            return View(lista);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public IActionResult Create() => View();

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cliente c)
        {
            if (!ModelState.IsValid) return View(c);
            _ctx.Clientes.Add(c);
            await _ctx.SaveChangesAsync();
            TempData["MsgOk"] = "Cliente criado.";
            return RedirectToAction(nameof(AdminList));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            var c = await _ctx.Clientes.FindAsync(id);
            if (c == null) return NotFound();
            return View(c);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, Cliente c)
        {
            if (id != c.ClienteId) return NotFound();
            if (!ModelState.IsValid) return View(c);

            _ctx.Entry(c).State = EntityState.Modified;
            await _ctx.SaveChangesAsync();
            TempData["MsgOk"] = "Cliente atualizado.";
            return RedirectToAction(nameof(AdminList));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<IActionResult> Details(long id)
        {
            var c = await _ctx.Clientes.AsNoTracking().FirstOrDefaultAsync(x => x.ClienteId == id);
            if (c == null) return NotFound();
            return View(c);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            var c = await _ctx.Clientes.FindAsync(id);
            if (c == null) return NotFound();
            _ctx.Clientes.Remove(c);
            await _ctx.SaveChangesAsync();
            TempData["MsgOk"] = "Cliente removido.";
            return RedirectToAction(nameof(AdminList));
        }
    }
}
