# HayalimdekiGezi – Değişiklik Kaydı

Bu dosya projede yapılan işlerin özetidir. Yeni bir konuşmada önce bu dosya okunur.
Konum: proje klasörü (`HayalimdekiGezi\DEGISIKLIK_KAYDI.md`) ve claude.ai'deki HayalimdekiGezi projesi (`claude/DEGISIKLIK_KAYDI.md`).

## Proje bilgisi
- ASP.NET Core MVC (.NET 10), EF Core + SQL Server LocalDB `(localdb)\MSSQLLocalDB`, veritabanı **HayalimdekiGezi**.
- Identity + "Admin" rolü (admin@hayalimdekigezi.com). Google ile giriş (User Secrets: `Authentication:Google`).
- OpenRouteService anahtarı User Secrets'ta. Rota: `api.heigit.org/openrouteservice/v2/directions/...`, yer arama: `api.heigit.org/pelias/v1/search`.
- Yerler `Ilceler` tablosunda (Enlem/Boylam/Adres). Yemekler `Yemekler` tablosunda (ResimUrl).

---

## 5 Aralık 2026 – Koordinat çalışması (Excel)
- `KORDİNAT_SON.xlsx` dosyasındaki yerlerin koordinatları dolduruldu/kontrol edildi (OSM Nominatim, Photon, Wikidata).
- Sonuç: `KORDINAT_SON_duzenlenmis.xlsx` (EKLENECEKLER'e GÜVEN/KAYNAK/NOT, EKLİLER'e KONTROL/NOT sütunları, AÇIKLAMA sayfası).

## 10–11 Aralık 2026 – Genel inceleme ve hata düzeltmeleri

### Güvenlik
- **Paylaşım sayfası** (`Views/Rota/Paylasim.cshtml`): harita açılır pencerelerindeki XSS açığı kapatıldı.
- **Giriş** (`HesapController`): 5 hatalı denemede 5 dakika hesap kilidi.
- **Rota servisi** (`RotaController`, `Program.cs`): Hesapla ve YerAra için IP başına dakikada 30 istek sınırı; sınıf düzeyindeki herkese açık izin kaldırıldı, sadece Index/Hesapla/YerAra herkese açık.
- **Ulaşım** (`UlasimController`, `Views/Ulasim/Index.cshtml`): ekle/düzenle/sil sadece Admin'e görünür; silme POST formu oldu; JS argümanları güvenli kodlanıyor.
- **Admin kontrolü** (`Program.cs`): admin hesabı yoksa uygulama çökmüyor, uyarı yazıyor.

### Özellikler
- **Google ile giriş**: `GoogleIleGiris` / `GoogleDonus` aksiyonları, `_GoogleButonu` partial'ı (Giriş Yap ve Kayıt Ol sayfalarında). Admin hesapları Google'a otomatik bağlanmaz. Paket: Microsoft.AspNetCore.Authentication.Google 10.0.16.
- **Ulaşım rotaları**: silme artık "pasif yapma"; pasif rotalar admin'e soluk görünür, "Yeniden yayınla" düğmesi var (`Yayinla` aksiyonu).
- **Migration** `20261211180000_UlasimAraTablolari`: UlasimIlce ve UlasimYemek ara tabloları.

### Veri
- `Yerleri_Guncelle_ve_Ekle.sql`: 429 yer güncellendi, 924 yeni yer eklendi → toplam 1.358 yer, hepsinin koordinatı var. Yedek: `HayalimdekiGezi_yedek_2026-12-11.bak`.
- `Eklenecekler_Kontrol_Listesi.xlsx`: atlanan 81 tekrar + 390 yaklaşık konumlu yer (elle kontrol için).

### Site incelemesi sonrası düzeltmeler
- **Yer arama** (`RotaController`): kapanan eski adres yerine `api.heigit.org/pelias/v1/search`. (User Secrets'ta `OpenRouteService:GeocodeUrl` varsa güncellenmeli.)
- **404 / hata sayfası**: `Program.cs` → `UseStatusCodePagesWithReExecute("/Home/Hata/{0}")`, `HomeController.Hata`, yeni `Views/Home/Hata.cshtml` (Türkçe).
- **Bölge (Ilce) sayfaları**: Details'e adres + harita + Google Maps "aç" / "Yol tarifi al"; Create'e haritadan konum seçme; Edit'te Adres kaydediliyor; enlem/boylamdan biri boşsa reddediliyor; sayfa başlıkları dolduruldu ("Bölgeler", "Yeni Bölge Ekle", "Bölge Düzenle").
- **Yer önerisi onayı** (`YerOnerisiController.Onayla`): onaydan sonra Bölge düzenleme sayfasına yönlendiriyor.
- **Gizlilik** (`Views/Home/Privacy.cshtml`): Türkçe yazıldı; alt menüye bağlantı.
- **Giriş Yap** sayfa başlığı eklendi.

## 11 Aralık 2026 – Yemek görselleri
- **Varsayılan görsel** (`wwwroot/images/yemekler/varsayilan.jpg`): Canva filigranlı (lisanssız) resim kaldırıldı, yerine özgün "Görsel yakında" çizimi kondu.
- **Wikimedia Commons fotoğrafları**: 94 yemeğe serbest lisanslı fotoğraf (CC BY / CC BY-SA / CC0 / kamu malı).
  - Dosyalar: `wwwroot/images/yemekler/wiki/` (94 resim + `kaynaklar.json` yazar/lisans bilgisi).
  - İndirme komutu: `Yemek_Gorselleri_Indir.ps1` (Package Manager Console'da; inmiş olanları atlar, 429'da bekleyip tekrar dener).
  - Veritabanı: `Yemek_Gorselleri_Guncelle.sql` çalıştırıldı → 94 yemeğin ResimUrl'i güncellendi (sadece varsayılan görseli olanlar).
  - Genel (yöreye özgü olmayan) fotoğraf kullanılanlar: Kars Kaşarı, Amasya Çöreği, Aydın İnciri, Bayburt Kara Pancar, Ardahan Çiçek Balı, Kandıra Yoğurdu, Yalova Sütlüsü.
- **Görsel Kaynakları sayfası**: `HomeController.GorselKaynaklari` + `Views/Home/GorselKaynaklari.cshtml` (lisans gereği yazar/lisans listesi); alt menüye bağlantı.
- **Durum**: 134 yemekten 97'si fotoğraflı (3 eski + 94 yeni), 37'si "Görsel yakında" resmiyle (Commons'ta uygun fotoğraf yok; ör. Mengen Pilavı, Niğde Tavası, Guymak, Mardin Sembusek).

## 11 Aralık 2026 – Yer açıklamaları
- Excel'den eklenen **924 yerin** açıklaması "-" idi; hepsine tek cümlelik Türkçe açıklama yazıldı (mevcut 434 açıklamanın tarzında, ort. ~76 karakter).
  - Bilgi kaynağı: Türkçe Vikipedi özetleri + genel bilgi; emin olunmayan yerlerde sadece isimden çıkan kesin bilgi yazıldı (uydurma yok).
  - Bazı az bilinen yerlerin (Batman/Ardahan kale kalıntıları, küçük göller vb.) açıklamaları kısa ve geneldir; zamanla zenginleştirilebilir.
- Script: `Yer_Aciklamalari_Guncelle.sql` çalıştırıldı → 924 yer güncellendi, açıklaması boş/"-" kalan yer: 0. Sadece "-" olanlara dokunur.
- Yedek: `C:\Users\Lui\source\repos\HayalimdekiGezi_yedek_2026-12-11_aciklama.bak` (geri dönmek için RESTORE).

## 11 Aralık 2026 – Son kontrol düzeltmeleri
- **Menü** (`_Layout.cshtml`): `navbar-expand-sm` → `navbar-expand-xl`; orta genişlikte artık katlanıyor, sayfa yana kaymıyor.
- **Ana sayfa** (`Home/Index.cshtml`, `HomeController.Index`): Gurme Günlüğü kartlarında yemek fotoğrafı; sadece fotoğraflı yemekler rastgele seçiliyor.
- **Şehir detay** (`Sehir/Details.cshtml`): "Gezilecek Yerler" artık veritabanındaki yerlerden tıklanabilir etiketler (ilk 12 + "+N yer daha" → Lokasyon Rehberi sekmesi); eski metin "Öne çıkanlar" olarak duruyor. Lokasyon kartlarında "Bölge Kodu" yerine yer açıklaması.
- **Bölgeler** (`IlceController.Index`, `Ilce/Index.cshtml`): sunucu tarafı sayfalama (25'er), arama (ad/açıklama/şehir) ve şehir filtresi; DataTables kaldırıldı. Sayfa 1,2 MB → ~40 KB.
- **Lazy loading**: Şehirler, Lezzetler, şehir detay ve ana sayfa yemek resimlerinde `loading="lazy"`.
- **Şehir varsayılan görseli**: `wwwroot/images/sehirler/varsayilan.jpg` eklendi (eksikti).
- **Şehir fotoğrafları Wikimedia'dan**: 81 şehrin fotoğrafı serbest lisanslı fotoğraflarla değiştirildi (`wwwroot/images/sehirler/wiki/` + `kaynaklar.json`). 1100 px'e küçültülüp sıkıştırıldı (toplam ~13 MB, ort. 165 KB); çok geniş panoramalar 16:9 kırpıldı. `Scripts/Sehir_Gorselleri_Guncelle.sql` ile Sehirler.ResimUrl güncellendi (eski yollar script çıktısında).
- **Görsel Kaynakları**: şehir ve yemek fotoğrafları iki ayrı bölüm.
- **Derleme uyarıları**: `Ilce/Create.cshtml` ve `Edit.cshtml` CS8602 uyarıları giderildi.
- **Klasör düzeni**: tek seferlik script/veri dosyaları `Scripts/` klasörüne taşındı (indirme script'leri `..\wwwroot` yolunu kullanıyor); `Kontrol_Sorgulari.sql` silindi; "Yapıştırılan metin(3).txt" → `Scripts/Koordinat_Notlari.txt`.
- İndirme script'leri: Wikimedia standart küçük boyut (960 px) kullanıyor; 429'da bekleyip tekrar deniyor, inmiş olanları atlıyor.
- Eski (lisansı belirsiz) şehir resimleri `wwwroot/images/sehirler/` kökünden silindi; klasörde sadece `wiki/` ve `varsayilan.jpg` kaldı.
- **GitHub**: tüm değişiklikler `bbcd4b8` commit'iyle `github.com/mustafadover/HayalimdekiGezi` (master) deposuna gönderildi. Commit'te gizli bilgi yok (anahtarlar User Secrets'ta, .bak yedekler depo dışında).

---

## 12 Aralık 2026 – GitHub hesabı
- Sorun: depolar "Public" görünse de giriş yapmamış ziyaretçilere profil ve depolar 404 veriyor (GitHub hesabı gizlemiş).
- Olası neden: 11 ay önce hesaba eklenmiş spam deposu `conceptdraw-project-mac-unlocked-edition` (sahte "free download" sayfası).
- Kontroller: güvenlik kaydı (son 90 gün) temiz; yetkili uygulamalar resmi (GitHub Android, Visual Studio, VS Code); 2 token hiç kullanılmamış, tam yetkili `myvbk` token'ının silinmesi önerildi.
- Yapılan: spam deposu silindi, GitHub'a yeniden etkinleştirme (reinstatement) talebi gönderildi (12.12.2026). Yanıt mustafa.dover@gmail.com adresine gelecek.

## 16 Aralık 2026 – Yayına alma (MonsterASP.NET ücretsiz plan)
- Karar: önce ücretsiz barındırma; site ilgi görürse alan adı (Cloudflare .com ≈ 10,4 $/yıl) + MonsterASP Premium.
- **Web sitesi**: `hayalimdekigezi.runasp.net` (site118627, Free, EU, .NET 10 destekli, 256 MB RAM, 5 GB disk).
- **Veritabanı**: `db88441.databaseasp.net` (MSSQL 2025, Free, 1 GB, collation **Turkish_CI_AS**). Bağlantı sadece barındırılan siteden çalışır.
- **Veri aktarımı**: `Scripts/Yayin_Yedegi_Al.sql` ile LocalDB yedeği alındı (`C:\Users\Lui\source\repos\HayalimdekiGezi_yayin_2026-12-16.bak`), panelde Backups → Upload BAK file → Restore ile db88441'e yüklendi.
  - Kontrol (Run T-SQL): 16 tablo; Ilceler 1358, Sehirler 81, Yemekler 134, AspNetUsers 3, RotaPlanlari 3, Ulasim 8, YerOnerileri 4, __EFMigrationsHistory 10 → eksiksiz.
- **Google Auth Platform**:
  - Branding: uygulama adı "Hayalimdeki Gezi", ana sayfa `https://hayalimdekigezi.runasp.net`, gizlilik `.../Home/Privacy`, yetkili alan `runasp.net` (logo yok → doğrulama gerekmez).
  - Audience: **In production** (herkes Gmail ile girebilir).
  - Clients: JavaScript origin `https://hayalimdekigezi.runasp.net`, redirect `https://hayalimdekigezi.runasp.net/signin-google` eklendi (localhost:7207 duruyor).
- **Gizli ayarlar**: sunucuda `wwwroot/appsettings.Production.json` (ConnectionStrings:DefaultConnection, Authentication:Google:ClientId/ClientSecret, OpenRouteService:ApiKey). Dosya `.gitignore`'a eklendi, projeye/GitHub'a girmez. Yayın profilinde "sunucudaki fazla dosyaları silme" kapalı (SkipExtraFilesOnServer) → her yayında korunur.
- **Yayın**: MonsterASP → Deploy → Visual Studio access → WebDeploy açıldı, publish profile içe aktarıldı (`Properties/PublishProfiles/site118627-WebDeploy.pubxml`, git'e girmez). Visual Studio Publish başarılı (Release, ~3,5 dk).
- **HTTPS**: Let's Encrypt sertifikası (ücretsiz, otomatik yenilenir, ilk bitiş 04.03.2027) + "Force redirect to HTTPS" açık. Sertifika devreye girene kadar birkaç dakika "bağlantı sıfırlandı" hatası verdi, sonra düzeldi.
- **Canlı test** (`https://hayalimdekigezi.runasp.net`): tüm ana sayfalar 200, şehir (81) / yemek (98) / ana sayfa görselleri eksiksiz, yer arama (ORS) çalışıyor, 404 sayfası Türkçe, Google ile giriş çalışıyor.

## 16 Aralık 2026 – Yayın sonrası düzeltmeler
- **Hata sayfası** (`Views/Shared/Error.cshtml`): İngilizce şablon ve "Development Mode" açıklaması kaldırıldı; 404 sayfasıyla aynı tarzda Türkçe "Bir sorun oluştu" sayfası (ana sayfa / bölgeler düğmeleri, küçük hata kodu).
- **Şifre değiştirme** (yeni): `HesapController.SifreDegistir` (GET/POST, `[Authorize]`) + `Views/Hesap/SifreDegistir.cshtml`. Mevcut şifre + yeni şifre (2 kez); başarıda oturum yenilenir. Google ile açılmış (şifresiz) hesaplara bilgi mesajı gösterir.
- **Menü** (`_Layout.cshtml`): giriş yapmış kullanıcıya "Şifre" bağlantısı (Çıkış Yap'ın solunda).
- **GitHub**: değişiklikler `56c856f` commit'iyle master'a gönderildi ("Yayına alma: Türkçe hata sayfası, şifre değiştirme sayfası, yayın yedeği scripti"). Commit'te gizli dosya yok.
- **GitHub hesabı yeniden açıldı** (16.12.2026, destek e-postası): giriş yapmamış ziyaretçi profili ve `HayalimdekiGezi` deposunu (Public) görebiliyor. Depo "About" kısmına açıklama ("Türkiye'nin şehirleri, gezilecek yerleri ve yöresel lezzetleri için gezi rehberi") ve site bağlantısı eklendi.
- Yayınlandı (Build → Publish). Admin şifresi canlı sitede yeni "Şifre" sayfasından güçlü bir şifreyle değiştirildi (16.12.2026). Not: bilgisayardaki LocalDB'de eski şifre duruyor; iki veritabanı artık ayrı.
- **Deneme hesabı silindi** (canlı veritabanı, Run T-SQL, tek transaction + Id/e-posta/rol kontrolü): `der@den.co` ile ona ait 2 rota planı ve 1 yer önerisi. Kalan kullanıcılar: `admin@hayalimdekigezi.com` (Admin) ve `mustafa.dover@gmail.com` (Google). LocalDB'de deneme hesabı hâlâ duruyor.

## 16 Aralık 2026 – Telefonda menü sorunu
- Sorun: telefon/tablette "Ulaşım ve Rota" sayfasında üst menü görünmüyordu (diğer sayfalarda vardı).
- Neden: `_Layout.cshtml` düzeni `body { height: 100vh; overflow: hidden }` + içerik kutusu kendi içinde kayıyordu. Telefonda 100vh adres çubuğu yüzünden ekrandan uzun; menüdeki bağlantı `/Ulasim#rotaPlanlayici` bölüme atlarken sayfanın tamamını da kaydırıp menüyü ekran dışına itiyordu, `overflow: hidden` yüzünden geri kaydırılamıyordu.
- Çözüm (`_Layout.cshtml`): sayfa normal kayıyor; menü `position: sticky; top: 0` ile üstte sabit; `min-height: 100dvh`; `section[id] { scroll-margin-top: 90px }` (bölüm başlığı menünün altında kalmasın). Alt bilgi artık sayfanın sonunda (kısa sayfalarda yine en altta).
- Mobil görünümde (375 px) test edildi: kaydırınca menü üstte kalıyor, hamburger menü açılıyor. Yayınlandı; kullanıcı telefonda düzeldiğini doğruladı (19.12.2026).

## 19 Aralık 2026 – Fotoğrafsız 37 yemeğe temsili (yapay zekâ) görsel
- Commons'ta yeniden arama: 37 yemekten sadece Amasra Salatası ("neredeyse" Amasra) ve Melocan (ham filiz) için uygun fotoğraf vardı; Sembusek.jpg lisansı şüpheli. Google Görseller'deki fotoğraflar telifli (yemek siteleri, AA, Instagram) → kullanılmadı.
- Çözüm: Google Gemini ile her yemek için gerçekçi, aynı tarzda (ahşap masa, doğal ışık, 4:3, yazısız) **temsili görsel** üretildi. Tarifler sitedeki açıklamalardan.
- Her görsel Google Görseller'deki gerçek fotoğraflarla karşılaştırıldı; 8'i yeniden üretildi: Zafer Gazozu (renksiz sade gazoz), Giresun Simidi (burgusuz, açık renk), Gömme (kömbe biçimi), Gökçümen Hamursuzu (yassı kat kat), Malay (kaşık malayı), Guymak (tepside kızarmış, dilimli), Omaç Helvası (şekilli, cevizli), Çine Köftesi (küçük yuvarlak).
- Dosyalar: `wwwroot/images/yemekler/ai/*.jpg` (37 adet, 1100×825, toplam ~6,7 MB).
- **"Temsili görsel" etiketi**: `ResimUrl` içinde `/yemekler/ai/` olan görsellerde gösterilir — `Views/Yemek/Index.cshtml`, `Views/Home/Index.cshtml`, `Views/Sehir/Details.cshtml`.
- **Görsel Kaynakları** (`Views/Home/GorselKaynaklari.cshtml`): "Temsili yemek görselleri" açıklama bölümü eklendi.
- **Veritabanı**: `Scripts/Yemek_AI_Gorselleri_Guncelle.sql` — yalnızca varsayılan görseli olan 37 yemeğin ResimUrl'ini günceller; ayrıca Zafer Gazozu açıklamasındaki hata düzeltilir ("çilek aromalı" → renksiz sade gazoz). LocalDB ve canlı veritabanında (MonsterASP Run T-SQL) ayrı ayrı çalıştırılmalı.
- Yayınlandı ve canlı veritabanında çalıştırıldı (19.12.2026): GuncellenenYemek 37, DuzeltilenAciklama 1, VarsayilanKalan 0. Canlı kontrol: Lezzetler sayfasında 37 temsili görsel yükleniyor, 37 etiket görünüyor, "Görsel yakında" kalmadı; 134 yemeğin hepsi görselli.

## 19 Aralık 2026 – Ziyaretçi sayacı (hazırlık)
- **Cloudflare Web Analytics** için kod hazır (çerezsiz, ücretsiz): `_Layout.cshtml` sonunda beacon script'i; yalnızca Production ortamında ve `appsettings.json` → `CloudflareAnalytics:Token` doluysa çalışır (localhost sayılmaz). Token gizli değildir (sayfa kaynağında görünür), appsettings.json'da durabilir.
- **Gizlilik** (`Views/Home/Privacy.cshtml`): Cloudflare Web Analytics maddesi eklendi.
- Cloudflare hesabı açıldı (Google ile), Web Analytics'e `hayalimdekigezi.runasp.net` eklendi; token `appsettings.json`'a yazıldı. Script Cloudflare'in yeni biçimine göre `type="module"`. Ziyaret istatistikleri: Cloudflare paneli → Analytics & Logs → Web Analytics.

## 19 Aralık 2026 – Google'a tanıtma (SEO) hazırlığı
- **Site haritası** (yeni `Controllers/SitemapController.cs`): `/sitemap.xml` dinamik üretilir — ana sayfalar + 81 şehir (`/Sehir/Details/{id}`) + tüm gezilecek yerler (`/Ilce/Details/{id}`, ~1.358). 1 saat önbellek.
- **robots.txt** (aynı controller, `/robots.txt`): her şeye izin; `/Hesap/`, `/Rota/Planlarim`, `/YerOnerisi/` taranmaz; site haritası adresi bildirilir.
- **Meta açıklama** (`_Layout.cshtml`): varsayılan `<meta name="description">` (sayfa `ViewData["Description"]` ile özelleştirebilir).
- **Search Console doğrulaması**: `_Layout.cshtml` Production'da `appsettings.json` → `GoogleSearchConsole:Dogrulama` doluysa `google-site-verification` meta etiketini basar.
- Search Console'da URL ön eki mülkü (`https://hayalimdekigezi.runasp.net/`) eklendi; doğrulama **HTML dosyası** yöntemiyle: `wwwroot/googledac78bf38ecf4bcf.html` (silinmemeli, yoksa doğrulama düşer). Meta etiket yolu kullanılmadı (appsettings'teki `GoogleSearchConsole:Dogrulama` boş kalabilir).
- Yayınlandı ve canlı kontrol edildi (19.12.2026): `/sitemap.xml` 1.446 adres (7 ana sayfa + 81 şehir + 1.358 yer), `/robots.txt` ve meta açıklama yerinde, Cloudflare sayacı sayfada.
- Search Console: sahiplik doğrulandı, `sitemap.xml` gönderildi → durum **Başarılı**, 1.446 sayfa keşfedildi. Google'da görünmesi birkaç gün–birkaç hafta sürebilir; Search Console → Performans/Sayfalar'dan izlenebilir.

## 19 Aralık 2026 – Bölgeler sayfası telefonda
- Sorun: telefonda Bölgeler tablosu ekrana sığmıyor, detay ("İncele") düğmesine ulaşmak için yana kaydırmak gerekiyordu.
- Çözüm (`Views/Ilce/Index.cshtml`): telefon/tablette (md altı) tablo yerine kart listesi — şehir etiketi, yer adı, 2 satır açıklama ve sağda ok; satırın tamamına dokununca detay açılır. Admin'e Düzenle/Sil düğmeleri altta. Bilgisayarda tablo aynen duruyor; yer adı da artık detaya bağlantı.

## 19 Aralık 2026 – Hakkında ve iletişim
- **Hakkında / İletişim sayfası** (yeni `Controllers/IletisimController.cs`, `Views/Iletisim/Index.cshtml`, adres `/Iletisim`): site tanıtımı, "Nevşehir'den Mustafa Döver tarafından geliştirildi", e-posta (`musdov50@gmail.com`) ve GitHub bağlantısı, iletişim formu (ad, e-posta, konu, mesaj).
- **Hakkında metni** CV'ye göre zenginleştirildi: "Projenin hikâyesi" (2026 Skilled Hub 200 saatlik Fullstack Development eğitiminde öğrenilenlerin gerçek projede uygulanıp geliştirilmesi), "Geliştirici" kartı (1999'dan beri bilişim/teknik destek, Bilgisayar Programcılığı önlisans), "Kullanılan teknolojiler" etiketleri. Telefon numarası ve işyeri bilgisi bilerek konmadı.
- **Spam koruması**: gizli bal tuzağı alanı + aynı IP'den 10 dakikada en fazla 3 mesaj + antiforgery.
- **Mesajlar** (admin, `/Iletisim/Mesajlar`): gelen mesajlar listesi, okunmamışlar üstte; Yanıtla (mailto), Okundu/Okunmadı yap, Sil. Menüde "Mesajlar" bağlantısı ve okunmamış sayısı rozeti (yalnız admin).
- E-posta bildirimi yok (MonsterASP ücretsiz plan e-posta göndermiyor) → yeni mesajlar panelden takip edilir.
- **Model** `Models/IletisimMesaji.cs` + `VeritabaniContext.IletisimMesajlari` → yeni tablo `IletisimMesajlari` (migration gerekli).
- **Menü/alt bilgi** (`_Layout.cshtml`): "Hakkında" menüde; alt bilgide "© 2026 HayalimdekiGezi · Mustafa Döver" ve "İletişim" bağlantısı; alt bilgi bağlantıları telefonda alt satıra kayıyor.
- **Site haritası**: `/Iletisim` eklendi.
- **Migration** `20261219190159_IletisimMesajlari` (yalnızca IletisimMesajlari tablosu). Canlı veritabanı: `Scripts/Iletisim_Tablosu_Canli.sql` (Run T-SQL, tekrar çalıştırılabilir) → TabloVar 1, MigrationKaydi 1.
- Yayınlandı ve canlı kontrol edildi (19.12.2026): `/Iletisim` açılıyor (Hakkında, Projenin hikâyesi, Geliştirici, Teknolojiler, form + antiforgery + bal tuzağı), e-posta musdov50@gmail.com, menüde "Hakkında", alt bilgide ad; Bölgeler'de telefon kartları (25/sayfa) ve masaüstü tablo; site haritası 1.447 adres (`/Iletisim` dahil).
- Canlı form testi (kullanıcı, 19.12.2026 22:11): mesaj kaydedildi, admin Mesajlar sayfasında "Yeni" etiketiyle ve doğru Türkiye saatiyle göründü.

## Bekleyen / ileride yapılabilecekler
- Kodda değişiklik olunca: Visual Studio → Publish (veritabanı değişikliği varsa ayrıca sunucu veritabanına uygulanmalı).
- İleride gerçek fotoğraf bulunursa temsili görsellerin yerine konabilir (Yemek düzenleme ekranından; etiket kendiliğinden kalkar).
- Ziyaretçi sayısı: Cloudflare → Analytics & Logs → Web Analytics. Google'dan gelen aramalar: Search Console → Performans.
- Site ilgi görürse: alan adı (Cloudflare) + MonsterASP Premium.
