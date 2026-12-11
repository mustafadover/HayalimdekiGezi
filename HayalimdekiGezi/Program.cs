using HayalimdekiGezi.Helpers;
using HayalimdekiGezi.Data;
using HayalimdekiGezi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace HayalimdekiGezi
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                // Şifre deneme sınırı: 5 yanlış denemede hesap 5 dakika kilitlenir
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddEntityFrameworkStores<VeritabaniContext>()
            .AddErrorDescriber<TurkceIdentityErrorDescriber>()
            .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Hesap/GirisYap"; // Giriş yapmamış kullanıcı buraya şutlanacak
                options.AccessDeniedPath = "/Hesap/YetkisizErisim"; // Yetkisi olmayan buraya gidecek
            });

            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<VeritabaniContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddHttpClient();

            // Google ile giriş: anahtarlar User Secrets'ta (Authentication:Google:ClientId / ClientSecret).
            // Anahtar girilmemişse Google butonu görünmez, site normal çalışır.
            var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
            var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
            if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
            {
                builder.Services.AddAuthentication().AddGoogle(options =>
                {
                    options.ClientId = googleClientId;
                    options.ClientSecret = googleClientSecret;
                });
            }

            // Rota hesaplama ve yer arama: IP başına dakikada en fazla 30 istek (OpenRouteService kotasını korur)
            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.AddPolicy("RotaServisi", context =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        context.Connection.RemoteIpAddress?.ToString() ?? "bilinmiyor",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 30,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        }));
                options.OnRejected = async (context, token) =>
                {
                    context.HttpContext.Response.ContentType = "application/json; charset=utf-8";
                    await context.HttpContext.Response.WriteAsJsonAsync(
                        new { mesaj = "Çok fazla istek gönderildi. Lütfen bir dakika sonra tekrar deneyin." }, token);
                };
            });

            var app = builder.Build();
            if (app.Environment.IsDevelopment())
            {
                using var scope = app.Services.CreateScope();

                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var admin = await userManager.FindByEmailAsync("admin@hayalimdekigezi.com");

                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    var sonuc = await roleManager.CreateAsync(new IdentityRole("Admin"));

                    if (!sonuc.Succeeded)
                    {
                        throw new InvalidOperationException(string.Join(",", sonuc.Errors.Select(e => e.Description)));
                    }
                }

                if (admin == null)
                {
                    // Uygulama yine açılır; admin rolü hesap oluşturulunca atanır.
                    app.Logger.LogWarning("Admin hesabı bulunamadı. Siteden admin@hayalimdekigezi.com ile kayıt olup uygulamayı yeniden başlatın.");
                }
                else if (!await userManager.IsInRoleAsync(admin, "Admin"))
                {
                    var sonuc = await userManager.AddToRoleAsync(admin, "Admin");
                    if (!sonuc.Succeeded)
                    {
                        throw new InvalidOperationException(string.Join(",", sonuc.Errors.Select(e => e.Description)));
                    }
                }
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            // 404 gibi boş hata cevaplarında kullanıcıya düzgün bir sayfa göster
            app.UseStatusCodePagesWithReExecute("/Home/Hata/{0}");

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseRateLimiter();

            app.UseAuthentication(); // Kimlik Doğrulama (Ben kimim?)
            app.UseAuthorization();  // Yetkilendirme (Buna yetkim var mı?)

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
