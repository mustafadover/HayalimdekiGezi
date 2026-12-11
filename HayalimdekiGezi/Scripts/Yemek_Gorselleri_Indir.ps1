# HayalimdekiGezi - Yemek görsellerini Wikimedia Commons'tan indirir.
# Çalıştırma (Visual Studio > Araçlar > NuGet Paket Yöneticisi > Paket Yöneticisi Konsolu):
#   & .\HayalimdekiGezi\Scripts\Yemek_Gorselleri_Indir.ps1
# Görseller wwwroot\images\yemekler\wiki\ klasörüne, kaynak/lisans bilgileri kaynaklar.json dosyasına yazılır.
# Veritabanına DOKUNMAZ; ResimUrl güncellemesi ayrı SQL dosyasıyla yapılır.

$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$ua = 'HayalimdekiGezi/1.0 (ogrenci projesi; yemek gorselleri)'
$hedef = Join-Path $PSScriptRoot '..\wwwroot\images\yemekler\wiki'
New-Item -ItemType Directory -Force -Path $hedef | Out-Null

$liste = @(
    @{ Ad = 'Adana Kebabı'; Sehir = 'Adana'; Dosya = 'Adana Kebap.jpg'; Yerel = 'adana-kebabi.jpg' }
    @{ Ad = 'Şırdan Dolması'; Sehir = 'Adana'; Dosya = 'Shirdan-Home made.jpg'; Yerel = 'sirdan-dolmasi.jpg' }
    @{ Ad = 'Analı Kızlı Çorbası'; Sehir = 'Adana'; Dosya = 'Analı Kızlı Köfte.jpg'; Yerel = 'anali-kizli-corbasi.jpg' }
    @{ Ad = 'Afyon Sucuğu'; Sehir = 'Afyonkarahisar'; Dosya = 'Sucuk-2.jpg'; Yerel = 'afyon-sucugu.jpg' }
    @{ Ad = 'Afyon Kaymağı'; Sehir = 'Afyonkarahisar'; Dosya = 'Kaymak in Turkey.jpg'; Yerel = 'afyon-kaymagi.jpg' }
    @{ Ad = 'Abdigör Köftesi'; Sehir = 'Ağrı'; Dosya = 'Abdigör.jpg'; Yerel = 'abdigor-koftesi.jpg' }
    @{ Ad = 'Ankara Tavası'; Sehir = 'Ankara'; Dosya = 'Ankara tava (dill on the rice).jpg'; Yerel = 'ankara-tavasi.jpg' }
    @{ Ad = 'Ankara Simidi'; Sehir = 'Ankara'; Dosya = 'Ankara simidi in Çankaya district.jpg'; Yerel = 'ankara-simidi.jpg' }
    @{ Ad = 'Beypazarı Kurusu'; Sehir = 'Ankara'; Dosya = 'Beypazarı-kurusu-firinda.jpg'; Yerel = 'beypazari-kurusu.jpg' }
    @{ Ad = 'Antalya Piyazı'; Sehir = 'Antalya'; Dosya = '20240907 Tahinli Antalya Piyazı.jpg'; Yerel = 'antalya-piyazi.jpg' }
    @{ Ad = 'Şiş Köfte'; Sehir = 'Antalya'; Dosya = 'Şiş köfte platter.jpg'; Yerel = 'sis-kofte.jpg' }
    @{ Ad = 'Ayvalık Tostu'; Sehir = 'Balıkesir'; Dosya = 'Ayvalık tostu in Ankara.jpg'; Yerel = 'ayvalik-tostu.jpg' }
    @{ Ad = 'Höşmerim Tatlısı'; Sehir = 'Balıkesir'; Dosya = 'Höşmerim from Balıkesir.jpg'; Yerel = 'hosmerim-tatlisi-balikesir.jpg' }
    @{ Ad = 'İskender Kebap'; Sehir = 'Bursa'; Dosya = 'İskender kebap.JPG'; Yerel = 'iskender-kebap.jpg' }
    @{ Ad = 'İnegöl Köfte'; Sehir = 'Bursa'; Dosya = 'İnegöl köfte.jpg'; Yerel = 'inegol-kofte.jpg' }
    @{ Ad = 'Kemalpaşa Tatlısı'; Sehir = 'Bursa'; Dosya = 'Kemalpaşa.jpg'; Yerel = 'kemalpasa-tatlisi.jpg' }
    @{ Ad = 'Ezine Peyniri'; Sehir = 'Çanakkale'; Dosya = 'Ezine peyniri.jpg'; Yerel = 'ezine-peyniri.jpg' }
    @{ Ad = 'Peynir Helvası'; Sehir = 'Çanakkale'; Dosya = 'Peynir helvası, Ankara.jpg'; Yerel = 'peynir-helvasi.jpg' }
    @{ Ad = 'Çankırı Küpecik Peyniri'; Sehir = 'Çankırı'; Dosya = 'Çömlek peyniri or Turkish pot cheese.jpg'; Yerel = 'cankiri-kupecik-peyniri.jpg' }
    @{ Ad = 'Çorum Leblebisi'; Sehir = 'Çorum'; Dosya = 'Leblebi.jpg'; Yerel = 'corum-leblebisi.jpg' }
    @{ Ad = 'İskilip Dolması'; Sehir = 'Çorum'; Dosya = 'Iskilip dolmasi - Corum.jpg'; Yerel = 'iskilip-dolmasi.jpg' }
    @{ Ad = 'Denizli Tandır Kebabı'; Sehir = 'Denizli'; Dosya = 'Kuzu-kuyu.jpg'; Yerel = 'denizli-tandir-kebabi.jpg' }
    @{ Ad = 'Diyarbakır Burma Kadayıfı'; Sehir = 'Diyarbakır'; Dosya = 'Cevizli Çubuk Burma Kadayıf.jpg'; Yerel = 'diyarbakir-burma-kadayifi.jpg' }
    @{ Ad = 'Edirne Tava Ciğeri'; Sehir = 'Edirne'; Dosya = 'Edirne Tava Ciğeri.jpg'; Yerel = 'edirne-tava-cigeri.jpg' }
    @{ Ad = 'Badem Ezmesi'; Sehir = 'Edirne'; Dosya = 'Badem ezmesi 2.JPG'; Yerel = 'badem-ezmesi.jpg' }
    @{ Ad = 'Cağ Kebabı'; Sehir = 'Erzurum'; Dosya = 'Cağkebabı5.jpg'; Yerel = 'cag-kebabi.jpg' }
    @{ Ad = 'Kadayıf Dolması'; Sehir = 'Erzurum'; Dosya = 'Kadayıf Dolması porsiyon.jpg'; Yerel = 'kadayif-dolmasi.jpg' }
    @{ Ad = 'Çibörek'; Sehir = 'Eskişehir'; Dosya = 'Чебуреки. Очень вкусно.jpg'; Yerel = 'ciborek.jpg' }
    @{ Ad = 'Balaban Köfte'; Sehir = 'Eskişehir'; Dosya = 'Abdüsselam Balaban - Balaban Kebabı - panoramio.jpg'; Yerel = 'balaban-kofte.jpg' }
    @{ Ad = 'Antep Baklavası'; Sehir = 'Gaziantep'; Dosya = 'Havuç dilimi baklava.jpg'; Yerel = 'antep-baklavasi.jpg' }
    @{ Ad = 'Beyran Çorbası'; Sehir = 'Gaziantep'; Dosya = 'Beyran (details).jpg'; Yerel = 'beyran-corbasi.jpg' }
    @{ Ad = 'Ali Nazik Kebabı'; Sehir = 'Gaziantep'; Dosya = 'Alinazik.jpg'; Yerel = 'ali-nazik-kebabi.jpg' }
    @{ Ad = 'Giresun Tombul Fındığı'; Sehir = 'Giresun'; Dosya = 'Corylus avellana - Hazelnut 08.jpg'; Yerel = 'giresun-tombul-findigi.jpg' }
    @{ Ad = 'Gümüşhane Pestili'; Sehir = 'Gümüşhane'; Dosya = 'Pestil.jpg'; Yerel = 'gumushane-pestili.jpg' }
    @{ Ad = 'Kömbe (Gümüşhane Usulü)'; Sehir = 'Gümüşhane'; Dosya = 'Kömbe Tatlısı.webp'; Yerel = 'kombe-gumushane-usulu.webp' }
    @{ Ad = 'Antakya Künefesi'; Sehir = 'Hatay'; Dosya = 'Antakya künefesi (certified).jpg'; Yerel = 'antakya-kunefesi.jpg' }
    @{ Ad = 'Tepsi Kebabı (La Ham Bi Sini)'; Sehir = 'Hatay'; Dosya = 'Tepsi kebap.jpg'; Yerel = 'tepsi-kebabi-la-ham-bi-sini.jpg' }
    @{ Ad = 'Oruk (İçli Köfte)'; Sehir = 'Hatay'; Dosya = 'Oruk and lemon.jpg'; Yerel = 'oruk-icli-kofte.jpg' }
    @{ Ad = 'Isparta Fırın Kebabı'; Sehir = 'Isparta'; Dosya = 'Fırın Kebabı.jpg'; Yerel = 'isparta-firin-kebabi.jpg' }
    @{ Ad = 'Mersin Tantunisi'; Sehir = 'Mersin'; Dosya = 'Tantuni sokak yemeği.jpg'; Yerel = 'mersin-tantunisi.jpg' }
    @{ Ad = 'Kerebiç'; Sehir = 'Mersin'; Dosya = 'Kerebiç 20250206.jpg'; Yerel = 'kerebic.jpg' }
    @{ Ad = 'Sultanahmet Köftesi'; Sehir = 'İstanbul'; Dosya = 'Sultanahmet Köftesi.jpg'; Yerel = 'sultanahmet-koftesi.jpg' }
    @{ Ad = 'Kanlıca Yoğurdu'; Sehir = 'İstanbul'; Dosya = 'KanlıcaYogurt.jpg'; Yerel = 'kanlica-yogurdu.jpg' }
    @{ Ad = 'İzmir Boyozu'; Sehir = 'İzmir'; Dosya = 'Boyoz gösterim.jpg'; Yerel = 'izmir-boyozu.jpg' }
    @{ Ad = 'İzmir Kumrusu'; Sehir = 'İzmir'; Dosya = 'Kumru in Çeşme.jpg'; Yerel = 'izmir-kumrusu.jpg' }
    @{ Ad = 'Şevketi Bostan'; Sehir = 'İzmir'; Dosya = 'Kuzu etli şevketibostan.jpg'; Yerel = 'sevketi-bostan.jpg' }
    @{ Ad = 'İzmir Köfte'; Sehir = 'İzmir'; Dosya = 'Izmir köfte (meatballs).jpg'; Yerel = 'izmir-kofte.jpg' }
    @{ Ad = 'Kastamonu Siyez Ekmeği'; Sehir = 'Kastamonu'; Dosya = 'Triticum monococcum MHNT.BOT.2015.2.37.jpg'; Yerel = 'kastamonu-siyez-ekmegi.jpg' }
    @{ Ad = 'Kayseri Yağlaması (Şebit)'; Sehir = 'Kayseri'; Dosya = 'Kayseri yağlaması in Ankara.jpg'; Yerel = 'kayseri-yaglamasi-sebit.jpg' }
    @{ Ad = 'Kayseri Pastırması'; Sehir = 'Kayseri'; Dosya = 'Kayseri Pastırması (6345053444).jpg'; Yerel = 'kayseri-pastirmasi.jpg' }
    @{ Ad = 'Kayseri Mantısı'; Sehir = 'Kayseri'; Dosya = 'Turkish mantı in Ankara.jpg'; Yerel = 'kayseri-mantisi.jpg' }
    @{ Ad = 'Yağlama (Şebit)'; Sehir = 'Kayseri'; Dosya = 'Kayseri yağlaması.jpg'; Yerel = 'yaglama-sebit.jpg' }
    @{ Ad = 'Hardaliye'; Sehir = 'Kırklareli'; Dosya = 'Hardaliye.jpg'; Yerel = 'hardaliye.jpg' }
    @{ Ad = 'Madımak Yemeği'; Sehir = 'Kırşehir'; Dosya = 'Polygonum cognatum kz01.jpg'; Yerel = 'madimak-yemegi.jpg' }
    @{ Ad = 'İzmit Pişmaniyesi'; Sehir = 'Kocaeli'; Dosya = 'Pismaniye 1 (Piotr Kuczynski).jpg'; Yerel = 'izmit-pismaniyesi.jpg' }
    @{ Ad = 'Etli Ekmek'; Sehir = 'Konya'; Dosya = 'Etliekmek.jpg'; Yerel = 'etli-ekmek.jpg' }
    @{ Ad = 'Fırın Kebabı'; Sehir = 'Konya'; Dosya = 'Fırın Kebabı.jpg'; Yerel = 'firin-kebabi.jpg' }
    @{ Ad = 'Höşmerim Tatlısı'; Sehir = 'Konya'; Dosya = 'Sivrihisar höşmerim tabağı.jpg'; Yerel = 'hosmerim-tatlisi-konya.jpg' }
    @{ Ad = 'Malatya Kayısısı'; Sehir = 'Malatya'; Dosya = 'Malatya Kayısısı.jpg'; Yerel = 'malatya-kayisisi.jpg' }
    @{ Ad = 'Analı Kızlı (Malatya Usulü)'; Sehir = 'Malatya'; Dosya = 'Analı Kızlı Köfte.jpg'; Yerel = 'anali-kizli-malatya-usulu.jpg' }
    @{ Ad = 'Manisa Kebabı'; Sehir = 'Manisa'; Dosya = 'Manisa kebap.jpg'; Yerel = 'manisa-kebabi.jpg' }
    @{ Ad = 'Mesir Macunu'; Sehir = 'Manisa'; Dosya = 'Manisa Mesir Macunu.jpg'; Yerel = 'mesir-macunu.jpg' }
    @{ Ad = 'Kaburga Dolması'; Sehir = 'Mardin'; Dosya = 'Kaburga dolma.jpg'; Yerel = 'kaburga-dolmasi.jpg' }
    @{ Ad = 'Çökertme Kebabı'; Sehir = 'Muğla'; Dosya = 'Çökertme kebabı (cropped).jpg'; Yerel = 'cokertme-kebabi.jpg' }
    @{ Ad = 'Rize Kavurması'; Sehir = 'Rize'; Dosya = 'Rize kavurmasi - panoramio.jpg'; Yerel = 'rize-kavurmasi.jpg' }
    @{ Ad = 'Islama Köfte'; Sehir = 'Sakarya'; Dosya = 'Islama köfte in Kadıköy.jpg'; Yerel = 'islama-kofte.jpg' }
    @{ Ad = 'Kabak Tatlısı (Adapazarı)'; Sehir = 'Sakarya'; Dosya = 'Kabak and kaymak.jpg'; Yerel = 'kabak-tatlisi-adapazari.jpg' }
    @{ Ad = 'Sinop Mantısı'; Sehir = 'Sinop'; Dosya = 'Sinop manti.jpg'; Yerel = 'sinop-mantisi.jpg' }
    @{ Ad = 'Sivas Köftesi'; Sehir = 'Sivas'; Dosya = 'Sivas Şehir Müzesi Preparing köfte 1640.jpg'; Yerel = 'sivas-koftesi.jpg' }
    @{ Ad = 'Sivas Katmeri'; Sehir = 'Sivas'; Dosya = 'Katmer - Sivas.jpg'; Yerel = 'sivas-katmeri.jpg' }
    @{ Ad = 'Tekirdağ Köftesi'; Sehir = 'Tekirdağ'; Dosya = 'TekirdağKofte.JPG'; Yerel = 'tekirdag-koftesi.jpg' }
    @{ Ad = 'Tokat Kebabı'; Sehir = 'Tokat'; Dosya = 'Tokat kebap.jpg'; Yerel = 'tokat-kebabi.jpg' }
    @{ Ad = 'Kuymak (Muhlama)'; Sehir = 'Trabzon'; Dosya = 'Çamlıhemşin -- Muhlama (5019844858).jpg'; Yerel = 'kuymak-muhlama.jpg' }
    @{ Ad = 'Akçaabat Köftesi'; Sehir = 'Trabzon'; Dosya = 'Akcaabatkofte.jpg'; Yerel = 'akcaabat-koftesi.jpg' }
    @{ Ad = 'Urfa Çiğ Köftesi'; Sehir = 'Şanlıurfa'; Dosya = 'Turkish çiğ köfte.jpg'; Yerel = 'urfa-cig-koftesi.jpg' }
    @{ Ad = 'Urfa Tepsi Kebabı'; Sehir = 'Şanlıurfa'; Dosya = 'Şanlıurfa tray kebab served with flatbread, ayran and bostana salad.jpg'; Yerel = 'urfa-tepsi-kebabi.jpg' }
    @{ Ad = 'Uşak Tarhanası'; Sehir = 'Uşak'; Dosya = 'Two kinds of tarhana.JPG'; Yerel = 'usak-tarhanasi.jpg' }
    @{ Ad = 'Van Otlu Peyniri'; Sehir = 'Van'; Dosya = 'Otlu peynir.jpg'; Yerel = 'van-otlu-peyniri.jpg' }
    @{ Ad = 'Van Keledoşu'; Sehir = 'Van'; Dosya = 'Keledoş 02.jpg'; Yerel = 'van-keledosu.jpg' }
    @{ Ad = 'Yozgat Testi Kebabı'; Sehir = 'Yozgat'; Dosya = 'TestiKebabGoreme.jpg'; Yerel = 'yozgat-testi-kebabi.jpg' }
    @{ Ad = 'Yozgat Arabaşı Çorbası'; Sehir = 'Yozgat'; Dosya = 'Arabaşı soup.jpg'; Yerel = 'yozgat-arabasi-corbasi.jpg' }
    @{ Ad = 'Afyon Keşkeği'; Sehir = 'Afyonkarahisar'; Dosya = 'Tokat keshkek.jpg'; Yerel = 'afyon-keskegi.jpg' }
    @{ Ad = 'Kars Kaşarı'; Sehir = 'Kars'; Dosya = 'Kaşar peyniri.jpg'; Yerel = 'kars-kasari.jpg' }
    @{ Ad = 'Tokat Yaprağı'; Sehir = 'Tokat'; Dosya = 'Etli yaprak sarma in Turkey.jpg'; Yerel = 'tokat-yapragi.jpg' }
    @{ Ad = 'Bayburt Kara Pancar Yemeği'; Sehir = 'Bayburt'; Dosya = 'Pancar soup.jpg'; Yerel = 'bayburt-kara-pancar-yemegi.jpg' }
    @{ Ad = 'Ardahan Çiçek Balı'; Sehir = 'Ardahan'; Dosya = 'Honey comb.jpg'; Yerel = 'ardahan-cicek-bali.jpg' }
    @{ Ad = 'Amasya Çöreği'; Sehir = 'Amasya'; Dosya = 'Çörek from Turkey.jpg'; Yerel = 'amasya-coregi.jpg' }
    @{ Ad = 'Aydın İnciri'; Sehir = 'Aydın'; Dosya = 'Figs.jpg'; Yerel = 'aydin-inciri.jpg' }
    @{ Ad = 'Kuru Patlıcan Dolması'; Sehir = 'Gaziantep'; Dosya = 'Kuru dolma.jpg'; Yerel = 'kuru-patlican-dolmasi.jpg' }
    @{ Ad = 'Kandırı Yoğurdu'; Sehir = 'Kocaeli'; Dosya = 'Joghurt.jpg'; Yerel = 'kandiri-yogurdu.jpg' }
    @{ Ad = 'Ordu Pidesi'; Sehir = 'Ordu'; Dosya = 'Karadeniz pide - panoramio.jpg'; Yerel = 'ordu-pidesi.jpg' }
    @{ Ad = 'Trabzon Pidesi'; Sehir = 'Trabzon'; Dosya = 'Turkish pide from the Black Sea Region.jpg'; Yerel = 'trabzon-pidesi.jpg' }
    @{ Ad = 'Yalova Sütlüsü'; Sehir = 'Yalova'; Dosya = 'Hamsiköy sütlacı.jpg'; Yerel = 'yalova-sutlusu.jpg' }
    @{ Ad = 'Safranbolu Bükmesi'; Sehir = 'Karabük'; Dosya = 'Bükme.JPG'; Yerel = 'safranbolu-bukmesi.jpg' }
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
    $resimYolu = '/images/yemekler/wiki/' + $y.Yerel
    if ($mevcut.ContainsKey($resimYolu)) { $atlanan++; continue }
    Write-Host ("[{0}/{1}] {2} ({3})" -f $i, $liste.Count, $y.Ad, $y.Sehir)
    try {
        $baslik = [uri]::EscapeDataString('File:' + $y.Dosya)
        $api = "https://commons.wikimedia.org/w/api.php?action=query&format=json&prop=imageinfo&iiprop=url|extmetadata|size&iiurlwidth=960&titles=$baslik"
        $cevap = Istek { Invoke-RestMethod -Uri $api -UserAgent $ua }
        $sayfa = $cevap.query.pages.PSObject.Properties | Select-Object -First 1 -ExpandProperty Value
        $ii = $sayfa.imageinfo[0]
        # Küçük orijinallerde Commons orijinal dosyayı verir (yavaş sunucu); küçültülmüş kopyayı zorla
        if ((-not $ii.thumburl -or $ii.thumburl -notmatch '/thumb/') -and $ii.width -gt 100) {
            $api2 = $api -replace 'iiurlwidth=960', ('iiurlwidth=' + [Math]::Min(960, [int]$ii.width - 1))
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
