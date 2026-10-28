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
    }

}