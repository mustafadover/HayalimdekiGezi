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

            ViewBag.AnasayfaYemekleri = await _context.Yemekler
                .AsNoTracking()
                .OrderBy(_ => Guid.NewGuid())
                .Take(3)
                .ToListAsync();

            return View();
        }

        public IActionResult Privacy()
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
