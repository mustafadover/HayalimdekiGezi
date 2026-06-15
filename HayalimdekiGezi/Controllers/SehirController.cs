using Microsoft.AspNetCore.Mvc;
using HayalimdekiGezi.Models;
using System.Linq;

namespace HayalimdekiGezi.Controllers
{
    public class SehirController : Controller
    {
        // 1. DÜZELTME: 'new' anahtar kelimelerini kaldırdık. 
        // Nesneler tamamen Dependency Injection (Constructor) üzerinden gelecek.
        private readonly SehirContext dbsehir;
        private readonly IlceContext db;

        public SehirController(SehirContext sehirContext, IlceContext ilceContext)
        {
            dbsehir = sehirContext;
            db = ilceContext;
        }

        // 2. DÜZELTME: /Sehir adresine girildiğinde 404 vermemesi için Index metodunu ekledik.
        // Bu metot şehir kartlarının listelendiği ana sayfayı açar.
        public IActionResult Index()
        {
            var sehirler = dbsehir.Sehirler.ToList();
            return View(sehirler);
        }

        // GET: Sehir/Details/1
        public IActionResult Details(int id)
        {
            // 1. İlgili şehri buluyoruz
            var sehir = dbsehir.Sehirler.FirstOrDefault(s => s.Id == id);
            if (sehir == null)
            {
                return NotFound();
            }

            // 2. O şehre bağlı olan tüm bölgeleri/ilçeleri IlceContext üzerinden filtreleyerek çekiyoruz
            var oSehreAitBolgeler = db.Ilceler
                                        .Where(i => i.SehirId == id)
                                        .OrderBy(i => i.IlceAdi)
                                        .ToList();

            // 3. Çektiğimiz bölgeleri dinamik olarak sayfaya taşımak için ViewBag'e koyuyoruz
            ViewBag.Bolgeler = oSehreAitBolgeler;

            return View(sehir);
        }
    }
}