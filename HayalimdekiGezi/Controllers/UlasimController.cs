using Microsoft.AspNetCore.Authorization;
using HayalimdekiGezi.Data;
using HayalimdekiGezi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace HayalimdekiGezi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UlasimController : Controller
    {
        // Merkezi Context'i kullanıyoruz
        private readonly VeritabaniContext _db;

        public UlasimController(VeritabaniContext db)
        {
            _db = db;
        }

        // Rotaları Listeleme
        [AllowAnonymous]
        public IActionResult Index()
        {            
                var sorgu = _db.Ulasimlar.AsQueryable();

                if (!User.IsInRole("Admin"))
                {
                    sorgu = sorgu.Where(x => x.IsActive);
                }

                return View(sorgu.ToList());            
        }

        // GET: Ulasim/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Ulasim/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ulasim ulasim, int[] SecilenIlceIds, int[] SecilenYemekIds, string formAksiyonu)
        {
            // 1. ADIM: Sadece Şehir Seçildi ve "Mekanları Getir" butonuna basıldıysa
            if (formAksiyonu == "MekanlariGetir")
            {
                if (!string.IsNullOrEmpty(ulasim.VarisYeri))
                {
                    // Seçilen şehre ait ID'yi buluyoruz
                    var sehir = await _db.Sehirler.FirstOrDefaultAsync(s => s.Adi == ulasim.VarisYeri);
                    if (sehir != null)
                    {
                        // Şehrin ilçelerini ve yemeklerini çekip ViewBag ile modal içine geri gönderiyoruz
                        ViewBag.Ilceler = await _db.Ilceler.Where(i => i.SehirId == sehir.Id).ToListAsync();
                        ViewBag.Yemekler = await _db.Yemekler.Where(y => y.SehirId == sehir.Id).ToListAsync();
                        ViewBag.DinamikPanelAcik = true; // Ön yüzde paneli görünür yapmak için kılavuz
                    }
                }

                // Şehirler dropdown listesini tekrar dolduruyoruz ki form sıfırlanmasın
                ViewBag.Sehirler = new SelectList(await _db.Sehirler.OrderBy(s => s.Adi).ToListAsync(), "Adi", "Adi", ulasim.VarisYeri);
                ViewBag.ModalıAcikTut = true; // Sayfa yenilendiğinde modalın otomatik açılması için ek bilgi

                return View("Index", await _db.Ulasimlar.ToListAsync()); // Index sayfana geri döndürür
            }

            // 2. ADIM: Her şey seçildi ve "Değişiklikleri Veritabanına Kaydet" butonuna basıldıysa (Asıl Kayıt)
            if (ModelState.IsValid)
            {
                _db.Add(ulasim);
                await _db.SaveChangesAsync(); // ulasim.Id oluştu

                // İlçeleri ara tabloya yazma
                if (SecilenIlceIds != null && SecilenIlceIds.Length > 0)
                {
                    foreach (var ilceId in SecilenIlceIds)
                    {
                        await _db.Database.ExecuteSqlRawAsync("INSERT INTO UlasimIlce (UlasimId, IlceId) VALUES ({0}, {1})", ulasim.Id, ilceId);
                    }
                }

                // Yemekleri ara tabloya yazma
                if (SecilenYemekIds != null && SecilenYemekIds.Length > 0)
                {
                    foreach (var yemekId in SecilenYemekIds)
                    {
                        await _db.Database.ExecuteSqlRawAsync("INSERT INTO UlasimYemek (UlasimId, YemekId) VALUES ({0}, {1})", ulasim.Id, yemekId);
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            // Model doğrulaması geçemediyse formu eski verilerle geri yükle
            ViewBag.Sehirler = new SelectList(await _db.Sehirler.OrderBy(s => s.Adi).ToListAsync(), "Adi", "Adi", ulasim.VarisYeri);
            return View("Index", await _db.Ulasimlar.ToListAsync());
        }
        // GET: Ulasim/Edit/5
        // Ayrı bir düzenleme sayfası yok; düzenleme listedeki panelden yapılır.
        public IActionResult Edit(int id)
        {
            return RedirectToAction(nameof(Index));
        }

        // POST: Ulasim/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Ulasim ulasim)
        {
            if (ModelState.IsValid)
            {
                _db.Ulasimlar.Update(ulasim);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            // Doğrulama hatası: olmayan Edit sayfası yerine listeye dön ve hatayı göster
            TempData["UlasimHata"] = "Rota güncellenemedi: " + string.Join(" ",
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ulasim = await _db.Ulasimlar.FindAsync(id);

            if (ulasim == null)
                return NotFound();

            ulasim.IsActive = false;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Pasife alınmış (silinmiş) rotayı yeniden ziyaretçilere açar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Yayinla(int id)
        {
            var ulasim = await _db.Ulasimlar.FindAsync(id);

            if (ulasim == null)
                return NotFound();

            ulasim.IsActive = true;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}