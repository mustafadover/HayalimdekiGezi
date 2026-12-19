using HayalimdekiGezi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Xml;

namespace HayalimdekiGezi.Controllers
{
    // Arama motorları için site haritası (Google Search Console'a /sitemap.xml olarak verilir).
    // Herkese açık sayfaları listeler: ana sayfalar, 81 şehir ve tüm gezilecek yerler.
    public class SitemapController : Controller
    {
        private readonly VeritabaniContext _db;

        public SitemapController(VeritabaniContext db)
        {
            _db = db;
        }

        [HttpGet("/sitemap.xml")]
        [ResponseCache(Duration = 3600)]
        public async Task<IActionResult> Index()
        {
            var kok = $"{Request.Scheme}://{Request.Host}";

            var adresler = new List<(string Yol, string Siklik, string Oncelik)>
            {
                ("/", "weekly", "1.0"),
                ("/Sehir", "weekly", "0.9"),
                ("/Yemek", "weekly", "0.9"),
                ("/Ilce", "weekly", "0.8"),
                ("/Ulasim", "monthly", "0.7"),
                ("/Iletisim", "yearly", "0.3"),
                ("/Home/GorselKaynaklari", "yearly", "0.2"),
                ("/Home/Privacy", "yearly", "0.2"),
            };

            var sehirIdleri = await _db.Sehirler.AsNoTracking().OrderBy(s => s.Id).Select(s => s.Id).ToListAsync();
            adresler.AddRange(sehirIdleri.Select(id => ($"/Sehir/Details/{id}", "monthly", "0.8")));

            var yerIdleri = await _db.Ilceler.AsNoTracking().OrderBy(i => i.Id).Select(i => i.Id).ToListAsync();
            adresler.AddRange(yerIdleri.Select(id => ($"/Ilce/Details/{id}", "monthly", "0.6")));

            var ayar = new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true, Async = true };
            using var akis = new MemoryStream();
            await using (var yazici = XmlWriter.Create(akis, ayar))
            {
                await yazici.WriteStartDocumentAsync();
                yazici.WriteStartElement("urlset", "http://www.sitemaps.org/schemas/sitemap/0.9");
                foreach (var (yol, siklik, oncelik) in adresler)
                {
                    yazici.WriteStartElement("url");
                    yazici.WriteElementString("loc", kok + yol);
                    yazici.WriteElementString("changefreq", siklik);
                    yazici.WriteElementString("priority", oncelik);
                    yazici.WriteEndElement();
                }
                yazici.WriteEndElement();
                await yazici.WriteEndDocumentAsync();
            }

            return File(akis.ToArray(), "application/xml; charset=utf-8");
        }

        // Arama motorlarına hangi sayfaları taramaları gerektiğini söyler.
        [HttpGet("/robots.txt")]
        public IActionResult Robots()
        {
            var kok = $"{Request.Scheme}://{Request.Host}";
            var metin = new StringBuilder()
                .AppendLine("User-agent: *")
                .AppendLine("Disallow: /Hesap/")
                .AppendLine("Disallow: /Rota/Planlarim")
                .AppendLine("Disallow: /YerOnerisi/")
                .AppendLine("Allow: /")
                .AppendLine()
                .AppendLine($"Sitemap: {kok}/sitemap.xml")
                .ToString();
            return Content(metin, "text/plain; charset=utf-8");
        }
    }
}
