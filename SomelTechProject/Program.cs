using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;

var builder = WebApplication.CreateBuilder(args);

// --- MVC e Controllers
builder.Services.AddControllersWithViews();

// --- EF Core
builder.Services.AddDbContext<SomelTechContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SomelTech")));

// --- Autenticação e Sessão (se já tiver login)
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Denied";
    });

builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();

// --- App
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
