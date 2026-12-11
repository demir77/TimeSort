# TimeSort - Dağınık Fotoğraflarını Tarihe Göre Düzenle

TimeSort, binlerce karışık fotoğraf ve videonu çekildiği tarihe göre otomatik olarak YIL / AY klasörlerine ayırır.

Telefonundan, kamerandan, WhatsApp'tan gelen binlerce fotoğraf hep tek klasörde karışır. TimeSort, her fotoğrafın çekildiği tarihi bulur ve seni uğraştırmadan 2023 / 05 gibi klasörlere ayırır.

## Özellikler

- Otomatik Sıralama: YIL / AY klasörleri oluşturur örn: 2024 / 08
- Akıllı Tarih Bulma (3 aşamalı):
    1. EXIF DateTimeOriginal / DateTimeDigitized
    2. Dosya adından tarih örn: IMG_20230815, 2023-08-15, 15.08.2023
    3. Dosya Oluşturma / Değiştirme Tarihi (en eskisi)
- Kopyala veya Taşı: Varsayılan Taşı'dır. TAŞI'yı işaretlersen başarılı aktarımdan sonra kaynak silinir.
- Tekrar Koruması: Hedefte aynı isim + aynı boyutta dosya varsa atlanır [SKIP].
- Otomatik Yeniden Adlandırma: İsim aynı ama boyut farklıysa fotoğraf (1).jpg olarak kaydeder.
- Klasör Tarama: Alt klasörleri de dahil tarar.
- Log Dosyası: Her çalıştırmada hedef klasöre log_yyyy-MM-dd_HH-mm.txt oluşturur.
- Çift Dil: Türkçe / İngilizce, dil seçimi %AppData%\TimeSort\settings.json içinde saklanır.
- 100+ Format: JPG, PNG, WEBP, HEIC, RAW (CR2, CR3, NEF, ARW, DNG), PSD, PDF, MP4, MOV, MKV, AVI ve çok daha fazlası.

## Nasıl Kullanılır?

1. Dosya Ekle veya Klasör Ekle'ye tıkla
2. Hedef Klasör seç
3. Kaynaktan silmek istiyorsan TAŞI'yı işaretle
4. DÜZENLEMEYİ BAŞLAT'a tıkla

Örnek sonuç:

    Hedef/
    ├── 2022/
    │   ├── 07/
    │   └── 12/
    ├── 2023/
    │   └── 05/
    ├── 2024/
    │   └── 08/
    └── log_2026-12-11_20-30.txt

## Kurulum

### Kullanıcılar İçin

1. Releases kısmından son TimeSort.exe'yi indir
2. Çalıştır. Kurulum gerekmez.

### Geliştiriciler İçin

    git clone https://github.com/KULLANICI_ADIN/TimeSort.git
    cd TimeSort
    dotnet restore
    dotnet run

Gereksinim: .NET 8.0+, Windows 10/11

## Kullanılan Teknolojiler

- C# WinForms
- MetadataExtractor - EXIF okumak için
- System.Text.Json - ayarları saklamak için

## Desteklenen Formatlar

Fotoğraflar: jpg, jpeg, png, webp, avif, gif, bmp, tiff, tif, heic, heif, raw, cr2, cr3, nef, arw, dng, orf, rw2, psd, psb, xcf, tga, ico, jxl, jp2, svg, eps, ai, pdf, cdr, wmf, emf, dxf, dwg, indd

Videolar: mp4, m4v, mov, avi, mkv, webm, wmv, asf, flv, mpg, mpeg, mp2, 3gp, 3g2, ts, mts, m2ts, vob, ogv, rm, rmvb, divx, swf, mxf, hevc, h264, h265

## Lisans

MIT