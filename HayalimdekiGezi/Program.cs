using HayalimdekiGezi.Helpers;
using HayalimdekiGezi.Data;
using HayalimdekiGezi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace HayalimdekiGezi
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddIdentity<IdentityUser, IdentityRole>()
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

            var app = builder.Build();
            if (app.Environment.IsDevelopment())
            {
                using var scope = app.Services.CreateScope();

                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var admin = await userManager.FindByEmailAsync("admin@hayalimdekigezi.com");

                if (admin == null)
                {
                    throw new InvalidOperationException("Admin hesabı bulunamadı.");
                }

                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    var sonuc = await roleManager.CreateAsync(new IdentityRole("Admin"));

                    if (!sonuc.Succeeded)
                    {
                        throw new InvalidOperationException(string.Join(",", sonuc.Errors.Select(e => e.Description)));
                    }
                }

                if (!await userManager.IsInRoleAsync(admin, "Admin"))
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

            app.UseHttpsRedirection();
            app.UseRouting();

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
