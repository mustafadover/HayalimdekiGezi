using HayalimdekiGezi.Data;
using HayalimdekiGezi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace HayalimdekiGezi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddIdentity<IdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<VeritabaniContext>()
            .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Hesap/GirisYap"; // Giriş yapmamış kullanıcı buraya şutlanacak
                options.AccessDeniedPath = "/Hesap/YetkisizErisim"; // Yetkisi olmayan buraya gidecek
            });
                        
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<VeritabaniContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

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

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
