-- HayalimdekiGezi: Yemek görsellerini Wikimedia Commons fotoğraflarına bağlar.
-- Önce Yemek_Gorselleri_Indir.ps1 çalıştırılmış olmalı (dosyalar wwwroot\images\yemekler\wiki\ içinde).
-- Yalnızca varsayılan görseli olan (ya da görseli boş) yemekleri günceller; elle yüklenmiş görsellere dokunmaz.
-- @Uygula = 0 iken sadece ne değişeceğini gösterir, hiçbir şey kaydetmez.

SET NOCOUNT ON;
DECLARE @Uygula bit = 1;

DECLARE @Eslesme TABLE (YemekAdi nvarchar(200) COLLATE DATABASE_DEFAULT, SehirAdi nvarchar(200) COLLATE DATABASE_DEFAULT, ResimUrl nvarchar(400));
INSERT INTO @Eslesme (YemekAdi, SehirAdi, ResimUrl) VALUES
    (N'Adana Kebabı', N'Adana', N'/images/yemekler/wiki/adana-kebabi.jpg'),
    (N'Şırdan Dolması', N'Adana', N'/images/yemekler/wiki/sirdan-dolmasi.jpg'),
    (N'Analı Kızlı Çorbası', N'Adana', N'/images/yemekler/wiki/anali-kizli-corbasi.jpg'),
    (N'Afyon Sucuğu', N'Afyonkarahisar', N'/images/yemekler/wiki/afyon-sucugu.jpg'),
    (N'Afyon Kaymağı', N'Afyonkarahisar', N'/images/yemekler/wiki/afyon-kaymagi.jpg'),
    (N'Abdigör Köftesi', N'Ağrı', N'/images/yemekler/wiki/abdigor-koftesi.jpg'),
    (N'Ankara Tavası', N'Ankara', N'/images/yemekler/wiki/ankara-tavasi.jpg'),
    (N'Ankara Simidi', N'Ankara', N'/images/yemekler/wiki/ankara-simidi.jpg'),
    (N'Beypazarı Kurusu', N'Ankara', N'/images/yemekler/wiki/beypazari-kurusu.jpg'),
    (N'Antalya Piyazı', N'Antalya', N'/images/yemekler/wiki/antalya-piyazi.jpg'),
    (N'Şiş Köfte', N'Antalya', N'/images/yemekler/wiki/sis-kofte.jpg'),
    (N'Ayvalık Tostu', N'Balıkesir', N'/images/yemekler/wiki/ayvalik-tostu.jpg'),
    (N'Höşmerim Tatlısı', N'Balıkesir', N'/images/yemekler/wiki/hosmerim-tatlisi-balikesir.jpg'),
    (N'İskender Kebap', N'Bursa', N'/images/yemekler/wiki/iskender-kebap.jpg'),
    (N'İnegöl Köfte', N'Bursa', N'/images/yemekler/wiki/inegol-kofte.jpg'),
    (N'Kemalpaşa Tatlısı', N'Bursa', N'/images/yemekler/wiki/kemalpasa-tatlisi.jpg'),
    (N'Ezine Peyniri', N'Çanakkale', N'/images/yemekler/wiki/ezine-peyniri.jpg'),
    (N'Peynir Helvası', N'Çanakkale', N'/images/yemekler/wiki/peynir-helvasi.jpg'),
    (N'Çankırı Küpecik Peyniri', N'Çankırı', N'/images/yemekler/wiki/cankiri-kupecik-peyniri.jpg'),
    (N'Çorum Leblebisi', N'Çorum', N'/images/yemekler/wiki/corum-leblebisi.jpg'),
    (N'İskilip Dolması', N'Çorum', N'/images/yemekler/wiki/iskilip-dolmasi.jpg'),
    (N'Denizli Tandır Kebabı', N'Denizli', N'/images/yemekler/wiki/denizli-tandir-kebabi.jpg'),
    (N'Diyarbakır Burma Kadayıfı', N'Diyarbakır', N'/images/yemekler/wiki/diyarbakir-burma-kadayifi.jpg'),
    (N'Edirne Tava Ciğeri', N'Edirne', N'/images/yemekler/wiki/edirne-tava-cigeri.jpg'),
    (N'Badem Ezmesi', N'Edirne', N'/images/yemekler/wiki/badem-ezmesi.jpg'),
    (N'Cağ Kebabı', N'Erzurum', N'/images/yemekler/wiki/cag-kebabi.jpg'),
    (N'Kadayıf Dolması', N'Erzurum', N'/images/yemekler/wiki/kadayif-dolmasi.jpg'),
    (N'Çibörek', N'Eskişehir', N'/images/yemekler/wiki/ciborek.jpg'),
    (N'Balaban Köfte', N'Eskişehir', N'/images/yemekler/wiki/balaban-kofte.jpg'),
    (N'Antep Baklavası', N'Gaziantep', N'/images/yemekler/wiki/antep-baklavasi.jpg'),
    (N'Beyran Çorbası', N'Gaziantep', N'/images/yemekler/wiki/beyran-corbasi.jpg'),
    (N'Ali Nazik Kebabı', N'Gaziantep', N'/images/yemekler/wiki/ali-nazik-kebabi.jpg'),
    (N'Giresun Tombul Fındığı', N'Giresun', N'/images/yemekler/wiki/giresun-tombul-findigi.jpg'),
    (N'Gümüşhane Pestili', N'Gümüşhane', N'/images/yemekler/wiki/gumushane-pestili.jpg'),
    (N'Kömbe (Gümüşhane Usulü)', N'Gümüşhane', N'/images/yemekler/wiki/kombe-gumushane-usulu.webp'),
    (N'Antakya Künefesi', N'Hatay', N'/images/yemekler/wiki/antakya-kunefesi.jpg'),
    (N'Tepsi Kebabı (La Ham Bi Sini)', N'Hatay', N'/images/yemekler/wiki/tepsi-kebabi-la-ham-bi-sini.jpg'),
    (N'Oruk (İçli Köfte)', N'Hatay', N'/images/yemekler/wiki/oruk-icli-kofte.jpg'),
    (N'Isparta Fırın Kebabı', N'Isparta', N'/images/yemekler/wiki/isparta-firin-kebabi.jpg'),
    (N'Mersin Tantunisi', N'Mersin', N'/images/yemekler/wiki/mersin-tantunisi.jpg'),
    (N'Kerebiç', N'Mersin', N'/images/yemekler/wiki/kerebic.jpg'),
    (N'Sultanahmet Köftesi', N'İstanbul', N'/images/yemekler/wiki/sultanahmet-koftesi.jpg'),
    (N'Kanlıca Yoğurdu', N'İstanbul', N'/images/yemekler/wiki/kanlica-yogurdu.jpg'),
    (N'İzmir Boyozu', N'İzmir', N'/images/yemekler/wiki/izmir-boyozu.jpg'),
    (N'İzmir Kumrusu', N'İzmir', N'/images/yemekler/wiki/izmir-kumrusu.jpg'),
    (N'Şevketi Bostan', N'İzmir', N'/images/yemekler/wiki/sevketi-bostan.jpg'),
    (N'İzmir Köfte', N'İzmir', N'/images/yemekler/wiki/izmir-kofte.jpg'),
    (N'Kastamonu Siyez Ekmeği', N'Kastamonu', N'/images/yemekler/wiki/kastamonu-siyez-ekmegi.jpg'),
    (N'Kayseri Yağlaması (Şebit)', N'Kayseri', N'/images/yemekler/wiki/kayseri-yaglamasi-sebit.jpg'),
    (N'Kayseri Pastırması', N'Kayseri', N'/images/yemekler/wiki/kayseri-pastirmasi.jpg'),
    (N'Kayseri Mantısı', N'Kayseri', N'/images/yemekler/wiki/kayseri-mantisi.jpg'),
    (N'Yağlama (Şebit)', N'Kayseri', N'/images/yemekler/wiki/yaglama-sebit.jpg'),
    (N'Hardaliye', N'Kırklareli', N'/images/yemekler/wiki/hardaliye.jpg'),
    (N'Madımak Yemeği', N'Kırşehir', N'/images/yemekler/wiki/madimak-yemegi.jpg'),
    (N'İzmit Pişmaniyesi', N'Kocaeli', N'/images/yemekler/wiki/izmit-pismaniyesi.jpg'),
    (N'Etli Ekmek', N'Konya', N'/images/yemekler/wiki/etli-ekmek.jpg'),
    (N'Fırın Kebabı', N'Konya', N'/images/yemekler/wiki/firin-kebabi.jpg'),
    (N'Höşmerim Tatlısı', N'Konya', N'/images/yemekler/wiki/hosmerim-tatlisi-konya.jpg'),
    (N'Malatya Kayısısı', N'Malatya', N'/images/yemekler/wiki/malatya-kayisisi.jpg'),
    (N'Analı Kızlı (Malatya Usulü)', N'Malatya', N'/images/yemekler/wiki/anali-kizli-malatya-usulu.jpg'),
    (N'Manisa Kebabı', N'Manisa', N'/images/yemekler/wiki/manisa-kebabi.jpg'),
    (N'Mesir Macunu', N'Manisa', N'/images/yemekler/wiki/mesir-macunu.jpg'),
    (N'Kaburga Dolması', N'Mardin', N'/images/yemekler/wiki/kaburga-dolmasi.jpg'),
    (N'Çökertme Kebabı', N'Muğla', N'/images/yemekler/wiki/cokertme-kebabi.jpg'),
    (N'Rize Kavurması', N'Rize', N'/images/yemekler/wiki/rize-kavurmasi.jpg'),
    (N'Islama Köfte', N'Sakarya', N'/images/yemekler/wiki/islama-kofte.jpg'),
    (N'Kabak Tatlısı (Adapazarı)', N'Sakarya', N'/images/yemekler/wiki/kabak-tatlisi-adapazari.jpg'),
    (N'Sinop Mantısı', N'Sinop', N'/images/yemekler/wiki/sinop-mantisi.jpg'),
    (N'Sivas Köftesi', N'Sivas', N'/images/yemekler/wiki/sivas-koftesi.jpg'),
    (N'Sivas Katmeri', N'Sivas', N'/images/yemekler/wiki/sivas-katmeri.jpg'),
    (N'Tekirdağ Köftesi', N'Tekirdağ', N'/images/yemekler/wiki/tekirdag-koftesi.jpg'),
    (N'Tokat Kebabı', N'Tokat', N'/images/yemekler/wiki/tokat-kebabi.jpg'),
    (N'Kuymak (Muhlama)', N'Trabzon', N'/images/yemekler/wiki/kuymak-muhlama.jpg'),
    (N'Akçaabat Köftesi', N'Trabzon', N'/images/yemekler/wiki/akcaabat-koftesi.jpg'),
    (N'Urfa Çiğ Köftesi', N'Şanlıurfa', N'/images/yemekler/wiki/urfa-cig-koftesi.jpg'),
    (N'Urfa Tepsi Kebabı', N'Şanlıurfa', N'/images/yemekler/wiki/urfa-tepsi-kebabi.jpg'),
    (N'Uşak Tarhanası', N'Uşak', N'/images/yemekler/wiki/usak-tarhanasi.jpg'),
    (N'Van Otlu Peyniri', N'Van', N'/images/yemekler/wiki/van-otlu-peyniri.jpg'),
    (N'Van Keledoşu', N'Van', N'/images/yemekler/wiki/van-keledosu.jpg'),
    (N'Yozgat Testi Kebabı', N'Yozgat', N'/images/yemekler/wiki/yozgat-testi-kebabi.jpg'),
    (N'Yozgat Arabaşı Çorbası', N'Yozgat', N'/images/yemekler/wiki/yozgat-arabasi-corbasi.jpg'),
    (N'Afyon Keşkeği', N'Afyonkarahisar', N'/images/yemekler/wiki/afyon-keskegi.jpg'),
    (N'Kars Kaşarı', N'Kars', N'/images/yemekler/wiki/kars-kasari.jpg'),
    (N'Tokat Yaprağı', N'Tokat', N'/images/yemekler/wiki/tokat-yapragi.jpg'),
    (N'Bayburt Kara Pancar Yemeği', N'Bayburt', N'/images/yemekler/wiki/bayburt-kara-pancar-yemegi.jpg'),
    (N'Ardahan Çiçek Balı', N'Ardahan', N'/images/yemekler/wiki/ardahan-cicek-bali.jpg'),
    (N'Amasya Çöreği', N'Amasya', N'/images/yemekler/wiki/amasya-coregi.jpg'),
    (N'Aydın İnciri', N'Aydın', N'/images/yemekler/wiki/aydin-inciri.jpg'),
    (N'Kuru Patlıcan Dolması', N'Gaziantep', N'/images/yemekler/wiki/kuru-patlican-dolmasi.jpg'),
    (N'Kandırı Yoğurdu', N'Kocaeli', N'/images/yemekler/wiki/kandiri-yogurdu.jpg'),
    (N'Ordu Pidesi', N'Ordu', N'/images/yemekler/wiki/ordu-pidesi.jpg'),
    (N'Trabzon Pidesi', N'Trabzon', N'/images/yemekler/wiki/trabzon-pidesi.jpg'),
    (N'Yalova Sütlüsü', N'Yalova', N'/images/yemekler/wiki/yalova-sutlusu.jpg'),
    (N'Safranbolu Bükmesi', N'Karabük', N'/images/yemekler/wiki/safranbolu-bukmesi.jpg');

BEGIN TRAN;

UPDATE y
SET y.ResimUrl = e.ResimUrl
FROM Yemekler y
JOIN Sehirler s ON s.Id = y.SehirId
JOIN @Eslesme e ON e.YemekAdi = y.YemekAdi COLLATE DATABASE_DEFAULT
               AND e.SehirAdi = s.Adi COLLATE DATABASE_DEFAULT
WHERE y.ResimUrl IS NULL OR y.ResimUrl = '' OR y.ResimUrl LIKE '%varsayilan.jpg';

DECLARE @Guncellenen int = @@ROWCOUNT;

SELECT @Guncellenen AS GuncellenenYemek,
       (SELECT COUNT(*) FROM @Eslesme) AS ListedekiYemek,
       (SELECT COUNT(*) FROM Yemekler WHERE ResimUrl LIKE '%varsayilan.jpg' OR ResimUrl IS NULL OR ResimUrl = '') AS VarsayilanKalan;

-- Listede olup veritabanında bulunamayanlar (isim/şehir uyuşmazlığı)
SELECT e.YemekAdi, e.SehirAdi
FROM @Eslesme e
WHERE NOT EXISTS (SELECT 1 FROM Yemekler y JOIN Sehirler s ON s.Id = y.SehirId
                  WHERE y.YemekAdi = e.YemekAdi COLLATE DATABASE_DEFAULT AND s.Adi = e.SehirAdi COLLATE DATABASE_DEFAULT);

IF @Uygula = 1 COMMIT TRAN; ELSE ROLLBACK TRAN;
