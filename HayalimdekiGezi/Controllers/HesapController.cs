using HayalimdekiGezi.ViewModels;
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
        [ValidateAntiForgeryToken]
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

        [HttpGet]
        public IActionResult KayitOl()
        {
            return View(new KayitOlViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KayitOl(KayitOlViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var email = model.Email.Trim();

            var mevcutKullanici = await _userManager.FindByEmailAsync(email);

            if (mevcutKullanici != null)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Bu e-posta adresiyle zaten bir hesap bulunuyor.");

                return View(model);
            }

            var kullanici = new IdentityUser
            {
                UserName = email,
                Email = email
            };

            var sonuc = await _userManager.CreateAsync(kullanici, model.Sifre);

            if (sonuc.Succeeded)
            {
                return RedirectToAction(nameof(GirisYap));
            }

            foreach (var hata in sonuc.Errors)
            {
                ModelState.AddModelError(string.Empty, hata.Description);
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult YetkisizErisim()
        {           
            return RedirectToAction("Index", "Home");
        }
    }

}