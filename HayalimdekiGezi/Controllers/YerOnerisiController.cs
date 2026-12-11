using HayalimdekiGezi.Data;
using HayalimdekiGezi.Models;
using HayalimdekiGezi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HayalimdekiGezi.Controllers
{
    [Authorize]
    public class YerOnerisiController : Controller
    {
        private readonly VeritabaniContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _webEnv;

        public YerOnerisiController(
            VeritabaniContext db,
            UserManager<IdentityUser> userManager,
            IWebHostEnvironment webEnv)
        {
            _db = db;
            _userManager = userManager;
            _webEnv = webEnv;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Bekleyenler()
        {
            var oneriler = await _db.YerOnerileri
                .AsNoTracking()
                .Include(o => o.Sehir)
                .Where(o => o.Durum == OneriDurumu.Beklemede)
                .OrderBy(o => o.Tarih)
                .ToListAsync();

            return View(oneriler);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Fotograf(int id)
        {
            var oneri = await _db.YerOnerileri
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == id);

            if (oneri == null || string.IsNullOrEmpty(oneri.ResimUrl))
                return NotFound();

            var dosyaAdi = Path.GetFileName(oneri.ResimUrl);

            var dosyaYolu = Path.Combine(
                _webEnv.ContentRootPath,
                "App_Data",
                "YerOnerileri",
                dosyaAdi);

            if (!System.IO.File.Exists(dosyaYolu))
                return NotFound();

            var icerikTuru = Path.GetExtension(dosyaAdi)
                .ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                _ => null
            };

            if (icerikTuru == null)
                return NotFound();

            Response.Headers["X-Content-Type-Options"] = "nosniff";

            var veri = await System.IO.File.ReadAllBytesAsync(dosyaYolu);
            return File(veri, icerikTuru);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reddet(int id)
        {
            var oneri = await _db.YerOnerileri.FindAsync(id);

            if (oneri == null)
                return NotFound();

            if (oneri.Durum != OneriDurumu.Beklemede)
                return RedirectToAction(nameof(Bekleyenler));

            oneri.Durum = OneriDurumu.Reddedildi;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Bekleyenler));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Onayla(int id)
        {
            await using var transaction = await _db.Database
                .BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

            var oneri = await _db.YerOnerileri.FindAsync(id);

            if (oneri == null)
                return NotFound();

            if (oneri.Durum != OneriDurumu.Beklemede)
                return RedirectToAction(nameof(Bekleyenler));

            var sonKod = await _db.Ilceler
                .Where(i => i.SehirId == oneri.SehirId)
                .MaxAsync(i => (int?)i.IlceKodu);

            var yeniYer = new Ilce
            {
                SehirId = oneri.SehirId,
                IlceKodu = (sonKod ?? oneri.SehirId * 1000) + 1,
                IlceAdi = oneri.YerAdi,
                Aciklama = oneri.Aciklama,
                Adres = oneri.Adres
            };

            string? yayinDosyaYolu = null;

            try
            {
                if (!string.IsNullOrEmpty(oneri.ResimUrl))
                {
                    var dosyaAdi = Path.GetFileName(oneri.ResimUrl);

                    var kaynakYolu = Path.Combine(
                        _webEnv.ContentRootPath,
                        "App_Data",
                        "YerOnerileri",
                        dosyaAdi);

                    if (!System.IO.File.Exists(kaynakYolu))
                    {
                        return Problem(
                            "Önerinin fotoğrafı bulunamadı. Onaylama yapılmadı.");
                    }

                    var hedefKlasor = Path.Combine(
                        _webEnv.WebRootPath, "images", "bolgeler");

                    Directory.CreateDirectory(hedefKlasor);

                    var yeniDosyaAdi = Guid.NewGuid().ToString("N")
                        + Path.GetExtension(dosyaAdi);

                    yayinDosyaYolu = Path.Combine(hedefKlasor, yeniDosyaAdi);

                    System.IO.File.Copy(kaynakYolu, yayinDosyaYolu);

                    yeniYer.ResimUrl = "/images/bolgeler/" + yeniDosyaAdi;
                }

                _db.Ilceler.Add(yeniYer);
                oneri.Durum = OneriDurumu.Onaylandi;

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                if (yayinDosyaYolu != null &&
                    System.IO.File.Exists(yayinDosyaYolu))
                {
                    System.IO.File.Delete(yayinDosyaYolu);
                }

                throw;
            }

            // Önerilerde konum yok: admin'i haritadan konum seçebileceği düzenleme sayfasına gönder
            TempData["IlceBilgi"] = "Öneri onaylandı ve yayınlandı. Rota haritasında görünmesi için lütfen haritadan konumunu seçip kaydedin.";
            return RedirectToAction(
                "Edit", "Ilce", new { id = yeniYer.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await SehirleriDoldur();
            return View(new YerOnerisiOlusturViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(1_048_576)]
        public async Task<IActionResult> Create(
            YerOnerisiOlusturViewModel model)
        {
            var kullanici = await _userManager.GetUserAsync(User);

            if (kullanici == null)
                return Challenge();

            if (!await _db.Sehirler.AnyAsync(s => s.Id == model.SehirId))
            {
                ModelState.AddModelError(
                    nameof(model.SehirId), "Lütfen geçerli bir şehir seçin.");
            }

            byte[]? resimVerisi = null;
            string? uzanti = null;

            if (model.Resim != null)
            {
                uzanti = Path.GetExtension(model.Resim.FileName)
                    .ToLowerInvariant();

                var izinVerilenler = new[]
                {
                    ".jpg", ".jpeg", ".png", ".gif", ".webp"
                };

                if (model.Resim.Length == 0)
                {
                    ModelState.AddModelError(
                        nameof(model.Resim), "Seçilen dosya boş.");
                }
                else if (model.Resim.Length > 500 * 1024)
                {
                    ModelState.AddModelError(
                        nameof(model.Resim),
                        "Resim boyutu en fazla 500 KB olabilir.");
                }
                else if (!izinVerilenler.Contains(uzanti))
                {
                    ModelState.AddModelError(
                        nameof(model.Resim),
                        "Yalnızca JPG, JPEG, PNG, GIF veya WEBP yüklenebilir.");
                }
                else
                {
                    using var bellek = new MemoryStream();
                    await model.Resim.CopyToAsync(bellek);
                    resimVerisi = bellek.ToArray();

                    if (!ResimBasligiUygun(resimVerisi, uzanti))
                    {
                        ModelState.AddModelError(
                            nameof(model.Resim),
                            "Dosyanın içeriği seçilen resim türüyle uyuşmuyor.");
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                await SehirleriDoldur(model.SehirId);
                return View(model);
            }

            var oneri = new YerOnerisi
            {
                SehirId = model.SehirId,
                YerAdi = model.YerAdi.Trim(),
                Aciklama = model.Aciklama.Trim(),
                Adres = model.Adres?.Trim(),
                KullaniciId = kullanici.Id,
                Tarih = DateTime.UtcNow,
                Durum = OneriDurumu.Beklemede
            };

            string? dosyaYolu = null;

            try
            {
                if (resimVerisi != null)
                {
                    var klasor = Path.Combine(
                        _webEnv.ContentRootPath,
                        "App_Data",
                        "YerOnerileri");

                    Directory.CreateDirectory(klasor);

                    var dosyaAdi = Guid.NewGuid().ToString("N") + uzanti;
                    dosyaYolu = Path.Combine(klasor, dosyaAdi);

                    await System.IO.File.WriteAllBytesAsync(
                        dosyaYolu, resimVerisi);

                    // Özel klasördeki dosya adı; herkese açık URL değildir.
                    oneri.ResimUrl = dosyaAdi;
                }

                _db.YerOnerileri.Add(oneri);
                await _db.SaveChangesAsync();
            }
            catch
            {
                // Kayıt başarısızsa yüklenen dosyayı temizle.
                if (dosyaYolu != null &&
                    System.IO.File.Exists(dosyaYolu))
                {
                    System.IO.File.Delete(dosyaYolu);
                }

                throw;
            }

            TempData["Basari"] =
                "Önerin alındı. İncelenip onaylandıktan sonra yayınlanacak.";

            return RedirectToAction(nameof(Create));
        }

        private async Task SehirleriDoldur(int? seciliSehirId = null)
        {
            var sehirler = await _db.Sehirler
                .AsNoTracking()
                .OrderBy(s => s.Adi)
                .ToListAsync();

            ViewBag.Sehirler = new SelectList(
                sehirler, "Id", "Adi", seciliSehirId);
        }

        private static bool ResimBasligiUygun(byte[] veri, string uzanti)
        {
            if (veri.Length < 12)
                return false;

            return uzanti switch
            {
                ".jpg" or ".jpeg" =>
                    veri[0] == 0xFF &&
                    veri[1] == 0xD8 &&
                    veri[2] == 0xFF,

                ".png" => veri.Take(8).SequenceEqual(
                    new byte[]
                    {
                        137, 80, 78, 71, 13, 10, 26, 10
                    }),

                ".gif" =>
                    System.Text.Encoding.ASCII.GetString(veri, 0, 6)
                        is "GIF87a" or "GIF89a",

                ".webp" =>
                    System.Text.Encoding.ASCII.GetString(veri, 0, 4)
                        == "RIFF" &&
                    System.Text.Encoding.ASCII.GetString(veri, 8, 4)
                        == "WEBP",

                _ => false
            };
        }
    }
}