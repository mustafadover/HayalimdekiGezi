using HayalimdekiGezi.Models;
using HayalimdekiGezi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace HayalimdekiGezi.Controllers
{
    public class HomeController : Controller
    {
        private readonly VeritabaniContext _context;

        public HomeController(VeritabaniContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.AnasayfaSehirleri = await _context.Sehirler
                .AsNoTracking()
                .OrderBy(_ => Guid.NewGuid())
                .Take(3)
                .ToListAsync();

            // Ana sayfada sadece fotoğrafı olan yemekler gösterilsin
            ViewBag.AnasayfaYemekleri = await _context.Yemekler
                .AsNoTracking()
                .Where(y => y.ResimUrl != null && y.ResimUrl != "" && !y.ResimUrl.Contains("varsayilan"))
                .OrderBy(_ => Guid.NewGuid())
                .Take(3)
                .ToListAsync();

            return View();
        }

        // Durum kodu sayfası (ör. 404). Program.cs'teki UseStatusCodePagesWithReExecute buraya yönlendirir.
        [Route("Home/Hata/{kod:int}")]
        public IActionResult Hata(int kod)
        {
            Response.StatusCode = kod;
            ViewBag.Kod = kod;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Wikimedia Commons fotoğraflarının yazar ve lisans bilgileri
        public IActionResult GorselKaynaklari()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
