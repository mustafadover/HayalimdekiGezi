using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; 
using HayalimdekiGezi.Models; 
using System.Linq;

namespace HayalimdekiGezi.Controllers
{
    public class IlceController : Controller
    {
        private readonly IlceContext db = new IlceContext();
        private SehirContext dbsehir = new SehirContext();

        public IlceController(IlceContext IlceContext, SehirContext SehirContext)         
        {
            db = IlceContext;
            dbsehir = SehirContext;
        }
        // GET: IlceController
        public ActionResult Index()
        {
            return View(db.Ilceler.ToList()); 
        }

        // GET: IlceController/Details/5
        public ActionResult Details(int id)
        {
            return View(db.Ilceler.Find(id));
        }

        // GET: IlceController/Create
        public IActionResult Create()
        {
            var sehirListesi = dbsehir.Sehirler.OrderBy(s=> s.Adi).ToList();
            ViewBag.Sehirler = new SelectList(sehirListesi, "Id", "Adi");

            return View();
        }

        // POST: IlceController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Ilce ilce)
        {
            if (ilce.SehirId > 0 && !string.IsNullOrEmpty(ilce.IlceAdi))
            {
                var sonEklenenLokasyon = db.Ilceler
                    .Where(x => x.SehirId == ilce.SehirId )
                    .OrderByDescending(x => x.IlceKodu)
                    .FirstOrDefault();

                if (sonEklenenLokasyon != null)
                {
                    // Eğer şehirde daha önce bölge varsa, onun kodunu 1 artırıyoruz
                    ilce.IlceKodu = sonEklenenLokasyon.IlceKodu + 1;
                }
                else 
                {
                    // Eğer o şehre İLK DEFA bir bölge ekleniyorsa, o şehre özel bir başlangıç kodu veriyoruz (Örn: Adana için 1001, Ankara için 6001 gibi)
                    ilce.IlceKodu = (ilce.SehirId * 1000) + 1;
                }

                // Hata durumunda dropdown listesini yeniden yükle
                db.Ilceler.Add(ilce);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            var sehirListesi = dbsehir.Sehirler.OrderBy(s => s.Adi).ToList();
            ViewBag.Sehirler = new SelectList(sehirListesi, "Id", "Adi", ilce.SehirId);

            return View(ilce);
        }

        // GET: IlceController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(db.Ilceler.Find(id));
        }

        // POST: IlceController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Ilce ilce)
        {
            try
            {
                db.Ilceler.Update(ilce);
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Bölge ekleme işlemi sırasında bir hata oluştu!");
            }
            return View(ilce);
        }

        // GET: IlceController/Delete/5
        public ActionResult Delete(int id)
        {
            return View(db.Ilceler.Find(id));
        }

        // POST: IlceController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Ilce ilce)
        {
            try
            {
                db.Ilceler.Remove(ilce);
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(ilce);
            }
        }
    }
}
