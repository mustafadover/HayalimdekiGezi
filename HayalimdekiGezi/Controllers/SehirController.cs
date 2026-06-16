using HayalimdekiGezi.Data;
using HayalimdekiGezi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace HayalimdekiGezi.Controllers
{
    public class SehirController(VeritabaniContext db) : Controller
    {        
        private readonly VeritabaniContext _db = db;

       
        public IActionResult Index()
        {
            var sehirler = _db.Sehirler.ToList();
            return View(sehirler);
        }

        public IActionResult Details(int id)
        {
            // Şehri bul
            var sehir = _db.Sehirler.FirstOrDefault(s => s.Id == id);
            if (sehir == null) return NotFound();

            // O şehre ait ilçeleri, aynı context üzerinden çekiyoruz
            var oSehreAitBolgeler = _db.Ilceler
                                        .Where(i => i.SehirId == id)
                                        .OrderBy(i => i.IlceAdi)
                                        .ToList();

            ViewBag.Bolgeler = oSehreAitBolgeler;

            return View(sehir);
        }
    }
}