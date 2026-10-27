using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HayalimdekiGezi.Controllers
{
    public class HesapController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public HesapController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
        }
                        
        public IActionResult GirisYap(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }
                
        [HttpPost]
        public async Task<IActionResult> GirisYap(string email, string sifre, string? returnUrl = null)
        {
            // Kullanıcıyı emaili ile buluyoruz
            var user = await _userManager.FindByEmailAsync(email);
            if (user != null)
            {
                // Şifre kontrolü ve giriş işlemi
                var result = await _signInManager.PasswordSignInAsync(user.UserName!, sifre, isPersistent: false, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    // Eğer geldiği bir sayfa varsa (ilçe gibi) oraya geri gönder, yoksa Ana Sayfaya git
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return LocalRedirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home");
                }
            }

            ModelState.AddModelError("", "Geçersiz e-posta veya şifre!");
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CikisYap()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // Sadece tarayıcıdan /Hesap/IlkAdminiOlustur yazınca çalışacak gizli metot
        public async Task<IActionResult> IlkAdminiOlustur()
        {
            // Veritabanında hiç kullanıcı var mı kontrol et
            if (_userManager.Users.Any())
            {
                return Content("Sistemde zaten kayıtlı kullanıcılar var, bu işlem sadece ilk kurulum içindir!");
            }

            // Kendi bilgilerini buraya yazabilirsin Mustafa
            var yeniAdmin = new IdentityUser
            {
                UserName = "admin@hayalimdekigezi.com",
                Email = "admin@hayalimdekigezi.com",
                EmailConfirmed = true
            };
           
            string yoneticiSifresi = "Gezi.12345*";

            var sonuc = await _userManager.CreateAsync(yeniAdmin, yoneticiSifresi);

            if (sonuc.Succeeded)
            {
                return Content("İlk Admin başarıyla oluşturuldu! E-posta: admin@hayalimdekigezi.com - Şifre: Gezi.12345*");
            }

            return Content("Hata oluştu: " + string.Join(", ", sonuc.Errors.Select(x => x.Description)));
        }

    }

}