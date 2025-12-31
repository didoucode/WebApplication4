using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;
using WebApplication4.Services;

namespace WebApplication4
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<WebApplication4Context>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("WebApplication4Context")
                    ?? throw new InvalidOperationException("Connection string not found"))
            );

            // Razor Pages
            builder.Services.AddRazorPages();

            // 🔹 REDIS
            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = "localhost:6379";
                options.InstanceName = "WebApp:";
            });

            // 🔹 Configuration des Cookies (AJOUT IMPORTANT)
            builder.Services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => false; // Pas de consentement requis
                options.MinimumSameSitePolicy = SameSiteMode.Lax;
            });

            //Session ASP.NET
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.Name = ".WebApplication4.Session";
            });

            // 🔹 Services
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<CartService>();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            // ⚠️ ORDRE IMPORTANT DES MIDDLEWARES
            app.UseSession();

            app.UseAuthorization();

            app.MapRazorPages();
            app.Run();
        }
    }
}