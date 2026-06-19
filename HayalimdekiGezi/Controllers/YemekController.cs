using HayalimdekiGezi.Data;
using HayalimdekiGezi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HayalimdekiGezi.Controllers
{
    // Primary Constructor'a webEnv parametresini de ekledik
    public class YemekController(VeritabaniContext db, IWebHostEnvironment webEnv) : Controller
    {
        private readonly VeritabaniContext _db = db;
        private readonly IWebHostEnvironment _webEnv = webEnv; // Dosya yolu için şart

        public IActionResult Index()
        {
            var yemekler = _db.Yemekler.Include(y => y.Sehir).ToList();
            return View(yemekler);
        }

        [Authorize]
        public IActionResult Create()
        {
            ViewBag.Sehirler = new SelectList(_db.Sehirler.OrderBy(s => s.Adi), "Id", "Adi");
            return View();
        }

        // POST: Yemek Ekleme ve Dosya Yükleme İşlemi
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Yemek yemek, IFormFile? yemekResmi)
        {
            if (ModelState.IsValid)
            {
                // Kullanıcı bir dosya seçtiyse yükleme işlemlerini başlat
                if (yemekResmi != null && yemekResmi.Length > 0)
                {
                    // 1. Benzersiz bir dosya adı oluşturuyoruz (Örn: a5f12-kebap.jpg)
                    string benzersizIsim = Guid.NewGuid().ToString().Substring(0, 8) + "_" + Path.GetFileName(yemekResmi.FileName);

                    // 2. Dosyanın kaydedileceği fiziksel klasör yolunu ekiyoruz
                    string yuklemeKlasoru = Path.Combine(_webEnv.WebRootPath, "images", "yemekler");
                    string tamDosyaYolu = Path.Combine(yuklemeKlasoru, benzersizIsim);

                    // 3. Klasör fiziksel olarak yoksa oluştur
                    if (!Directory.Exists(yuklemeKlasoru))
                    {
                        Directory.CreateDirectory(yuklemeKlasoru);
                    }

                    // 4. Dosyayı klasöre akış (Stream) ile yazıyoruz
                    using (var stream = new FileStream(tamDosyaYolu, FileMode.Create))
                    {
                        await yemekResmi.CopyToAsync(stream);
                    }

                    // 5. Veritabanına kaydedilecek olan web yolunu modele atıyoruz
                    yemek.ResimUrl = "/images/yemekler/" + benzersizIsim;
                }
                else
                {
                    // Eğer resim seçilmediyse varsayılan görseli ata
                    yemek.ResimUrl = "/images/yemekler/varsayilan.jpg";
                }

                _db.Yemekler.Add(yemek);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Sehirler = new SelectList(_db.Sehirler.OrderBy(s => s.Adi), "Id", "Adi", yemek.SehirId);
            return View(yemek);
        }

        // ========================================================
        // EDIT (DÜZENLEME) İŞLEMLERİ
        // ========================================================

        // GET: Yemek/Edit/5
        [Authorize]
        public IActionResult Edit(int id)
        {
            var yemek = _db.Yemekler.Find(id);
            if (yemek == null)
            {
                return NotFound();
            }

            // Şehir listesini doldururken mevcut yemeğin şehrini seçili getiriyoruz
            ViewBag.Sehirler = new SelectList(_db.Sehirler.OrderBy(s => s.Adi), "Id", "Adi", yemek.SehirId);
            return View(yemek);
        }

        // POST: Yemek/Edit/5
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Yemek yemek, IFormFile? yemekResmi)
        {
            if (id != yemek.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Eğer kullanıcı yeni bir resim dosyası seçtiyse
                    if (yemekResmi != null && yemekResmi.Length > 0)
                    {
                        // 1. Yeni resim için benzersiz isim oluştur
                        string benzersizIsim = Guid.NewGuid().ToString().Substring(0, 8) + "_" + Path.GetFileName(yemekResmi.FileName);
                        string yuklemeKlasoru = Path.Combine(_webEnv.WebRootPath, "images", "yemekler");
                        string tamDosyaYolu = Path.Combine(yuklemeKlasoru, benzersizIsim);

                        // 2. Klasör yoksa oluştur
                        if (!Directory.Exists(yuklemeKlasoru))
                        {
                            Directory.CreateDirectory(yuklemeKlasoru);
                        }

                        // 3. Yeni resmi fiziksel olarak kaydet
                        using (var stream = new FileStream(tamDosyaYolu, FileMode.Create))
                        {
                            await yemekResmi.CopyToAsync(stream);
                        }

                        // 4. İsteğe bağlı: Eski resmi klasörden fiziksel olarak temizleme (Örn: eski resim varsayilan.jpg değilse)
                        if (!string.IsNullOrEmpty(yemek.ResimUrl) && !yemek.ResimUrl.Contains("varsayilan.jpg"))
                        {
                            string eskiDosyaYolu = Path.Combine(_webEnv.WebRootPath, yemek.ResimUrl.TrimStart('/'));
                            if (System.IO.File.Exists(eskiDosyaYolu))
                            {
                                System.IO.File.Delete(eskiDosyaYolu);
                            }
                        }

                        // 5. Yeni resim yolunu modele ata
                        yemek.ResimUrl = "/images/yemekler/" + benzersizIsim;
                    }
                    else
                    {
                        // Kullanıcı yeni resim SEÇMEDİYSE: Veritabanındaki mevcut resim yolunu koru
                        // Bu işlem EF'in takip ettiği kayıtlarda ResimUrl'in ezilmesini önler
                        _db.Entry(yemek).Property(x => x.ResimUrl).IsModified = false;
                    }

                    _db.Yemekler.Update(yemek);
                    await _db.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_db.Yemekler.Any(e => e.Id == yemek.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewBag.Sehirler = new SelectList(_db.Sehirler.OrderBy(s => s.Adi), "Id", "Adi", yemek.SehirId);
            return View(yemek);
        }

        [Authorize]
        public IActionResult Delete(int id)
        {
            var yemek = _db.Yemekler.Find(id);
            if (yemek != null)
            {
                // (İsteğe bağlı) Silinen yemeğin resmini wwwroot altından da fiziksel olarak silebiliriz.
                _db.Yemekler.Remove(yemek);
                _db.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}