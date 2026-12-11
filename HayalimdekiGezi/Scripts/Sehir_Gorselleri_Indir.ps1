# HayalimdekiGezi - Şehir fotoğraflarını Wikimedia Commons'tan indirir.
# Çalıştırma (Visual Studio > Araçlar > NuGet Paket Yöneticisi > Paket Yöneticisi Konsolu):
#   & .\HayalimdekiGezi\Scripts\Sehir_Gorselleri_Indir.ps1
# Görseller wwwroot\images\sehirler\wiki\ klasörüne, kaynak/lisans bilgileri kaynaklar.json dosyasına yazılır.
# Veritabanına DOKUNMAZ; ResimUrl güncellemesi ayrı SQL dosyasıyla yapılır.

$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$ua = 'HayalimdekiGezi/1.0 (ogrenci projesi; sehir gorselleri)'
$hedef = Join-Path $PSScriptRoot '..\wwwroot\images\sehirler\wiki'
New-Item -ItemType Directory -Force -Path $hedef | Out-Null

$liste = @(
    @{ Ad = 'Adana'; Sehir = ''; Dosya = 'Varda Demiryolu Koprusu.jpg'; Yerel = 'adana.jpg' }
    @{ Ad = 'Adıyaman'; Sehir = ''; Dosya = 'Adiyaman, Turkey 02.jpg'; Yerel = 'adiyaman.jpg' }
    @{ Ad = 'Afyonkarahisar'; Sehir = ''; Dosya = 'Burgberg Afyonkarahisar 02.jpg'; Yerel = 'afyonkarahisar.jpg' }
    @{ Ad = 'Ağrı'; Sehir = ''; Dosya = '00 3411 İshak Paşa Sarayı - Turkey.jpg'; Yerel = 'agri.jpg' }
    @{ Ad = 'Amasya'; Sehir = ''; Dosya = 'Amasya''ya bakış.JPG'; Yerel = 'amasya.jpg' }
    @{ Ad = 'Ankara'; Sehir = ''; Dosya = 'Ankara Kalesi''nden şehir panoraması.JPG'; Yerel = 'ankara.jpg' }
    @{ Ad = 'Antalya'; Sehir = ''; Dosya = 'Falezlerden Antalya Konyaaltı Plajına doğru bir görünüm.jpg'; Yerel = 'antalya.jpg' }
    @{ Ad = 'Artvin'; Sehir = ''; Dosya = 'Artvin city.jpg'; Yerel = 'artvin.jpg' }
    @{ Ad = 'Aydın'; Sehir = ''; Dosya = 'Kusadasi Hafen Apr2005.jpg'; Yerel = 'aydin.jpg' }
    @{ Ad = 'Balıkesir'; Sehir = ''; Dosya = 'General view of Ayvalık (cropped).jpg'; Yerel = 'balikesir.jpg' }
    @{ Ad = 'Bilecik'; Sehir = ''; Dosya = 'Bilecik.jpg'; Yerel = 'bilecik.jpg' }
    @{ Ad = 'Bingöl'; Sehir = ''; Dosya = 'Bingolcitycenter.jpg'; Yerel = 'bingol.jpg' }
    @{ Ad = 'Bitlis'; Sehir = ''; Dosya = 'Bêdlis.jpg'; Yerel = 'bitlis.jpg' }
    @{ Ad = 'Bolu'; Sehir = ''; Dosya = 'TR Bolu asv2021-10 img23 Beyazıt Mosque.jpg'; Yerel = 'bolu.jpg' }
    @{ Ad = 'Burdur'; Sehir = ''; Dosya = 'Burdur manzara - panoramio.jpg'; Yerel = 'burdur.jpg' }
    @{ Ad = 'Bursa'; Sehir = ''; Dosya = '71 Bursa la Grande Moschea.jpg'; Yerel = 'bursa.jpg' }
    @{ Ad = 'Çanakkale'; Sehir = ''; Dosya = '1915 Çanakkale Bridge1.JPG'; Yerel = 'canakkale.jpg' }
    @{ Ad = 'Çankırı'; Sehir = ''; Dosya = 'General view of Çankırı.jpeg'; Yerel = 'cankiri.jpg' }
    @{ Ad = 'Çorum'; Sehir = ''; Dosya = 'CorumMuseum1.jpg'; Yerel = 'corum.jpg' }
    @{ Ad = 'Denizli'; Sehir = ''; Dosya = 'Pamukkale Traventines, Turkey.jpg'; Yerel = 'denizli.jpg' }
    @{ Ad = 'Diyarbakır'; Sehir = ''; Dosya = 'Diyarbakır Surları, Diyarbakır Turkey.jpg'; Yerel = 'diyarbakir.jpg' }
    @{ Ad = 'Edirne'; Sehir = ''; Dosya = 'Selimiye Mosque and The Statue of Architect Sinan - panoramio.jpg'; Yerel = 'edirne.jpg' }
    @{ Ad = 'Elazığ'; Sehir = ''; Dosya = 'Elazig Izzetpascha-Moschee.jpg'; Yerel = 'elazig.jpg' }
    @{ Ad = 'Erzincan'; Sehir = ''; Dosya = 'Erzincanmerkezi.jpg'; Yerel = 'erzincan.jpg' }
    @{ Ad = 'Erzurum'; Sehir = ''; Dosya = 'Erzurum, Turkey - panoramio (14).jpg'; Yerel = 'erzurum.jpg' }
    @{ Ad = 'Eskişehir'; Sehir = ''; Dosya = 'Eskişehir Porsuk Çayı.jpg'; Yerel = 'eskisehir.jpg' }
    @{ Ad = 'Gaziantep'; Sehir = ''; Dosya = 'AntepCastleView.jpg'; Yerel = 'gaziantep.jpg' }
    @{ Ad = 'Giresun'; Sehir = ''; Dosya = 'Giresun - panoramio.jpg'; Yerel = 'giresun.jpg' }
    @{ Ad = 'Gümüşhane'; Sehir = ''; Dosya = 'Gümüşhane Genel.JPG'; Yerel = 'gumushane.jpg' }
    @{ Ad = 'Hakkari'; Sehir = ''; Dosya = 'Hakkari.jpg'; Yerel = 'hakkari.jpg' }
    @{ Ad = 'Hatay'; Sehir = ''; Dosya = 'Antioch Saint Pierre Church Front.JPG'; Yerel = 'hatay.jpg' }
    @{ Ad = 'Isparta'; Sehir = ''; Dosya = 'DaglardanIsparta.jpg'; Yerel = 'isparta.jpg' }
    @{ Ad = 'Mersin'; Sehir = ''; Dosya = 'Korykos - Kızkalesi.jpg'; Yerel = 'mersin.jpg' }
    @{ Ad = 'İstanbul'; Sehir = ''; Dosya = 'Bosphorus Bridge (235499411).jpeg'; Yerel = 'istanbul.jpg' }
    @{ Ad = 'İzmir'; Sehir = ''; Dosya = 'İzmir Clock Tower, December 2018.jpg'; Yerel = 'izmir.jpg' }
    @{ Ad = 'Kars'; Sehir = ''; Dosya = '20110419 Tas Kopru bridge Kars Turkey Panorama.jpg'; Yerel = 'kars.jpg' }
    @{ Ad = 'Kastamonu'; Sehir = ''; Dosya = 'Kastamonu Kalesi.jpg'; Yerel = 'kastamonu.jpg' }
    @{ Ad = 'Kayseri'; Sehir = ''; Dosya = 'Fortress of Kayseri 01.jpg'; Yerel = 'kayseri.jpg' }
    @{ Ad = 'Kırklareli'; Sehir = ''; Dosya = 'Kırklareli Arasta.jpg'; Yerel = 'kirklareli.jpg' }
    @{ Ad = 'Kırşehir'; Sehir = ''; Dosya = 'Cacabey.jpg'; Yerel = 'kirsehir.jpg' }
    @{ Ad = 'Kocaeli'; Sehir = ''; Dosya = 'Izmit genel.jpg'; Yerel = 'kocaeli.jpg' }
    @{ Ad = 'Konya'; Sehir = ''; Dosya = 'Konya 21 (cropped).JPG'; Yerel = 'konya.jpg' }
    @{ Ad = 'Kütahya'; Sehir = ''; Dosya = 'Kütahya Germiyan Konakları evleri.jpg'; Yerel = 'kutahya.jpg' }
    @{ Ad = 'Malatya'; Sehir = ''; Dosya = 'Günpınar Waterfall Nature Park, Malatya, Darende.jpg'; Yerel = 'malatya.jpg' }
    @{ Ad = 'Manisa'; Sehir = ''; Dosya = 'Manisa Muradiye Camii Muradiye Camii side to southwest 6124.jpg'; Yerel = 'manisa.jpg' }
    @{ Ad = 'Kahramanmaraş'; Sehir = ''; Dosya = 'Kahramanmaraş city center.jpg'; Yerel = 'kahramanmaras.jpg' }
    @{ Ad = 'Mardin'; Sehir = ''; Dosya = 'Mardin, Mardin Merkez-Mardin, Turkey - panoramio (1).jpg'; Yerel = 'mardin.jpg' }
    @{ Ad = 'Muğla'; Sehir = ''; Dosya = 'Muğla 22.JPG'; Yerel = 'mugla.jpg' }
    @{ Ad = 'Muş'; Sehir = ''; Dosya = 'Mush 1213.jpg'; Yerel = 'mus.jpg' }
    @{ Ad = 'Nevşehir'; Sehir = ''; Dosya = 'Nevsehirpanorama.jpg'; Yerel = 'nevsehir.jpg' }
    @{ Ad = 'Niğde'; Sehir = ''; Dosya = 'Nigde Kale 1228.jpg'; Yerel = 'nigde.jpg' }
    @{ Ad = 'Ordu'; Sehir = ''; Dosya = 'Ordu boztepe - panoramio.jpg'; Yerel = 'ordu.jpg' }
    @{ Ad = 'Rize'; Sehir = ''; Dosya = 'ArchBridgeOverFirtinaDeresi@Rize-Turkey-1.JPG'; Yerel = 'rize.jpg' }
    @{ Ad = 'Sakarya'; Sehir = ''; Dosya = 'Adapazarı-Sakarya Panorama.jpg'; Yerel = 'sakarya.jpg' }
    @{ Ad = 'Samsun'; Sehir = ''; Dosya = 'Samsun - panoramio (11).jpg'; Yerel = 'samsun.jpg' }
    @{ Ad = 'Siirt'; Sehir = ''; Dosya = 'Siirt Ulu Camii 1543.jpg'; Yerel = 'siirt.jpg' }
    @{ Ad = 'Sinop'; Sehir = ''; Dosya = 'Sinop Overview 2009.JPG'; Yerel = 'sinop.jpg' }
    @{ Ad = 'Sivas'; Sehir = ''; Dosya = 'Gök medrese - Sivas - Turquie.jpg'; Yerel = 'sivas.jpg' }
    @{ Ad = 'Tekirdağ'; Sehir = ''; Dosya = 'Tekirdağ Sahil... - panoramio.jpg'; Yerel = 'tekirdag.jpg' }
    @{ Ad = 'Tokat'; Sehir = ''; Dosya = 'Tokat panorama 2012.JPG'; Yerel = 'tokat.jpg' }
    @{ Ad = 'Trabzon'; Sehir = ''; Dosya = 'Altındere Valley Park & Sümela Monestry.jpg'; Yerel = 'trabzon.jpg' }
    @{ Ad = 'Tunceli'; Sehir = ''; Dosya = 'Dêrsim.jpg'; Yerel = 'tunceli.jpg' }
    @{ Ad = 'Şanlıurfa'; Sehir = ''; Dosya = 'Balikli Göl 03.jpg'; Yerel = 'sanliurfa.jpg' }
    @{ Ad = 'Uşak'; Sehir = ''; Dosya = 'Uşak Eski Evleri 6.jpg'; Yerel = 'usak.jpg' }
    @{ Ad = 'Van'; Sehir = ''; Dosya = 'Akdamar Island on Lake Van with the Armenian Church of the Holy Cross and Mount Artos in the background.jpg'; Yerel = 'van.jpg' }
    @{ Ad = 'Yozgat'; Sehir = ''; Dosya = 'Ormancıların Emekleri Burada - panoramio.jpg'; Yerel = 'yozgat.jpg' }
    @{ Ad = 'Zonguldak'; Sehir = ''; Dosya = 'Zonguldak 51.jpg'; Yerel = 'zonguldak.jpg' }
    @{ Ad = 'Aksaray'; Sehir = ''; Dosya = 'Ihlara Valley - panoramio (31).jpg'; Yerel = 'aksaray.jpg' }
    @{ Ad = 'Bayburt'; Sehir = ''; Dosya = 'BayburtKalesi.jpg'; Yerel = 'bayburt.jpg' }
    @{ Ad = 'Karaman'; Sehir = ''; Dosya = 'Karaman 4862.jpg'; Yerel = 'karaman.jpg' }
    @{ Ad = 'Kırıkkale'; Sehir = ''; Dosya = 'Kırıkkale 1 (2013) - panoramio.jpg'; Yerel = 'kirikkale.jpg' }
    @{ Ad = 'Batman'; Sehir = ''; Dosya = '+F249.jpg'; Yerel = 'batman.jpg' }
    @{ Ad = 'Şırnak'; Sehir = ''; Dosya = 'Şırnak şehir görünümü.jpg'; Yerel = 'sirnak.jpg' }
    @{ Ad = 'Bartın'; Sehir = ''; Dosya = 'Bartin SehirMerkezi.jpg'; Yerel = 'bartin.jpg' }
    @{ Ad = 'Ardahan'; Sehir = ''; Dosya = 'Ardahan.JPG'; Yerel = 'ardahan.jpg' }
    @{ Ad = 'Iğdır'; Sehir = ''; Dosya = 'Iğdır ve Ağrı Dağı.jpg'; Yerel = 'igdir.jpg' }
    @{ Ad = 'Yalova'; Sehir = ''; Dosya = 'Departing Yalova.JPG'; Yerel = 'yalova.jpg' }
    @{ Ad = 'Karabük'; Sehir = ''; Dosya = 'Karabuk.jpg'; Yerel = 'karabuk.jpg' }
    @{ Ad = 'Kilis'; Sehir = ''; Dosya = 'Kilis city center.jpg'; Yerel = 'kilis.jpg' }
    @{ Ad = 'Osmaniye'; Sehir = ''; Dosya = 'Osmaniyenin genel görüntüsü.jpg'; Yerel = 'osmaniye.jpg' }
    @{ Ad = 'Düzce'; Sehir = ''; Dosya = 'Düzce - panoramio.jpg'; Yerel = 'duzce.jpg' }
)

function Temizle([string]$html) {
    if (-not $html) { return '' }
    $t = [regex]::Replace($html, '<[^>]+>', '')
    $t = [System.Net.WebUtility]::HtmlDecode($t)
    return ([regex]::Replace($t, '\s+', ' ')).Trim()
}

# Daha önce indirilenleri koru (komut tekrar çalıştırılabilir; sadece eksikleri indirir)
$jsonYolu = Join-Path $hedef 'kaynaklar.json'
$kaynaklar = @()
if (Test-Path $jsonYolu) {
    $eski = Get-Content $jsonYolu -Raw -Encoding UTF8 | ConvertFrom-Json
    foreach ($k in @($eski)) {
        if (Test-Path (Join-Path $PSScriptRoot ('..\wwwroot' + ($k.resim -replace '/', '\')))) { $kaynaklar += $k }
    }
}
$mevcut = @{}; foreach ($k in $kaynaklar) { $mevcut[$k.resim] = $true }

# Wikimedia çok hızlı istekte 429 (Too Many Requests) döndürür: bekleyip tekrar dener.
function Istek([scriptblock]$is) {
    for ($deneme = 1; $deneme -le 6; $deneme++) {
        try { return & $is }
        catch {
            $kod = $null
            if ($_.Exception.Response) { $kod = [int]$_.Exception.Response.StatusCode }
            if ($kod -ne 429 -and $kod -lt 500) { throw }
            $bekle = 10 * $deneme
            try { $ra = $_.Exception.Response.Headers['Retry-After']; if ($ra) { $bekle = [Math]::Max($bekle, [int]"$ra") } } catch { }
            Write-Host ("   sunucu yoğun ({0}), {1} sn bekleniyor..." -f $kod, $bekle) -ForegroundColor DarkYellow
            Start-Sleep -Seconds $bekle
        }
    }
    throw 'Çok fazla deneme, atlandı.'
}

$basarili = 0; $atlanan = 0; $hatali = @()
$i = 0
foreach ($y in $liste) {
    $i++
    $resimYolu = '/images/sehirler/wiki/' + $y.Yerel
    if ($mevcut.ContainsKey($resimYolu)) { $atlanan++; continue }
    Write-Host ("[{0}/{1}] {2} ({3})" -f $i, $liste.Count, $y.Ad, $y.Sehir)
    try {
        $baslik = [uri]::EscapeDataString('File:' + $y.Dosya)
        $api = "https://commons.wikimedia.org/w/api.php?action=query&format=json&prop=imageinfo&iiprop=url|extmetadata|size&iiurlwidth=1280&titles=$baslik"
        $cevap = Istek { Invoke-RestMethod -Uri $api -UserAgent $ua }
        $sayfa = $cevap.query.pages.PSObject.Properties | Select-Object -First 1 -ExpandProperty Value
        $ii = $sayfa.imageinfo[0]
        # Küçük orijinallerde Commons orijinal dosyayı verir (yavaş sunucu); küçültülmüş kopyayı zorla
        if ((-not $ii.thumburl -or $ii.thumburl -notmatch '/thumb/') -and $ii.width -gt 100) {
            $api2 = $api -replace 'iiurlwidth=1280', ('iiurlwidth=' + [Math]::Min(960, [int]$ii.width - 1))
            $cevap2 = Istek { Invoke-RestMethod -Uri $api2 -UserAgent $ua }
            $ii = ($cevap2.query.pages.PSObject.Properties | Select-Object -First 1 -ExpandProperty Value).imageinfo[0]
        }
        $url = if ($ii.thumburl) { $ii.thumburl } else { $ii.url }
        $dosyaYolu = Join-Path $hedef $y.Yerel
        Istek { Invoke-WebRequest -Uri $url -OutFile $dosyaYolu -UserAgent $ua -UseBasicParsing } | Out-Null
        $m = $ii.extmetadata
        $kaynaklar += [ordered]@{
            yemek     = $y.Ad
            sehir     = $y.Sehir
            resim     = $resimYolu
            dosya     = $y.Dosya
            sayfa     = $ii.descriptionurl
            yazar     = (Temizle $m.Artist.value)
            lisans    = (Temizle $m.LicenseShortName.value)
            lisansUrl = $m.LicenseUrl.value
        }
        $basarili++
        Start-Sleep -Seconds 2
    }
    catch {
        Write-Warning ("   indirilemedi: {0}" -f $_.Exception.Message)
        $hatali += $y.Ad
    }
}

$json = ConvertTo-Json -InputObject @($kaynaklar) -Depth 3
[System.IO.File]::WriteAllText($jsonYolu, $json, (New-Object System.Text.UTF8Encoding($false)))

Write-Host ''
Write-Host ("Bitti: {0} yeni görsel indirildi, {1} zaten vardı, {2} hata. Toplam: {3}" -f $basarili, $atlanan, $hatali.Count, @($kaynaklar).Count) -ForegroundColor Green
if ($hatali.Count) { Write-Host ('Hatalı: ' + ($hatali -join ', ')) -ForegroundColor Yellow }
