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

---

## Bekleyen / ileride yapılabilecekler
- **Canlıya alırken (yayına çıkış listesi):**
  - Google Auth Platform → Clients → "HayalimdekiGezi Web": gerçek alan adının yönlendirme adresini ekle (`https://<alanadi>/signin-google`).
  - Google Auth Platform → Audience → **Publish app** (o zamana kadar sadece test kullanıcıları girebilir; localhost'ta gerek yok).
  - User Secrets sunucuda çalışmaz: Google ClientId/Secret ve OpenRouteService anahtarını sunucunun ortam değişkenlerine / ayarlarına taşı.
  - Bağlantı dizesini LocalDB yerine sunucudaki SQL Server'a göre ayarla, migration'ları uygula, yemek görselleri klasörünü (`wwwroot/images/yemekler/wiki`) yayına dahil et.
- 37 yemeğe kendi fotoğraflarını yüklemek (Yemek düzenleme ekranından).
- Git'e commit.
