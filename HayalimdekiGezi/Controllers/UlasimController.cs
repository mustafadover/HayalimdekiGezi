using Microsoft.AspNetCore.Mvc;
using HayalimdekiGezi.Models;
using System.Linq;

namespace HayalimdekiGezi.Controllers
{
    public class UlasimController : Controller
    {        
        // Kullanıcıların Rotaları Göreceği Ana Sayfa
        public IActionResult Index()
        {
            using (var dbUlasim = new UlasimContext())
            {
                // Sadece aktif olan rotaları getiriyoruz
                var rotalar = dbUlasim.Ulasimlar.Where(x => x.IsActive).ToList();
                return View(rotalar);
            }
        }

        // GET: Ulasim/Create
        // Adminin yeni rota ekleme sayfasını açar
        public IActionResult Create()
        {
            return View();
        }

        // POST: Ulasim/Create
        // Formdan gelen verileri yakalar ve veritabanına kaydeder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Ulasim ulasim)
        {
            if (ModelState.IsValid)
            {
                using (var dbUlasim = new UlasimContext())
                {
                    dbUlasim.Ulasimlar.Add(ulasim);
                    dbUlasim.SaveChanges();
                }
                return RedirectToAction(nameof(Index)); // Kayıt bitince listeye döner
            }

            // Eğer doğrulama başarısız olursa, sayfayı mevcut verilerle listeler
            using (var dbUlasim = new UlasimContext())
            {
                var rotalar = dbUlasim.Ulasimlar.Where(x => x.IsActive).ToList();
                return View("Index", rotalar);
            }
             
        }
    }
}