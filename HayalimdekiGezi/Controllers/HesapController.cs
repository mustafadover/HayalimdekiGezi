using HayalimdekiGezi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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
                var result = await _signInManager.PasswordSignInAsync(user.UserName!, sifre, isPersistent: false, lockoutOnFailure: true);

                if (result.Succeeded)
                {
                    // Eğer geldiği bir sayfa varsa (ilçe gibi) oraya geri gönder, yoksa Ana Sayfaya git
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return LocalRedirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home");
                }

                // Art arda hatalı denemelerden sonra hesap geçici olarak kilitlenir
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError("", "Çok fazla hatalı deneme yapıldı. Lütfen 5 dakika sonra tekrar deneyin.");
                    ViewBag.ReturnUrl = returnUrl;
                    return View();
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

        // ===== Google ile giriş =====

        // Google'ın giriş ekranına yönlendirir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GoogleIleGiris(string? returnUrl = null)
        {
            var donusAdresi = Url.Action(nameof(GoogleDonus), "Hesap", new { returnUrl });
            var ayarlar = _signInManager.ConfigureExternalAuthenticationProperties("Google", donusAdresi);
            return Challenge(ayarlar, "Google");
        }

        // Google girişten sonra kullanıcıyı buraya geri gönderir
        [HttpGet]
        public async Task<IActionResult> GoogleDonus(string? returnUrl = null, string? remoteError = null)
        {
            if (remoteError != null)
                return GirisHatasi("Google ile giriş iptal edildi veya başarısız oldu.", returnUrl);

            var bilgi = await _signInManager.GetExternalLoginInfoAsync();
            if (bilgi == null)
                return GirisHatasi("Google'dan giriş bilgisi alınamadı. Lütfen tekrar deneyin.", returnUrl);

            // Bu Google hesabı daha önce bağlandıysa doğrudan giriş yap
            var sonuc = await _signInManager.ExternalLoginSignInAsync(
                bilgi.LoginProvider, bilgi.ProviderKey, isPersistent: false, bypassTwoFactor: true);
            if (sonuc.Succeeded)
                return GeriYonlendir(returnUrl);
            if (sonuc.IsLockedOut)
                return GirisHatasi("Hesabınız geçici olarak kilitlendi. Lütfen 5 dakika sonra tekrar deneyin.", returnUrl);

            var email = bilgi.Principal.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrWhiteSpace(email))
                return GirisHatasi("Google hesabınızdan e-posta adresi alınamadı.", returnUrl);

            var kullanici = await _userManager.FindByEmailAsync(email);
            if (kullanici == null)
            {
                // İlk kez gelen kullanıcı için şifresiz hesap oluştur
                kullanici = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var olustur = await _userManager.CreateAsync(kullanici);
                if (!olustur.Succeeded)
                    return GirisHatasi(string.Join(" ", olustur.Errors.Select(e => e.Description)), returnUrl);
            }
            else if (await _userManager.IsInRoleAsync(kullanici, "Admin"))
            {
                // Güvenlik: admin hesabı Google'a otomatik bağlanmaz, şifreyle girilir
                return GirisHatasi("Bu hesap için e-posta ve şifre ile giriş yapın.", returnUrl);
            }

            var bagla = await _userManager.AddLoginAsync(kullanici, bilgi);
            if (!bagla.Succeeded)
                return GirisHatasi(string.Join(" ", bagla.Errors.Select(e => e.Description)), returnUrl);

            await _signInManager.SignInAsync(kullanici, isPersistent: false);
            return GeriYonlendir(returnUrl);
        }

        private IActionResult GeriYonlendir(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }

        // Giriş yapmış kullanıcının şifresini değiştirmesi
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> SifreDegistir()
        {
            var kullanici = await _userManager.GetUserAsync(User);
            if (kullanici == null) return RedirectToAction(nameof(GirisYap));

            ViewBag.SifreVar = await _userManager.HasPasswordAsync(kullanici);
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SifreDegistir(string mevcutSifre, string yeniSifre, string yeniSifreTekrar)
        {
            var kullanici = await _userManager.GetUserAsync(User);
            if (kullanici == null) return RedirectToAction(nameof(GirisYap));

            ViewBag.SifreVar = await _userManager.HasPasswordAsync(kullanici);
            if (!(bool)ViewBag.SifreVar)
            {
                return View();
            }

            if (string.IsNullOrWhiteSpace(mevcutSifre) || string.IsNullOrWhiteSpace(yeniSifre))
            {
                ModelState.AddModelError("", "Lütfen tüm alanları doldurun.");
                return View();
            }

            if (yeniSifre != yeniSifreTekrar)
            {
                ModelState.AddModelError("", "Yeni şifre ile tekrarı aynı değil.");
                return View();
            }

            var sonuc = await _userManager.ChangePasswordAsync(kullanici, mevcutSifre, yeniSifre);
            if (!sonuc.Succeeded)
            {
                foreach (var hata in sonuc.Errors)
                {
                    ModelState.AddModelError("", hata.Description);
                }
                return View();
            }

            // Oturum yenilenir; kullanıcı çıkış yapmadan devam eder
            await _signInManager.RefreshSignInAsync(kullanici);
            TempData["SifreMesaj"] = "Şifren başarıyla değiştirildi.";
            return RedirectToAction(nameof(SifreDegistir));
        }

        private IActionResult GirisHatasi(string mesaj, string? returnUrl)
        {
            TempData["GirisHata"] = mesaj;
            return RedirectToAction(nameof(GirisYap), new { returnUrl });
        }

        [HttpGet]
        public IActionResult YetkisizErisim()
        {           
            return RedirectToAction("Index", "Home");
        }
    }

}