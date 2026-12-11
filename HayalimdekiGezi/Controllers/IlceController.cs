using HayalimdekiGezi.Data;
using HayalimdekiGezi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace HayalimdekiGezi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class IlceController : Controller
    {
        // Tek bir context referansı yeterli
        private readonly VeritabaniContext _db;

        // Dependency Injection ile context'i alıyoruz
        public IlceController(VeritabaniContext db)
        {
            _db = db;
        }

        private const int SayfaBoyutu = 25;

        // Sunucu tarafı sayfalama: 1.358 kaydın hepsini tek seferde göndermek yerine
        // arama/şehir filtresiyle 25'er kayıt listelenir.
        [AllowAnonymous]
        public IActionResult Index(string? q, int? sehirId, int sayfa = 1)
        {
            var sorgu = _db.Ilceler.AsNoTracking().Include(i => i.Sehir).AsQueryable();

            if (sehirId is > 0)
                sorgu = sorgu.Where(i => i.SehirId == sehirId);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var aranan = q.Trim();
                sorgu = sorgu.Where(i => (i.IlceAdi != null && i.IlceAdi.Contains(aranan))
                                      || (i.Aciklama != null && i.Aciklama.Contains(aranan))
                                      || (i.Sehir != null && i.Sehir.Adi != null && i.Sehir.Adi.Contains(aranan)));
            }

            var toplam = sorgu.Count();
            var sayfaSayisi = Math.Max(1, (int)Math.Ceiling(toplam / (double)SayfaBoyutu));
            sayfa = Math.Clamp(sayfa, 1, sayfaSayisi);

            var ilceler = sorgu
                .OrderBy(i => i.Sehir!.Adi)
                .ThenBy(i => i.IlceAdi)
                .Skip((sayfa - 1) * SayfaBoyutu)
                .Take(SayfaBoyutu)
                .ToList();

            ViewBag.Q = q;
            ViewBag.SehirId = sehirId;
            ViewBag.Sayfa = sayfa;
            ViewBag.SayfaSayisi = sayfaSayisi;
            ViewBag.Toplam = toplam;
            ViewBag.SehirSecenekleri = new SelectList(_db.Sehirler.AsNoTracking().OrderBy(s => s.Adi).ToList(), "Id", "Adi", sehirId);

            return View(ilceler);
        }

        [AllowAnonymous]
        public IActionResult Details(int id)
        {
            // .Include kullanarak ilçeyle birlikte şehir tablosunu da bağlıyoruz
            var ilce = _db.Ilceler
                .Include(i => i.Sehir)
                .FirstOrDefault(i => i.Id == id);

            if (ilce == null) return NotFound();
            return View(ilce);
        }

        public IActionResult Create()
        {
            // Tek bir context üzerinden tüm listelere erişiyoruz
            var sehirListesi = _db.Sehirler.OrderBy(s => s.Adi).ToList();
            ViewBag.Sehirler = new SelectList(sehirListesi, "Id", "Adi");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Ilce ilce)
        {
            if (ilce.Enlem.HasValue != ilce.Boylam.HasValue)
            {
                ModelState.AddModelError(string.Empty, "Konumu haritadan yeniden seçiniz.");
            }

            if (ModelState.IsValid)
            {
                var sonEklenenLokasyon = _db.Ilceler
                    .Where(x => x.SehirId == ilce.SehirId)
                    .OrderByDescending(x => x.IlceKodu)
                    .FirstOrDefault();

                ilce.IlceKodu = (sonEklenenLokasyon != null) ? sonEklenenLokasyon.IlceKodu + 1 : (ilce.SehirId * 1000) + 1;

                _db.Ilceler.Add(ilce);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Sehirler = new SelectList(_db.Sehirler.OrderBy(s => s.Adi).ToList(), "Id", "Adi", ilce.SehirId);
            return View(ilce);
        }

        public IActionResult Edit(int id)
        {
            var ilce = _db.Ilceler.Find(id);
            if (ilce == null) return NotFound();

            // Edit sayfasında şehir seçimi için yine ViewBag doldurmalısın
            ViewBag.Sehirler = new SelectList(_db.Sehirler.OrderBy(s => s.Adi).ToList(), "Id", "Adi", ilce.SehirId);
            return View(ilce);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Ilce ilce)
        {
            if (id != ilce.Id)
                return NotFound();

            var mevcut = _db.Ilceler.Find(id);

            if (mevcut == null)
                return NotFound();

            if (ilce.Enlem.HasValue != ilce.Boylam.HasValue)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Konumu haritadan yeniden seçiniz.");
            }

            if (ModelState.IsValid)
            {
                mevcut.IlceAdi = ilce.IlceAdi;
                mevcut.Aciklama = ilce.Aciklama;
                mevcut.Adres = ilce.Adres;
                mevcut.Enlem = ilce.Enlem;
                mevcut.Boylam = ilce.Boylam;

                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Sehirler = new SelectList(
                _db.Sehirler.OrderBy(s => s.Adi).ToList(),
                "Id", "Adi", mevcut.SehirId);

            return View(ilce);
        }

        public IActionResult Delete(int id)
        {
            var ilce = _db.Ilceler.Find(id);
            return (ilce == null) ? NotFound() : View(ilce);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Ilce ilce)
        {
            var silinecekIlce = _db.Ilceler.Find(id);
            if (silinecekIlce != null)
            {
                _db.Ilceler.Remove(silinecekIlce);
                _db.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}