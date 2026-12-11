using Microsoft.Extensions.Caching.Memory;
using HayalimdekiGezi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Net.Http.Json;
using System.Text.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Globalization;
using HayalimdekiGezi.Models;
using HayalimdekiGezi.ViewModels;

namespace HayalimdekiGezi.Controllers
{
    // Sınıf düzeyinde [AllowAnonymous] yok: aksi halde işlemlerdeki [Authorize] etiketleri geçersiz kalıyordu.
    // Herkese açık işlemler (Index, Hesapla, YerAra, Paylasim) ayrıca [AllowAnonymous] ile işaretli.
    public class RotaController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly VeritabaniContext _db;

        public RotaController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            VeritabaniContext db)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _db = db;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        [EnableRateLimiting("RotaServisi")]
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Hesapla(
            double? kalkisEnlem,
            double? kalkisBoylam,
            double? varisEnlem,
            double? varisBoylam,
            CancellationToken cancellationToken,
            int? durakId = null,
            [FromQuery] int[]? durakIds = null)
        {
            if (!ModelState.IsValid ||
                !KonumGecerli(kalkisEnlem, kalkisBoylam) ||
                !KonumGecerli(varisEnlem, varisBoylam))
            {
                return BadRequest(new
                {
                    mesaj = "Geçerli kalkış ve varış konumlarını seçiniz."
                });
            }

            var apiKey = _configuration["OpenRouteService:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return StatusCode(500, new
                {
                    mesaj = "Rota servisi API anahtarı bulunamadı."
                });
            }

            if (durakId.HasValue && durakIds is { Length: > 0 })
                return BadRequest(new { mesaj = "Tek durak veya durak listesi gönderiniz." });

            var seciliIds = durakIds ?? (durakId.HasValue ? new[] { durakId.Value } : Array.Empty<int>());
            if (seciliIds.Length > 5 || seciliIds.Any(id => id <= 0) ||
                seciliIds.Distinct().Count() != seciliIds.Length)
                return BadRequest(new { mesaj = "En fazla 5 farklı, geçerli durak seçebilirsiniz." });

            // Konumları veritabanından al; istemcinin gönderdiği durak sırasını koru.
            var koordinatlar = new List<double[]>
            {
                new[] { kalkisBoylam!.Value, kalkisEnlem!.Value }
            };
            if (seciliIds.Length > 0)
            {
                var duraklar = await _db.Ilceler.AsNoTracking()
                    .Where(i => seciliIds.Contains(i.Id))
                    .Select(i => new { i.Id, i.Enlem, i.Boylam })
                    .ToDictionaryAsync(i => i.Id, cancellationToken);
                foreach (var id in seciliIds)
                {
                    if (!duraklar.TryGetValue(id, out var durak) || !KonumGecerli(durak.Enlem, durak.Boylam))
                        return BadRequest(new { mesaj = "Seçilen duraklardan birinin geçerli konumu bulunamadı." });
                    koordinatlar.Add(new[] { durak.Boylam!.Value, durak.Enlem!.Value });
                }
            }
            koordinatlar.Add(new[] { varisBoylam!.Value, varisEnlem!.Value });

            using var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(30);

            using var istek = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.heigit.org/openrouteservice/v2/directions/driving-car/geojson");

            istek.Headers.TryAddWithoutValidation("Authorization", apiKey.Trim());

            // Servis koordinatları BOYLAM, ENLEM sırasıyla bekler.
            istek.Content = JsonContent.Create(new
            {
                coordinates = koordinatlar,
                instructions = false
            });

            try
            {
                using var cevap = await client.SendAsync(
                    istek, cancellationToken);

                if (!cevap.IsSuccessStatusCode)
                {
                    var kod = (int)cevap.StatusCode;

                    var mesaj = kod switch
                    {
                        401 or 403 => "Rota servisi API anahtarını veya erişim iznini kontrol ediniz.",
                        429 => "Rota servisi kullanım sınırına ulaşıldı. Bir süre sonra tekrar deneyiniz.",
                        400 or 404 => "Rota bulunamadı veya servis adresi isteği karşılamadı.",
                        _ => "Rota servisi şu anda yanıt veremiyor."
                    };

                    return StatusCode(502, new
                    {
                        mesaj,
                        servisDurumKodu = kod
                    });
                }

                using var akis = await cevap.Content.ReadAsStreamAsync(
                    cancellationToken);

                using var belge = await JsonDocument.ParseAsync(
                    akis, cancellationToken: cancellationToken);

                var rotalar = belge.RootElement.GetProperty("features");

                if (rotalar.GetArrayLength() == 0)
                {
                    return BadRequest(new
                    {
                        mesaj = "Seçilen noktalar arasında araç rotası bulunamadı."
                    });
                }

                var rota = rotalar[0];
                var ozet = rota.GetProperty("properties")
                               .GetProperty("summary");

                var geometri = rota.GetProperty("geometry");
                // Durak önizlemesinde yalnızca yeni güzergâh ve özeti gerekir.
                if (seciliIds.Length > 0)
                    return Json(new {
                        durakId,
                        durakIds = seciliIds,
                        mesafeKm = ozet.GetProperty("distance").GetDouble() / 1000,
                        sureDakika = ozet.GetProperty("duration").GetDouble() / 60,
                        geometri = geometri.Clone()
                    });

                var cizgi = geometri.GetProperty("coordinates").EnumerateArray()
                    .Select(p => (Boylam: p[0].GetDouble(), Enlem: p[1].GetDouble()))
                    .ToArray();

                var yerler = await _db.Ilceler.AsNoTracking()
                    .Where(i => i.Enlem != null && i.Boylam != null)
                    .Select(i => new {
                        i.Id, i.IlceAdi, i.Enlem, i.Boylam,
                        SehirAdi = i.Sehir != null ? i.Sehir.Adi : ""
                    }).ToListAsync(cancellationToken);

                // Yaklaşık kuş uçuşu yakınlık; araçla sapma mesafesi değildir.
                var yakinYerler = yerler
                    .Where(i => KonumGecerli(i.Enlem, i.Boylam))
                    .Select(i => new {
                        Yer = i,
                        Yakinlik = RotayaYakinlik(i.Enlem!.Value, i.Boylam!.Value, cizgi)
                    })
                    .Where(i => i.Yakinlik.MesafeKm <= 20)
                    .OrderBy(i => i.Yakinlik.MesafeKm)
                    .Take(20)
                    .OrderBy(i => i.Yakinlik.Sira)
                    .Select(i => new {
                        id = i.Yer.Id,
                        ad = i.Yer.IlceAdi,
                        sehir = i.Yer.SehirAdi,
                        enlem = i.Yer.Enlem,
                        boylam = i.Yer.Boylam,
                        yakinlikKm = Math.Round(i.Yakinlik.MesafeKm, 1),
                        detayUrl = Url.Action("Details", "Ilce", new { id = i.Yer.Id })
                    }).ToArray();

                return Json(new
                {
                    yakinYerler,
                    mesafeKm = ozet.GetProperty("distance").GetDouble() / 1000,
                    sureDakika = ozet.GetProperty("duration").GetDouble() / 60,
                    geometri = rota.GetProperty("geometry").Clone()
                });
            }
            catch (OperationCanceledException)
                when (!cancellationToken.IsCancellationRequested)
            {
                return StatusCode(504, new
                {
                    mesaj = "Rota hesaplama zaman aşımına uğradı. Tekrar deneyiniz."
                });
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, new
                {
                    mesaj = "Rota servisine bağlanılamadı."
                });
            }
            catch (JsonException)
            {
                return StatusCode(502, new
                {
                    mesaj = "Rota servisinden beklenen veri alınamadı."
                });
            }
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Planlarim(CancellationToken cancellationToken)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(kullaniciId)) return Challenge();

            var planlar = await _db.RotaPlanlari.AsNoTracking()
                .Where(p => p.KullaniciId == kullaniciId)
                .OrderByDescending(p => p.GuncellenmeTarihi)
                .ToListAsync(cancellationToken);

            var tumDurakIds = planlar
                .SelectMany(p => JsonSerializer.Deserialize<int[]>(p.DurakIdleriJson) ?? Array.Empty<int>())
                .Distinct().ToArray();
            var durakAdlari = await _db.Ilceler.AsNoTracking()
                .Where(i => tumDurakIds.Contains(i.Id))
                .ToDictionaryAsync(i => i.Id, i => i.IlceAdi ?? "Gezilecek yer", cancellationToken);

            var satirlar = planlar.Select(p => new RotaPlanSatiriVm
            {
                Id = p.Id,
                Baslik = p.Baslik,
                KalkisAdi = p.KalkisAdi,
                VarisAdi = p.VarisAdi,
                DurakAdlari = (JsonSerializer.Deserialize<int[]>(p.DurakIdleriJson) ?? Array.Empty<int>())
                    .Select(id => durakAdlari.TryGetValue(id, out var ad) ? ad : "Kayıtlı yer bulunamadı")
                    .ToList(),
                PaylasimaAcik = p.PaylasimaAcik,
                PaylasimUrl = p.PaylasimaAcik && !string.IsNullOrWhiteSpace(p.PaylasimKodu)
                    ? Url.Action(nameof(Paylasim), "Rota", new { kod = p.PaylasimKodu }, Request.Scheme)
                    : null,
                DetayUrl = Url.Action(nameof(PlanDetay), "Rota", new { id = p.Id }) ?? "#",
                GuncellenmeTarihi = p.GuncellenmeTarihi
            }).ToList();

            return View(satirlar);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kaydet([FromForm] RotaPlanKaydetVm model, CancellationToken cancellationToken)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(kullaniciId)) return Unauthorized(new { mesaj = "Oturum açmanız gerekiyor." });
            if (!ModelState.IsValid ||
                !double.TryParse(model.KalkisEnlem, NumberStyles.Float, CultureInfo.InvariantCulture, out var kalkisEnlem) ||
                !double.TryParse(model.KalkisBoylam, NumberStyles.Float, CultureInfo.InvariantCulture, out var kalkisBoylam) ||
                !double.TryParse(model.VarisEnlem, NumberStyles.Float, CultureInfo.InvariantCulture, out var varisEnlem) ||
                !double.TryParse(model.VarisBoylam, NumberStyles.Float, CultureInfo.InvariantCulture, out var varisBoylam) ||
                !KonumGecerli(kalkisEnlem, kalkisBoylam) || !KonumGecerli(varisEnlem, varisBoylam))
                return BadRequest(new { mesaj = "Plan bilgileri veya konumlar geçersiz." });

            var ids = model.DurakIds ?? Array.Empty<int>();
            if (ids.Length > 5 || ids.Any(id => id <= 0) || ids.Distinct().Count() != ids.Length)
                return BadRequest(new { mesaj = "En fazla 5 farklı durak kaydedilebilir." });

            if (ids.Length > 0)
            {
                var bulunanlar = await _db.Ilceler.AsNoTracking().Where(i => ids.Contains(i.Id))
                    .Select(i => new { i.Id, i.Enlem, i.Boylam }).ToDictionaryAsync(i => i.Id, cancellationToken);
                if (bulunanlar.Count != ids.Length || ids.Any(id =>
                    !bulunanlar.TryGetValue(id, out var yer) || !KonumGecerli(yer.Enlem, yer.Boylam)))
                    return BadRequest(new { mesaj = "Duraklardan birinin geçerli kayıtlı koordinatı yok." });
            }

            var baslik = model.Baslik.Trim();
            if (string.IsNullOrWhiteSpace(baslik)) return BadRequest(new { mesaj = "Plan adı boş olamaz." });
            var simdi = DateTime.UtcNow;
            var plan = new RotaPlani
            {
                KullaniciId = kullaniciId,
                Baslik = baslik,
                KalkisAdi = model.KalkisAdi.Trim(),
                KalkisEnlem = kalkisEnlem,
                KalkisBoylam = kalkisBoylam,
                VarisAdi = model.VarisAdi.Trim(),
                VarisEnlem = varisEnlem,
                VarisBoylam = varisBoylam,
                DurakIdleriJson = JsonSerializer.Serialize(ids),
                PaylasimaAcik = false,
                OlusturulmaTarihi = simdi,
                GuncellenmeTarihi = simdi
            };
            _db.RotaPlanlari.Add(plan);
            await _db.SaveChangesAsync(cancellationToken);
            return Json(new { mesaj = "Planın hesabına özel olarak kaydedildi.", url = Url.Action(nameof(Planlarim), "Rota") });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Paylas(int id, bool paylas, CancellationToken cancellationToken)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var plan = await _db.RotaPlanlari.FirstOrDefaultAsync(
                p => p.Id == id && p.KullaniciId == kullaniciId, cancellationToken);
            if (plan == null) return NotFound();

            plan.PaylasimaAcik = paylas;
            plan.PaylasimKodu = paylas
                ? (plan.PaylasimKodu ?? Convert.ToHexString(RandomNumberGenerator.GetBytes(24)).ToLowerInvariant())
                : null;
            plan.GuncellenmeTarihi = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);
            return RedirectToAction(nameof(Planlarim));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id, CancellationToken cancellationToken)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var plan = await _db.RotaPlanlari.FirstOrDefaultAsync(
                p => p.Id == id && p.KullaniciId == kullaniciId, cancellationToken);
            if (plan == null) return NotFound();
            _db.RotaPlanlari.Remove(plan);
            await _db.SaveChangesAsync(cancellationToken);
            return RedirectToAction(nameof(Planlarim));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> PlanDetay(int id, CancellationToken cancellationToken)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var plan = await _db.RotaPlanlari.AsNoTracking().FirstOrDefaultAsync(
                p => p.Id == id && p.KullaniciId == kullaniciId, cancellationToken);
            if (plan == null) return NotFound();
            var ids = JsonSerializer.Deserialize<int[]>(plan.DurakIdleriJson) ?? Array.Empty<int>();
            var adlar = await _db.Ilceler.AsNoTracking().Where(i => ids.Contains(i.Id))
                .ToDictionaryAsync(i => i.Id, i => i.IlceAdi ?? "Gezilecek yer", cancellationToken);
            return View("Paylasim", new PaylasilanRotaVm
            {
                Baslik = plan.Baslik,
                KalkisAdi = plan.KalkisAdi,
                VarisAdi = plan.VarisAdi,
                DurakAdlari = ids.Select(id => adlar.TryGetValue(id, out var ad) ? ad : "Kayıtlı yer bulunamadı").ToList(),
                DurakIds = ids,
                Paylasilan = false,
                KalkisEnlem = plan.KalkisEnlem,
                KalkisBoylam = plan.KalkisBoylam,
                VarisEnlem = plan.VarisEnlem,
                VarisBoylam = plan.VarisBoylam
            });
        }

        [AllowAnonymous]
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Paylasim(string kod, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(kod) || kod.Length != 48) return NotFound();
            var plan = await _db.RotaPlanlari.AsNoTracking().FirstOrDefaultAsync(
                p => p.PaylasimaAcik && p.PaylasimKodu == kod, cancellationToken);
            if (plan == null) return NotFound();
            Response.Headers["X-Robots-Tag"] = "noindex, nofollow";

            var ids = JsonSerializer.Deserialize<int[]>(plan.DurakIdleriJson) ?? Array.Empty<int>();
            var adlar = await _db.Ilceler.AsNoTracking().Where(i => ids.Contains(i.Id))
                .ToDictionaryAsync(i => i.Id, i => i.IlceAdi ?? "Gezilecek yer", cancellationToken);
            var model = new PaylasilanRotaVm
            {
                Baslik = plan.Baslik,
                KalkisAdi = plan.KalkisAdi,
                VarisAdi = plan.VarisAdi,
                DurakAdlari = ids.Select(id => adlar.TryGetValue(id, out var ad) ? ad : "Kayıtlı yer bulunamadı").ToList(),
                DurakIds = ids,
                Paylasilan = true,
                KalkisEnlem = plan.KalkisEnlem,
                KalkisBoylam = plan.KalkisBoylam,
                VarisEnlem = plan.VarisEnlem,
                VarisBoylam = plan.VarisBoylam
            };
            return View(model);
        }

        private static readonly MemoryCache AramaOnbellegi = new(new MemoryCacheOptions { SizeLimit = 256 });
        private sealed record YerAramaSonucu(string Ad, double Enlem, double Boylam);

        [AllowAnonymous]
        [EnableRateLimiting("RotaServisi")]
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> YerAra(string? q, CancellationToken cancellationToken)
        {
            var sorgu = q?.Trim() ?? "";
            if (sorgu.Length < 3 || sorgu.Length > 120)
                return BadRequest(new { mesaj = "Aramak için 3–120 karakter arasında bir yer adı yazınız." });

            if (AramaOnbellegi.TryGetValue(sorgu, out YerAramaSonucu[]? kayit) && kayit != null)
                return Json(new { sonuclar = kayit });

            var anahtar = _configuration["OpenRouteService:ApiKey"];
            if (string.IsNullOrWhiteSpace(anahtar))
                return StatusCode(500, new { mesaj = "Yer arama servisi için API anahtarı bulunamadı." });

            // Geocoding, Directions'tan ayrı bir servis adresi kullanır.
            var adres = _configuration["OpenRouteService:GeocodeUrl"]
                ?? "https://api.heigit.org/pelias/v1/search"; // eski api.openrouteservice.org adresi kapatıldı
            using var istemci = _httpClientFactory.CreateClient();
            istemci.Timeout = TimeSpan.FromSeconds(20);
            using var istek = new HttpRequestMessage(HttpMethod.Get,
                adres + "?text=" + Uri.EscapeDataString(sorgu) + "&boundary.country=TUR&size=6&lang=tr");
            istek.Headers.TryAddWithoutValidation("Authorization", anahtar.Trim());
            try
            {
                using var cevap = await istemci.SendAsync(istek, cancellationToken);
                if (!cevap.IsSuccessStatusCode)
                {
                    int kod = (int)cevap.StatusCode;
                    return StatusCode(kod == 429 ? 429 : 502, new {
                        mesaj = kod switch {
                            401 or 403 => "API anahtarının yer arama (Geocoding) erişimi doğrulanamadı. Haritadan konum seçebilirsin.",
                            429 => "Yer arama sınırına ulaşıldı. Biraz bekleyip tekrar deneyiniz.",
                            _ => "Yer arama servisine ulaşılamadı. Haritadan konum seçebilir veya tekrar deneyebilirsin."
                        }, servisDurumKodu = kod
                    });
                }
                using var akis = await cevap.Content.ReadAsStreamAsync(cancellationToken);
                using var belge = await JsonDocument.ParseAsync(akis, cancellationToken: cancellationToken);
                if (!belge.RootElement.TryGetProperty("features", out var ozellikler) || ozellikler.ValueKind != JsonValueKind.Array)
                    throw new JsonException();
                var sonuclar = new List<YerAramaSonucu>();
                foreach (var yer in ozellikler.EnumerateArray())
                {
                    if (!yer.TryGetProperty("geometry", out var geometri) ||
                        !geometri.TryGetProperty("coordinates", out var konum) ||
                        konum.ValueKind != JsonValueKind.Array || konum.GetArrayLength() < 2 ||
                        !konum[0].TryGetDouble(out var boylam) || !konum[1].TryGetDouble(out var enlem) ||
                        !KonumGecerli(enlem, boylam) ||
                        !yer.TryGetProperty("properties", out var bilgiler) ||
                        !bilgiler.TryGetProperty("label", out var etiket) || etiket.ValueKind != JsonValueKind.String)
                        continue;
                    var ad = etiket.GetString();
                    if (!string.IsNullOrWhiteSpace(ad)) sonuclar.Add(new YerAramaSonucu(ad, enlem, boylam));
                }
                var sonuc = sonuclar.Distinct().Take(6).ToArray();
                AramaOnbellegi.Set(sorgu, sonuc, new MemoryCacheEntryOptions {
                    Size = 1, AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
                });
                return Json(new { sonuclar = sonuc });
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return StatusCode(504, new { mesaj = "Yer arama zaman aşımına uğradı. Tekrar deneyiniz." });
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, new { mesaj = "Yer arama servisine bağlanılamadı." });
            }
            catch (JsonException)
            {
                return StatusCode(502, new { mesaj = "Yer arama servisinden geçerli yanıt alınamadı." });
            }
        }

        // Her çizgi parçasına dik izdüşüm kullanılır; sadece köşe noktalarına bakılmaz.
        // Yerel düzlem yaklaşımı, kısa rota parçalarında yakınlık ön elemesi içindir.
        private static (double MesafeKm, double Sira) RotayaYakinlik(
            double enlem, double boylam, (double Boylam, double Enlem)[] cizgi)
        {
            double enYakin = double.PositiveInfinity, sira = 0;
            double xOlcek = 6371.0088 * Math.PI / 180 * Math.Cos(enlem * Math.PI / 180);
            double yOlcek = 6371.0088 * Math.PI / 180;
            for (int i = 0; i + 1 < cizgi.Length; i++)
            {
                double ax = (cizgi[i].Boylam - boylam) * xOlcek;
                double ay = (cizgi[i].Enlem - enlem) * yOlcek;
                double bx = (cizgi[i + 1].Boylam - boylam) * xOlcek;
                double by = (cizgi[i + 1].Enlem - enlem) * yOlcek;
                double dx = bx - ax, dy = by - ay;
                double uzunlukKare = dx * dx + dy * dy;
                double t = uzunlukKare == 0 ? 0 : Math.Clamp(-(ax * dx + ay * dy) / uzunlukKare, 0, 1);
                double x = ax + t * dx, y = ay + t * dy;
                double mesafe = Math.Sqrt(x * x + y * y);
                if (mesafe < enYakin)
                {
                    enYakin = mesafe;
                    sira = i + t;
                }
            }
            return (enYakin, sira);
        }

        private static bool KonumGecerli(double? enlem, double? boylam)
        {
            return enlem.HasValue && boylam.HasValue &&
                   double.IsFinite(enlem.Value) &&
                   double.IsFinite(boylam.Value) &&
                   enlem.Value >= -90 && enlem.Value <= 90 &&
                   boylam.Value >= -180 && boylam.Value <= 180;
        }
    }
}