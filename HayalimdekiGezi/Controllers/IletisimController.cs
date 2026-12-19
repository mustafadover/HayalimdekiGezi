using HayalimdekiGezi.Data;
using HayalimdekiGezi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;

namespace HayalimdekiGezi.Controllers
{
    // Hakkında sayfası + iletişim formu; gelen mesajlar admin panelinde (Mesajlar) okunur.
    public class IletisimController : Controller
    {
        private readonly VeritabaniContext _db;

        // Basit spam koruması: aynı IP'den 10 dakikada en fazla 3 mesaj
        private static readonly ConcurrentDictionary<string, List<DateTime>> _gonderimler = new();
        private const int AzamiMesaj = 3;
        private static readonly TimeSpan Pencere = TimeSpan.FromMinutes(10);

        public IletisimController(VeritabaniContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new IletisimMesaji());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(IletisimMesaji model, string? webSitesi)
        {
            // Bal tuzağı alanı: gerçek kullanıcı görmez; doluysa bot kabul edilir, sessizce geçilir.
            if (!string.IsNullOrWhiteSpace(webSitesi))
            {
                TempData["IletisimTamam"] = true;
                return RedirectToAction(nameof(Index));
            }

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "bilinmiyor";
            if (!GonderimeIzinVar(ip))
            {
                ModelState.AddModelError("", "Kısa sürede çok fazla mesaj gönderdiniz. Lütfen biraz sonra tekrar deneyin.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _db.IletisimMesajlari.Add(new IletisimMesaji
            {
                AdSoyad = model.AdSoyad.Trim(),
                Eposta = model.Eposta.Trim(),
                Konu = string.IsNullOrWhiteSpace(model.Konu) ? null : model.Konu.Trim(),
                Mesaj = model.Mesaj.Trim(),
                Tarih = DateTime.UtcNow,
                Okundu = false
            });
            await _db.SaveChangesAsync();
            Kaydet(ip);

            TempData["IletisimTamam"] = true;
            return RedirectToAction(nameof(Index));
        }

        // ---- Yönetici ----

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Mesajlar()
        {
            var mesajlar = await _db.IletisimMesajlari
                .AsNoTracking()
                .OrderBy(m => m.Okundu)
                .ThenByDescending(m => m.Tarih)
                .ToListAsync();
            return View(mesajlar);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OkunduYap(int id, bool okundu = true)
        {
            var mesaj = await _db.IletisimMesajlari.FindAsync(id);
            if (mesaj != null)
            {
                mesaj.Okundu = okundu;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Mesajlar));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var mesaj = await _db.IletisimMesajlari.FindAsync(id);
            if (mesaj != null)
            {
                _db.IletisimMesajlari.Remove(mesaj);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Mesajlar));
        }

        private static bool GonderimeIzinVar(string ip)
        {
            var liste = _gonderimler.GetOrAdd(ip, _ => new List<DateTime>());
            lock (liste)
            {
                liste.RemoveAll(t => DateTime.UtcNow - t > Pencere);
                return liste.Count < AzamiMesaj;
            }
        }

        private static void Kaydet(string ip)
        {
            var liste = _gonderimler.GetOrAdd(ip, _ => new List<DateTime>());
            lock (liste)
            {
                liste.Add(DateTime.UtcNow);
            }
        }
    }
}
