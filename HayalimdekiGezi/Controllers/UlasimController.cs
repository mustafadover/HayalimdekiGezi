using HayalimdekiGezi.Data;
using HayalimdekiGezi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace HayalimdekiGezi.Controllers
{
    public class UlasimController : Controller
    {
        // Merkezi Context'i kullanıyoruz
        private readonly VeritabaniContext _db;

        public UlasimController(VeritabaniContext db)
        {
            _db = db;
        }

        // Rotaları Listeleme
        public IActionResult Index()
        {
            // Sadece aktif olan rotaları getiriyoruz
            var rotalar = _db.Ulasimlar.Where(x => x.IsActive).ToList();
            return View(rotalar);
        }

        // GET: Ulasim/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Ulasim/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Ulasim ulasim)
        {
            if (ModelState.IsValid)
            {
                _db.Ulasimlar.Add(ulasim);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(ulasim);
        }

        // GET: Ulasim/Edit/5
        public IActionResult Edit(int id)
        {
            var ulasim = _db.Ulasimlar.Find(id);
            if (ulasim == null) return NotFound();
            return View(ulasim);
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
            return View(ulasim);
        }

        // Soft Delete İşlemi
        public IActionResult Delete(int id)
        {
            var ulasim = _db.Ulasimlar.Find(id);
            if (ulasim != null)
            {
                ulasim.IsActive = false; // Soft Delete
                _db.Ulasimlar.Update(ulasim);
                _db.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}