using HayalimdekiGezi.Data;
using HayalimdekiGezi.Models;
using Microsoft.AspNetCore.Authorization; // [Authorize] için şart
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // .AsNoTracking() için şart

namespace HayalimdekiGezi.Controllers
{
    public class SehirController(VeritabaniContext db, IWebHostEnvironment webEnv) : Controller
    {
        private readonly VeritabaniContext _db = db;
        private readonly IWebHostEnvironment _webEnv = webEnv;

        public IActionResult Index()
        {
            var sehirler = _db.Sehirler.ToList();
            return View(sehirler);
        }

        public IActionResult Details(int id)
        {
            var sehir = _db.Sehirler.FirstOrDefault(s => s.Id == id);
            if (sehir == null) return NotFound();

            var oSehreAitBolgeler = _db.Ilceler
                                        .Where(i => i.SehirId == id)
                                        .OrderBy(i => i.IlceAdi)
                                        .ToList();

            ViewBag.Bolgeler = oSehreAitBolgeler;

            var oSehreAitYemekler = _db.Yemekler
                                        .Where(y => y.SehirId == id)
                                        .OrderBy(y => y.YemekAdi)
                                        .ToList();

            ViewBag.Yemekler = oSehreAitYemekler;

            return View(sehir);
        }
                
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var sehir = _db.Sehirler.Find(id);
            if (sehir == null) return NotFound();

            return View(sehir);
        }
               
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Sehir sehir, IFormFile? sehirResmi)
        {
            if (id != sehir.Id) return NotFound();
            if (sehirResmi != null && sehirResmi.Length > 0)
            {
                var uzanti = Path.GetExtension(sehirResmi.FileName).ToLowerInvariant();
                var izinVerilenUzantilar = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                if (!izinVerilenUzantilar.Contains(uzanti))
                {
                    ModelState.AddModelError("sehirResmi", 
                        "Yalnızca resim dosyaları (JPG, JPEG, PNG, GIF, WEBP) yüklenebilir.");                    
                }
                if (sehirResmi.Length > 500 * 1024)
                {
                    ModelState.AddModelError("sehirResmi", "Resim boyutu en fazla 500 KB olabilir");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Eğer yeni bir dosya seçildiyse yükleme işlemini yap
                    if (sehirResmi != null && sehirResmi.Length > 0)
                    {
                        string benzersizIsim = Guid.NewGuid().ToString().Substring(0, 8) + "_" + Path.GetFileName(sehirResmi.FileName);
                        string yuklemeKlasoru = Path.Combine(_webEnv.WebRootPath, "images", "sehirler");
                        string tamDosyaYolu = Path.Combine(yuklemeKlasoru, benzersizIsim);

                        if (!Directory.Exists(yuklemeKlasoru))
                        {
                            Directory.CreateDirectory(yuklemeKlasoru);
                        }

                        using (var stream = new FileStream(tamDosyaYolu, FileMode.Create))
                        {
                            await sehirResmi.CopyToAsync(stream);
                        }

                        // Yeni resmin web yolunu modele ata
                        sehir.ResimUrl = "/images/sehirler/" + benzersizIsim;
                    }
                    else
                    {
                        // Yeni resim seçilmediyse, veritabanındaki mevcut resim yolunu koru
                        var eskiSehir = _db.Sehirler.AsNoTracking().FirstOrDefault(s => s.Id == id);
                        if (eskiSehir != null)
                        {
                            sehir.ResimUrl = string.IsNullOrEmpty(sehir.ResimUrl) ? eskiSehir.ResimUrl : sehir.ResimUrl;
                        }
                    }

                    _db.Update(sehir);
                    _db.Entry(sehir)
                     .Property(s => s.MeshurYemekleri)
                     .IsModified = false; // MeshurYemekleri alanını güncelleme
                    await _db.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_db.Sehirler.Any(e => e.Id == sehir.Id)) return NotFound();
                    else throw;
                }
            }
            return View(sehir);
        }


    }
}