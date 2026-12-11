-- HayalimdekiGezi: Şehir fotoğraflarını Wikimedia Commons fotoğraflarıyla değiştirir.
-- Önce Sehir_Gorselleri_Indir.ps1 çalıştırılmış olmalı (dosyalar wwwroot\images\sehirler\wiki\ içinde).
-- Eski fotoğraf yolları ResimUrl_Eski sütununa değil, aşağıdaki SELECT çıktısına yazılır (geri dönmek için saklayın).

SET NOCOUNT ON;
DECLARE @Uygula bit = 1;

DECLARE @Yeni TABLE (Id int PRIMARY KEY, ResimUrl nvarchar(400));
INSERT INTO @Yeni (Id, ResimUrl) VALUES
    (1, N'/images/sehirler/wiki/adana.jpg'),
    (2, N'/images/sehirler/wiki/adiyaman.jpg'),
    (3, N'/images/sehirler/wiki/afyonkarahisar.jpg'),
    (4, N'/images/sehirler/wiki/agri.jpg'),
    (5, N'/images/sehirler/wiki/amasya.jpg'),
    (6, N'/images/sehirler/wiki/ankara.jpg'),
    (7, N'/images/sehirler/wiki/antalya.jpg'),
    (8, N'/images/sehirler/wiki/artvin.jpg'),
    (9, N'/images/sehirler/wiki/aydin.jpg'),
    (10, N'/images/sehirler/wiki/balikesir.jpg'),
    (11, N'/images/sehirler/wiki/bilecik.jpg'),
    (12, N'/images/sehirler/wiki/bingol.jpg'),
    (13, N'/images/sehirler/wiki/bitlis.jpg'),
    (14, N'/images/sehirler/wiki/bolu.jpg'),
    (15, N'/images/sehirler/wiki/burdur.jpg'),
    (16, N'/images/sehirler/wiki/bursa.jpg'),
    (17, N'/images/sehirler/wiki/canakkale.jpg'),
    (18, N'/images/sehirler/wiki/cankiri.jpg'),
    (19, N'/images/sehirler/wiki/corum.jpg'),
    (20, N'/images/sehirler/wiki/denizli.jpg'),
    (21, N'/images/sehirler/wiki/diyarbakir.jpg'),
    (22, N'/images/sehirler/wiki/edirne.jpg'),
    (23, N'/images/sehirler/wiki/elazig.jpg'),
    (24, N'/images/sehirler/wiki/erzincan.jpg'),
    (25, N'/images/sehirler/wiki/erzurum.jpg'),
    (26, N'/images/sehirler/wiki/eskisehir.jpg'),
    (27, N'/images/sehirler/wiki/gaziantep.jpg'),
    (28, N'/images/sehirler/wiki/giresun.jpg'),
    (29, N'/images/sehirler/wiki/gumushane.jpg'),
    (30, N'/images/sehirler/wiki/hakkari.jpg'),
    (31, N'/images/sehirler/wiki/hatay.jpg'),
    (32, N'/images/sehirler/wiki/isparta.jpg'),
    (33, N'/images/sehirler/wiki/mersin.jpg'),
    (34, N'/images/sehirler/wiki/istanbul.jpg'),
    (35, N'/images/sehirler/wiki/izmir.jpg'),
    (36, N'/images/sehirler/wiki/kars.jpg'),
    (37, N'/images/sehirler/wiki/kastamonu.jpg'),
    (38, N'/images/sehirler/wiki/kayseri.jpg'),
    (39, N'/images/sehirler/wiki/kirklareli.jpg'),
    (40, N'/images/sehirler/wiki/kirsehir.jpg'),
    (41, N'/images/sehirler/wiki/kocaeli.jpg'),
    (42, N'/images/sehirler/wiki/konya.jpg'),
    (43, N'/images/sehirler/wiki/kutahya.jpg'),
    (44, N'/images/sehirler/wiki/malatya.jpg'),
    (45, N'/images/sehirler/wiki/manisa.jpg'),
    (46, N'/images/sehirler/wiki/kahramanmaras.jpg'),
    (47, N'/images/sehirler/wiki/mardin.jpg'),
    (48, N'/images/sehirler/wiki/mugla.jpg'),
    (49, N'/images/sehirler/wiki/mus.jpg'),
    (50, N'/images/sehirler/wiki/nevsehir.jpg'),
    (51, N'/images/sehirler/wiki/nigde.jpg'),
    (52, N'/images/sehirler/wiki/ordu.jpg'),
    (53, N'/images/sehirler/wiki/rize.jpg'),
    (54, N'/images/sehirler/wiki/sakarya.jpg'),
    (55, N'/images/sehirler/wiki/samsun.jpg'),
    (56, N'/images/sehirler/wiki/siirt.jpg'),
    (57, N'/images/sehirler/wiki/sinop.jpg'),
    (58, N'/images/sehirler/wiki/sivas.jpg'),
    (59, N'/images/sehirler/wiki/tekirdag.jpg'),
    (60, N'/images/sehirler/wiki/tokat.jpg'),
    (61, N'/images/sehirler/wiki/trabzon.jpg'),
    (62, N'/images/sehirler/wiki/tunceli.jpg'),
    (63, N'/images/sehirler/wiki/sanliurfa.jpg'),
    (64, N'/images/sehirler/wiki/usak.jpg'),
    (65, N'/images/sehirler/wiki/van.jpg'),
    (66, N'/images/sehirler/wiki/yozgat.jpg'),
    (67, N'/images/sehirler/wiki/zonguldak.jpg'),
    (68, N'/images/sehirler/wiki/aksaray.jpg'),
    (69, N'/images/sehirler/wiki/bayburt.jpg'),
    (70, N'/images/sehirler/wiki/karaman.jpg'),
    (71, N'/images/sehirler/wiki/kirikkale.jpg'),
    (72, N'/images/sehirler/wiki/batman.jpg'),
    (73, N'/images/sehirler/wiki/sirnak.jpg'),
    (74, N'/images/sehirler/wiki/bartin.jpg'),
    (75, N'/images/sehirler/wiki/ardahan.jpg'),
    (76, N'/images/sehirler/wiki/igdir.jpg'),
    (77, N'/images/sehirler/wiki/yalova.jpg'),
    (78, N'/images/sehirler/wiki/karabuk.jpg'),
    (79, N'/images/sehirler/wiki/kilis.jpg'),
    (80, N'/images/sehirler/wiki/osmaniye.jpg'),
    (81, N'/images/sehirler/wiki/duzce.jpg');

-- Eski değerler (gerekirse geri dönmek için)
SELECT s.Id, s.Adi, s.ResimUrl AS EskiResim, y.ResimUrl AS YeniResim
FROM Sehirler s JOIN @Yeni y ON y.Id = s.Id ORDER BY s.Id;

BEGIN TRAN;
UPDATE s SET s.ResimUrl = y.ResimUrl
FROM Sehirler s JOIN @Yeni y ON y.Id = s.Id;
SELECT @@ROWCOUNT AS GuncellenenSehir;
IF @Uygula = 1 COMMIT TRAN; ELSE ROLLBACK TRAN;
