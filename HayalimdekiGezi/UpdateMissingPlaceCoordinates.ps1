param(
    [Parameter(Mandatory = $true)]
    [string]$InputPath,
    [string]$ConfigPath
)

$ErrorActionPreference = 'Stop'
$apiKey = $env:ORS_API_KEY
if ([string]::IsNullOrWhiteSpace($apiKey) -and -not [string]::IsNullOrWhiteSpace($ConfigPath)) {
    if (-not (Test-Path -LiteralPath $ConfigPath)) { throw "Ayar dosyası bulunamadı: $ConfigPath" }
    $configuration = Get-Content -LiteralPath $ConfigPath -Raw -Encoding UTF8 | ConvertFrom-Json
    if ($configuration.OpenRouteService) { $apiKey = [string]$configuration.OpenRouteService.ApiKey }

    if ([string]::IsNullOrWhiteSpace($apiKey)) {
        $configDirectory = Split-Path -Parent ([System.IO.Path]::GetFullPath($ConfigPath))
        $projectFile = Get-ChildItem -LiteralPath $configDirectory -Filter '*.csproj' -File | Select-Object -First 1
        if ($projectFile) {
            [xml]$projectXml = Get-Content -LiteralPath $projectFile.FullName -Raw -Encoding UTF8
            $userSecretsNode = $projectXml.SelectSingleNode("//*[local-name()='UserSecretsId']")
            if ($userSecretsNode -and -not [string]::IsNullOrWhiteSpace($userSecretsNode.InnerText)) {
                $secretsPath = Join-Path $env:APPDATA ("Microsoft\UserSecrets\{0}\secrets.json" -f $userSecretsNode.InnerText.Trim())
                if (Test-Path -LiteralPath $secretsPath) {
                    $secrets = Get-Content -LiteralPath $secretsPath -Raw -Encoding UTF8 | ConvertFrom-Json
                    if ($secrets.OpenRouteService) { $apiKey = [string]$secrets.OpenRouteService.ApiKey }
                }
            }
        }
    }
}
if ([string]::IsNullOrWhiteSpace($apiKey)) {
    throw 'ORS_API_KEY tanımlı değil. -ConfigPath ile appsettings.json dosyasını göster veya ortam değişkenini yerel ayarla. Anahtarı dosyaya veya sohbete yazma.'
}

if (-not (Test-Path -LiteralPath $InputPath)) {
    throw "Girdi dosyası bulunamadı: $InputPath"
}

function Normalize-Text([string]$Value) {
    if ([string]::IsNullOrWhiteSpace($Value)) { return '' }
    $s = $Value.ToLowerInvariant().Replace('ı','i').Replace('ş','s').Replace('ğ','g').Replace('ü','u').Replace('ö','o').Replace('ç','c')
    $s = [regex]::Replace($s.Normalize([Text.NormalizationForm]::FormD), '\p{Mn}', '')
    return [regex]::Replace($s, '[^a-z0-9]+', ' ').Trim()
}

function Get-TokenOverlap([string]$Left, [string]$Right) {
    $generic = @('tarihi','antik','kenti','kent','oren','yeri','muzesi','camii','cami','kilisesi','koyu','kopru','milli','parki','tabiat','vadisi','gol','golu','selalesi','kalesi','turbe','turbe','yaylasi','magarasi','kanyonu','tumulusu','merkezi','ve','ile','the')
    $a = @((Normalize-Text $Left) -split '\s+' | Where-Object { $_.Length -gt 2 -and $_ -notin $generic } | Select-Object -Unique)
    $b = @((Normalize-Text $Right) -split '\s+' | Where-Object { $_.Length -gt 2 -and $_ -notin $generic } | Select-Object -Unique)
    if ($a.Count -eq 0 -or $b.Count -eq 0) { return 0.0 }
    $common = @($a | Where-Object { $b -contains $_ }).Count
    $union = @(@($a + $b) | Select-Object -Unique).Count
    if ($union -eq 0) { return 0.0 }
    return [double]$common / [double]$union
}

$records = [System.Collections.Generic.List[object]]::new()
foreach ($line in Get-Content -LiteralPath $InputPath -Encoding UTF8) {
    if ([string]::IsNullOrWhiteSpace($line)) { continue }
    $parts = $line -split "`t", 6
    if ($parts.Count -lt 5) { throw "Beklenmeyen TSV satırı: $line" }
    $id = 0
    if (-not [int]::TryParse($parts[0], [ref]$id)) { throw "Geçersiz kayıt ID'si: $($parts[0])" }
    $records.Add([pscustomobject]@{ Id=$id; Name=$parts[1].Trim(); City=$parts[2].Trim(); Lat=$parts[3].Trim(); Lon=$parts[4].Trim() })
}

$basePath = [System.IO.Path]::GetDirectoryName([System.IO.Path]::GetFullPath($InputPath))
$csvPath = Join-Path $basePath 'Koordinat_Onizleme.csv'
$sqlPath = Join-Path $basePath 'Koordinat_Guncelleme.sql'
$results = [System.Collections.Generic.List[object]]::new()
$updates = [System.Collections.Generic.List[string]]::new()
$endpoint = 'https://api.heigit.org/pelias/v1/search'
$index = 0

foreach ($record in $records) {
    $index++
    $query = "$($record.Name), $($record.City), Türkiye"
    $uri = $endpoint + '?text=' + [uri]::EscapeDataString($query) + '&size=3&boundary.country=TR'
    $feature = $null
    $errorText = ''

    try {
        $response = Invoke-RestMethod -Method Get -Uri $uri -Headers @{ Authorization = $apiKey } -TimeoutSec 30
        if ($response.features -and $response.features.Count -gt 0) {
            $eligible = @()
            foreach ($candidate in $response.features) {
                $candidateProps = $candidate.properties
                $candidateName = [string]$candidateProps.name
                $candidateLabel = [string]$candidateProps.label
                $candidateLayer = [string]$candidateProps.layer
                $candidateCountry = [string]$candidateProps.country_a
                $candidateConfidence = 0.0
                if ($null -ne $candidateProps.confidence) { $candidateConfidence = [double]$candidateProps.confidence }
                $candidateScore = Get-TokenOverlap $record.Name $(if ($candidateName) { $candidateName } else { $candidateLabel })

                $adminText = @(
                    [string]$candidateProps.locality,
                    [string]$candidateProps.county,
                    [string]$candidateProps.localadmin,
                    [string]$candidateProps.region,
                    $candidateLabel
                ) -join ' | '
                $normalizedCity = Normalize-Text $record.City
                $normalizedAdmin = Normalize-Text $adminText
                $cityMatch = ($normalizedAdmin -match ('(^|\s|\|)' + [regex]::Escape($normalizedCity) + '(\s|\||$)'))

                $candidateCoords = $candidate.geometry.coordinates
                $candidateLon = [double]$candidateCoords[0]
                $candidateLat = [double]$candidateCoords[1]
                $candidateInBounds = ($candidateLat -ge 35.0 -and $candidateLat -le 43.5 -and $candidateLon -ge 25.0 -and $candidateLon -le 45.0)
                $candidateCountryOk = ($candidateCountry -eq 'TUR' -or $candidateLabel -match '(?i)Türkiye|Turkey')
                $candidateLayerOk = ($candidateLayer -eq 'venue' -or $candidateLayer -eq 'address')

                if ($candidateInBounds -and $candidateCountryOk -and $candidateLayerOk -and $cityMatch -and $candidateConfidence -ge 0.82 -and $candidateScore -ge 0.8) {
                    $eligible += [pscustomobject]@{ Feature=$candidate; Score=$candidateScore; CityMatch=$true }
                }
            }
            if ($eligible.Count -gt 0) {
                $feature = ($eligible | Sort-Object Score -Descending | Select-Object -First 1).Feature
            } elseif ($response.features.Count -gt 0) {
                $feature = $response.features[0]
            }
        }
    }
    catch {
        $errorText = $_.Exception.Message
    }

    if ($feature) {
        $properties = $feature.properties
        $longitude = [double]$feature.geometry.coordinates[0]
        $latitude = [double]$feature.geometry.coordinates[1]
        $label = [string]$properties.label
        $matchName = [string]$properties.name
        $layer = [string]$properties.layer
        $country = [string]$properties.country_a
        $confidence = 0.0
        if ($null -ne $properties.confidence) { $confidence = [double]$properties.confidence }
        $matchScore = Get-TokenOverlap $record.Name $(if ($matchName) { $matchName } else { $label })
        $inTurkeyBounds = ($latitude -ge 35.0 -and $latitude -le 43.5 -and $longitude -ge 25.0 -and $longitude -le 45.0)
        $countryOk = ($country -eq 'TUR' -or $label -match '(?i)Türkiye|Turkey')
        $layerOk = ($layer -eq 'venue' -or $layer -eq 'address')
        $adminText = @([string]$properties.locality,[string]$properties.county,[string]$properties.localadmin,[string]$properties.region,$label) -join ' | '
        $normalizedCity = Normalize-Text $record.City
        $normalizedAdmin = Normalize-Text $adminText
        $cityMatch = ($normalizedAdmin -match ('(^|\s|\|)' + [regex]::Escape($normalizedCity) + '(\s|\||$)'))
        $sqlReady = ($inTurkeyBounds -and $countryOk -and $layerOk -and $confidence -ge 0.82 -and $matchScore -ge 0.8 -and $cityMatch)
        $status = if ($sqlReady) { 'SQL hazır - yine de CSV satırını kontrol et' } else { 'Elle kontrol et; SQL içine alınmadı' }

        if ($inTurkeyBounds) {
            $latText = $latitude.ToString('0.000000', [Globalization.CultureInfo]::InvariantCulture)
            $lonText = $longitude.ToString('0.000000', [Globalization.CultureInfo]::InvariantCulture)
            if ($sqlReady) {
                $updates.Add("UPDATE dbo.Ilceler SET Enlem = $latText, Boylam = $lonText WHERE Id = $($record.Id) AND Enlem IS NULL AND Boylam IS NULL;")
            }
        }

        $results.Add([pscustomobject]@{
            Id=$record.Id; YerAdi=$record.Name; Sehir=$record.City; Enlem=$latitude; Boylam=$longitude
            EslesenAd=$matchName; Katman=$layer; Ulke=$country; EslesenIl=$properties.region; EslesenIlce=$properties.locality
            SehirEslesmesi=$cityMatch; Guven=$confidence; AdBenzerligi=$matchScore
            Etiket=$label; SQLHazir=$sqlReady; Durum=$status
        })
    }
    else {
        $results.Add([pscustomobject]@{
            Id=$record.Id; YerAdi=$record.Name; Sehir=$record.City; Enlem=''; Boylam=''
            EslesenAd=''; Katman=''; Ulke=''; EslesenIl=''; EslesenIlce=''; SehirEslesmesi=$false; Guven=0; AdBenzerligi=0
            Etiket=''; SQLHazir=$false; Durum=if ($errorText) { "API hatası: $errorText" } else { 'Sonuç bulunamadı' }
        })
    }

    Write-Progress -Activity 'Yer koordinatları aranıyor' -Status "$index / $($records.Count): $($record.Name)" -PercentComplete (($index / [math]::Max(1,$records.Count)) * 100)
    if ($index -lt $records.Count) { Start-Sleep -Milliseconds 1100 }
}

$results | Export-Csv -LiteralPath $csvPath -NoTypeInformation -Encoding UTF8
$sqlLines = @(
    '-- Önizleme CSV dosyasını kontrol etmeden çalıştırma.'
    '-- Yalnızca yüksek güvenli venue/address eşleşmeleri eklendi.'
    'SET XACT_ABORT ON;'
    'BEGIN TRANSACTION;'
    $updates
    'SELECT @@ROWCOUNT AS Son_Update_Etki_Satir;'
    '-- Sonuçları kontrol ettikten sonra COMMIT TRANSACTION; çalıştır.'
    '-- Hata/yanlış eşleşme varsa ROLLBACK TRANSACTION; çalıştır.'
)
Set-Content -LiteralPath $sqlPath -Value ($sqlLines -join [Environment]::NewLine) -Encoding UTF8

$readyCount = @($results | Where-Object { $_.SQLHazir }).Count
$reviewCount = $records.Count - $readyCount
Write-Host "Bitti. Girdi: $($records.Count) kayıt; SQL'e hazır: $readyCount; elle kontrol: $reviewCount"
Write-Host "CSV: $csvPath"
Write-Host "SQL: $sqlPath"
Write-Host 'SQL dosyası COMMIT içermez; satırları kontrol etmeden çalıştırma.'
