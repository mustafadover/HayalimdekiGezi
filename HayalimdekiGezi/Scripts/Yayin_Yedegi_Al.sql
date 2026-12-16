-- HayalimdekiGezi: Yayına almak için LocalDB veritabanının güncel yedeği.
-- Oluşan .bak dosyası MonsterASP panelinde Databases → db88441 → Backups bölümünden yüklenip geri yüklenecek.
-- Sadece yedek alır, veritabanında hiçbir şeyi değiştirmez.

BACKUP DATABASE [HayalimdekiGezi]
TO DISK = N'C:\Users\Lui\source\repos\HayalimdekiGezi_yayin_2026-12-16.bak'
WITH COPY_ONLY, INIT, CHECKSUM, NAME = N'HayalimdekiGezi yayin yedegi';

-- Kontrol: yedekteki sürüm ve dosya bilgisi
RESTORE HEADERONLY FROM DISK = N'C:\Users\Lui\source\repos\HayalimdekiGezi_yayin_2026-12-16.bak';
