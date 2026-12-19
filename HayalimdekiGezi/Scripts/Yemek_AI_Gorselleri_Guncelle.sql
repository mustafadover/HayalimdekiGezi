-- HayalimdekiGezi: Fotoğrafı olmayan 37 yemeğe yapay zekâ (Google Gemini) ile oluşturulmuş temsili görselleri bağlar.
-- Dosyalar: wwwroot\images\yemekler\ai\ (sitede "Temsili görsel" etiketiyle gösterilir).
-- Yalnızca varsayılan görseli olan (ya da görseli boş) yemekleri günceller; gerçek fotoğraflara dokunmaz.
-- Ayrıca Zafer Gazozu açıklamasındaki hata düzeltilir (çilek aromalı değil, sade gazoz).
-- Hem bilgisayardaki LocalDB'de hem MonsterASP'deki canlı veritabanında (Run T-SQL) çalıştırılabilir.
-- @Uygula = 0 iken sadece ne değişeceğini gösterir, hiçbir şey kaydetmez.

SET NOCOUNT ON;
DECLARE @Uygula bit = 1;

DECLARE @Eslesme TABLE (YemekAdi nvarchar(200) COLLATE DATABASE_DEFAULT, SehirAdi nvarchar(200) COLLATE DATABASE_DEFAULT, ResimUrl nvarchar(400));
INSERT INTO @Eslesme (YemekAdi, SehirAdi, ResimUrl) VALUES
    (N'Şeker Pancarı Yahnisi', N'Aksaray', N'/images/yemekler/ai/seker-pancari-yahnisi.jpg'),
    (N'Bakla Dolması', N'Amasya', N'/images/yemekler/ai/bakla-dolmasi.jpg'),
    (N'Alanya Bohçası', N'Antalya', N'/images/yemekler/ai/alanya-bohcasi.jpg'),
    (N'Hibeş', N'Antalya', N'/images/yemekler/ai/hibes.jpg'),
    (N'Artvin Puçuko', N'Artvin', N'/images/yemekler/ai/artvin-pucuko.jpg'),
    (N'Çine Köftesi', N'Aydın', N'/images/yemekler/ai/cine-koftesi.jpg'),
    (N'Dağ Eriği Ekşili Çorbası', N'Bilecik', N'/images/yemekler/ai/dag-erigi-eksili-corbasi.jpg'),
    (N'Mengen Pilavı', N'Bolu', N'/images/yemekler/ai/mengen-pilavi.jpg'),
    (N'Bolu Beyi Çorbası', N'Bolu', N'/images/yemekler/ai/bolu-beyi-corbasi.jpg'),
    (N'Zafer Gazozu', N'Denizli', N'/images/yemekler/ai/zafer-gazozu.jpg'),
    (N'Diyarbakır Karpuzu', N'Diyarbakır', N'/images/yemekler/ai/diyarbakir-karpuzu.jpg'),
    (N'Meftune', N'Diyarbakır', N'/images/yemekler/ai/meftune.jpg'),
    (N'Harput Köftesi', N'Elazığ', N'/images/yemekler/ai/harput-koftesi.jpg'),
    (N'Gömme', N'Elazığ', N'/images/yemekler/ai/gomme.jpg'),
    (N'Giresun Simidi', N'Giresun', N'/images/yemekler/ai/giresun-simidi.jpg'),
    (N'Kars Kazı', N'Kars', N'/images/yemekler/ai/kars-kazi.jpg'),
    (N'Banduma', N'Kastamonu', N'/images/yemekler/ai/banduma.jpg'),
    (N'Kırklareli Köftesi', N'Kırklareli', N'/images/yemekler/ai/kirklareli-koftesi.jpg'),
    (N'Kırşehir Çullaması', N'Kırşehir', N'/images/yemekler/ai/kirsehir-cullamasi.jpg'),
    (N'Kütahya Cimciği', N'Kütahya', N'/images/yemekler/ai/kutahya-cimcigi.jpg'),
    (N'Gökçümen Hamursuzu', N'Kütahya', N'/images/yemekler/ai/gokcumen-hamursuzu.jpg'),
    (N'Mardin Usulü Sembusek', N'Mardin', N'/images/yemekler/ai/mardin-sembusek.jpg'),
    (N'Muğla Saraylısı', N'Muğla', N'/images/yemekler/ai/mugla-saraylisi.jpg'),
    (N'Niğde Tavası', N'Niğde', N'/images/yemekler/ai/nigde-tavasi.jpg'),
    (N'Mazaklı Köftesi', N'Niğde', N'/images/yemekler/ai/mazakli-kofte.jpg'),
    (N'Melocan Kavurması', N'Ordu', N'/images/yemekler/ai/melocan-kavurmasi.jpg'),
    (N'Anzer Balı', N'Rize', N'/images/yemekler/ai/anzer-bali.jpg'),
    (N'Ağzı Açık', N'Şanlıurfa', N'/images/yemekler/ai/agzi-acik.jpg'),
    (N'Döndürme Böreği', N'Uşak', N'/images/yemekler/ai/dondurme-boregi.jpg'),
    (N'Malay', N'Zonguldak', N'/images/yemekler/ai/malay.jpg'),
    (N'Aksaray Tava', N'Aksaray', N'/images/yemekler/ai/aksaray-tava.jpg'),
    (N'Calla (Karaman Güveci)', N'Karaman', N'/images/yemekler/ai/calla-karaman-guveci.jpg'),
    (N'Guymak Tatlısı', N'Karaman', N'/images/yemekler/ai/guymak-tatlisi.jpg'),
    (N'Kırıkkale Tava', N'Kırıkkale', N'/images/yemekler/ai/kirikkale-tava.jpg'),
    (N'Amasra Salatası', N'Bartın', N'/images/yemekler/ai/amasra-salatasi.jpg'),
    (N'Iğdır Omaç Helvası', N'Iğdır', N'/images/yemekler/ai/igdir-omac-helvasi.jpg'),
    (N'Düzce Köftesi', N'Düzce', N'/images/yemekler/ai/duzce-koftesi.jpg');

BEGIN TRAN;

UPDATE y
SET y.ResimUrl = e.ResimUrl
FROM Yemekler y
JOIN Sehirler s ON s.Id = y.SehirId
JOIN @Eslesme e ON e.YemekAdi = y.YemekAdi COLLATE DATABASE_DEFAULT
               AND e.SehirAdi = s.Adi COLLATE DATABASE_DEFAULT
WHERE y.ResimUrl IS NULL OR y.ResimUrl = '' OR y.ResimUrl LIKE '%varsayilan.jpg';

DECLARE @Guncellenen int = @@ROWCOUNT;

UPDATE Yemekler
SET Aciklama = N'1934 yılından beri Denizli''de üretilen, renksiz ve sade nostaljik yerel gazoz markası.'
WHERE YemekAdi = N'Zafer Gazozu' AND Aciklama LIKE N'%çilek%';

DECLARE @Aciklama int = @@ROWCOUNT;

SELECT @Guncellenen AS GuncellenenYemek,
       (SELECT COUNT(*) FROM @Eslesme) AS ListedekiYemek,
       @Aciklama AS DuzeltilenAciklama,
       (SELECT COUNT(*) FROM Yemekler WHERE ResimUrl LIKE '%varsayilan.jpg' OR ResimUrl IS NULL OR ResimUrl = '') AS VarsayilanKalan;

-- Listede olup veritabanında bulunamayanlar (isim/şehir uyuşmazlığı)
SELECT e.YemekAdi, e.SehirAdi
FROM @Eslesme e
WHERE NOT EXISTS (SELECT 1 FROM Yemekler y JOIN Sehirler s ON s.Id = y.SehirId
                  WHERE y.YemekAdi = e.YemekAdi COLLATE DATABASE_DEFAULT AND s.Adi = e.SehirAdi COLLATE DATABASE_DEFAULT);

IF @Uygula = 1 COMMIT TRAN; ELSE ROLLBACK TRAN;
