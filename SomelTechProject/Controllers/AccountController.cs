using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;
using SomelTechProject.Models;
using SomelTechProject.ViewModels;

namespace SomelTechProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly SomelTechContext _ctx;
        public AccountController(SomelTechContext ctx) => _ctx = ctx;

        // =======================
        // Helpers (hash/sessão)
        // =======================
        private static byte[] HashPassword(string plain)
        {
            using var sha = SHA256.Create();
            return sha.ComputeHash(Encoding.UTF8.GetBytes(plain));
        }

        private static bool HashEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null) return false;
            if (a.Length != b.Length) return false;
            // comparação constante
            var diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        private async Task SignInAsync(Usuario user, bool rememberMe)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UsuarioId.ToString()),
                new Claim(ClaimTypes.Name, user.Nome),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Perfil),               // CLIENTE | ADMIN | SUPORTE
                new Claim("clienteId", user.ClienteId?.ToString() ?? "")
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties
                {
                    IsPersistent = rememberMe,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7),
                    AllowRefresh = true
                });
        }

        // =======================
        // Login
        // =======================
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginVM());
        }

        [AllowAnonymous]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM vm, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = await _ctx.Usuarios
                .Include(u => u.Cliente)
                .FirstOrDefaultAsync(u => u.Email == vm.Email && u.Ativo);

            if (user == null || !HashEquals(user.SenhaHash, HashPassword(vm.Senha)))
            {
                ModelState.AddModelError(string.Empty, "Credenciais inválidas.");
                return View(vm);
            }

            await SignInAsync(user, vm.LembrarMe);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Dashboard));
        }

        // =======================
        // Registro (cliente + endereço + usuário)
        // =======================
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register() => View(new RegisterVM());

        [AllowAnonymous]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            if (await _ctx.Usuarios.AnyAsync(u => u.Email == vm.Email))
            {
                ModelState.AddModelError(nameof(vm.Email), "Já existe um usuário com este e-mail.");
                return View(vm);
            }

            if (await _ctx.Clientes.AnyAsync(x => x.CpfCnpj == vm.CpfCnpj.Trim()))
            {
                ModelState.AddModelError(nameof(vm.CpfCnpj), "CPF/CNPJ já cadastrado.");
                return View(vm);
            }

            var cliente = new Cliente
            {
                Nome = vm.Nome.Trim(),
                TipoPessoa = vm.TipoPessoa,           // 'F' ou 'J'
                CpfCnpj = vm.CpfCnpj.Trim(),
                Email = vm.Email.Trim(),
                Telefone = string.IsNullOrWhiteSpace(vm.Telefone) ? null : vm.Telefone.Trim(),
                Sexo = vm.Sexo,                       // precisa da coluna no banco (ALTER TABLE)
                Status = true,
                CriadoEm = DateTime.UtcNow
            };
            _ctx.Clientes.Add(cliente);
            await _ctx.SaveChangesAsync();

            var end = new Endereco
            {
                ClienteId = cliente.ClienteId,
                Logradouro = vm.Logradouro.Trim(),
                Numero = string.IsNullOrWhiteSpace(vm.Numero) ? null : vm.Numero.Trim(),
                Bairro = string.IsNullOrWhiteSpace(vm.Bairro) ? null : vm.Bairro.Trim(),
                Cidade = vm.Cidade.Trim(),
                UF = vm.UF.Trim().ToUpperInvariant(),
                CEP = vm.CEP.Trim(),
                Complemento = string.IsNullOrWhiteSpace(vm.Complemento) ? null : vm.Complemento.Trim(),
                Tipo = "COBRANCA"
            };
            _ctx.Enderecos.Add(end);

            var user = new Usuario
            {
                ClienteId = cliente.ClienteId,
                Nome = vm.Nome.Trim(),
                Email = vm.Email.Trim(),
                SenhaHash = HashPassword(vm.Senha),
                Perfil = "CLIENTE",
                Ativo = true,
                CriadoEm = DateTime.UtcNow
            };
            _ctx.Usuarios.Add(user);

            await _ctx.SaveChangesAsync();

            TempData["MsgOk"] = "Cadastro realizado! Faça login para acessar.";
            return RedirectToAction(nameof(Login));
        }

        // =======================
        // Dashboard do cliente
        // =======================
        [Authorize(Roles = "CLIENTE,ADMIN,SUPORTE")]
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == "clienteId")?.Value;
            if (!long.TryParse(claim, out var clienteId) || clienteId <= 0)
                return RedirectToAction(nameof(Login));

            var cliente = await _ctx.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.ClienteId == clienteId);
            if (cliente == null)
            {
                TempData["MsgError"] = "Cliente não encontrado.";
                return RedirectToAction(nameof(Login));
            }

            var assinaturas = await _ctx.Assinaturas
                .AsNoTracking()
                .Include(a => a.Plano).ThenInclude(p => p.PlanType)
                .Include(a => a.Status)
                .Where(a => a.ClienteId == clienteId)
                .OrderByDescending(a => a.AssinaturaId)
                .ToListAsync();

            var faturas = await _ctx.Faturas
                .AsNoTracking()
                .Include(f => f.Status)
                .Include(f => f.Assinatura).ThenInclude(a => a.Plano)
                .Where(f => f.Assinatura!.ClienteId == clienteId)
                .OrderByDescending(f => f.Vencimento)
                .Take(10)
                .ToListAsync();

            ViewBag.Cliente = cliente;
            ViewBag.Assinaturas = assinaturas;
            ViewBag.Faturas = faturas;

            return View();
        }

        // =======================
        // Editar dados simples
        // =======================
        [Authorize(Roles = "CLIENTE,ADMIN,SUPORTE")]
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == "clienteId")?.Value;
            if (!long.TryParse(claim, out var clienteId) || clienteId <= 0)
                return RedirectToAction(nameof(Login));

            var c = await _ctx.Clientes.FindAsync(clienteId);
            if (c == null) return RedirectToAction(nameof(Dashboard));

            var vm = new EditProfileVM
            {
                ClienteId = c.ClienteId,
                Nome = c.Nome,
                Email = c.Email ?? "",
                Telefone = c.Telefone
            };
            return View(vm);
        }

        [Authorize(Roles = "CLIENTE,ADMIN,SUPORTE")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditProfileVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var c = await _ctx.Clientes.FindAsync(vm.ClienteId);
            if (c == null) return RedirectToAction(nameof(Dashboard));

            c.Nome = vm.Nome.Trim();
            c.Email = vm.Email.Trim();
            c.Telefone = string.IsNullOrWhiteSpace(vm.Telefone) ? null : vm.Telefone.Trim();

            await _ctx.SaveChangesAsync();
            TempData["MsgOk"] = "Dados atualizados.";
            return RedirectToAction(nameof(Dashboard));
        }

        // =======================
        // Logout
        // =======================
        [Authorize]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        // Acesso negado (fallback)
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Denied() => RedirectToAction(nameof(Login));
    }
}
