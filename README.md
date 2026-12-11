![TimeSort](screenshot.png)
![TimeSort](screenshot2.png)
![TimeSort](screenshot3.png)

# TimeSort - Organize Your Messy Photos by Date
# TimeSort - Dağınık Fotoğraflarını Tarihe Göre Düzenle

[🇬🇧 English](#-english) | [🇹🇷 Türkçe](#-türkçe)

---

## 🇬🇧 English

TimeSort automatically sorts thousands of mixed photos and videos into YEAR / MONTH folders by the date they were taken.

Photos from your phone, camera and WhatsApp all end up mixed in one folder. TimeSort finds the date each photo was taken and sorts them into folders like 2023 / 05, without you doing anything.

### Features

- Automatic Sorting: Creates YEAR / MONTH folders e.g. 2024 / 08
- Smart Date Detection (3 steps):
    1. EXIF DateTimeOriginal / DateTimeDigitized
    2. Date from file name e.g. IMG_20230815, 2023-08-15, 15.08.2023
    3. File Creation / Last Write Date (earliest one)
- Copy or Move: MOVE by default. If you check MOVE, originals are deleted from source after successful transfer.
- Duplicate Protection: If a file with same name + same size already exists in target, it is skipped [SKIP].
- Auto Rename: If name exists but size is different, saves as photo (1).jpg, photo (2).jpg
- Folder Scan: Adds all subfolders recursively.
- Log File: Every run creates log_yyyy-MM-dd_HH-mm.txt in target folder.
- Bilingual: Turkish / English, language is saved in settings.json
- 100+ Formats: JPG, PNG, WEBP, HEIC, RAW (CR2, CR3, NEF, ARW, DNG), PSD, PDF, MP4, MOV, MKV, AVI and many more.

### How to Use

1. Click Add Files or Add Folder
2. Select Target Folder
3. Check MOVE only if you want to delete from source
4. Click START ORGANIZING

Example result:

    Target/
    ├── 2022/
    │   ├── 07/
    │   └── 12/
    ├── 2023/
    │   └── 05/
    ├── 2024/
    │   └── 08/
    └── log_2026-12-11_20-30.txt

### Installation

#### For Users

1. Go to [Releases](https://github.com/demir77/TimeSort/releases)
2. Download for your system:
   - **Windows:** `TimeSort-Windows.zip` -> Unzip -> Run `TimeSort.exe`
   - **Linux:** `TimeSort-Linux.zip` -> Unzip -> Run `./TimeSort`
3. No installation needed.

#### For Developers

    git clone https://github.com/demir77/TimeSort.git
    cd TimeSort
    dotnet restore
    dotnet run

Requirements: .NET 8.0+, Windows 10/11, Linux (Debian / Ubuntu / etc.)

---

## 🇹🇷 Türkçe

TimeSort, binlerce karışık fotoğraf ve videonu çekildiği tarihe göre otomatik olarak YIL / AY klasörlerine ayırır.

Telefonundan, kamerandan, WhatsApp'tan gelen binlerce fotoğraf hep tek klasörde karışır. TimeSort, her fotoğrafın çekildiği tarihi bulur ve seni uğraştırmadan 2023 / 05 gibi klasörlere ayırır.

### Özellikler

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
- Çift Dil: Türkçe / İngilizce, dil seçimi settings.json içinde saklanır.
- 100+ Format: JPG, PNG, WEBP, HEIC, RAW (CR2, CR3, NEF, ARW, DNG), PSD, PDF, MP4, MOV, MKV, AVI ve çok daha fazlası.

### Nasıl Kullanılır?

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

### Kurulum

#### Kullanıcılar İçin

1. [Releases](https://github.com/demir77/TimeSort/releases) sayfasına git
2. Sistemine uygun olanı indir:
   - **Windows:** `TimeSort-Windows.zip` -> Zip'ten çıkar -> `TimeSort.exe` çalıştır
   - **Linux:** `TimeSort-Linux.zip` -> Zip'ten çıkar -> `./TimeSort` çalıştır
3. Kurulum gerekmez.

#### Geliştiriciler İçin

    git clone https://github.com/demir77/TimeSort.git
    cd TimeSort
    dotnet restore
    dotnet run

Gereksinim: .NET 8.0+, Windows 10/11, Linux (Debian / Ubuntu / vb.)

---

## Tech Stack / Kullanılan Teknolojiler

- C# + Avalonia UI - Cross-platform (Windows + Linux) / Çapraz platform
- MetadataExtractor - for EXIF reading / EXIF okumak için
- System.Text.Json - for settings / ayarları saklamak için

## Supported Formats / Desteklenen Formatlar

Photos / Fotoğraflar: jpg, jpeg, png, webp, avif, gif, bmp, tiff, tif, heic, heif, raw, cr2, cr3, nef, arw, dng, orf, rw2, psd, psb, xcf, tga, ico, jxl, jp2, svg, eps, ai, pdf, cdr, wmf, emf, dxf, dwg, indd

Videos / Videolar: mp4, m4v, mov, avi, mkv, webm, wmv, asf, flv, mpg, mpeg, mp2, 3gp, 3g2, ts, mts, m2ts, vob, ogv, rm, rmvb, divx, swf, mxf, hevc, h264, h265

## Contact / İletişim

✉️ [mehmetdemir1903@gmail.com](mailto:mehmetdemir1903@gmail.com)
🔗 [linkedin.com/in/mehmet-demir-b557791a6](https://www.linkedin.com/in/mehmet-demir-b557791a6)

## License / Lisans

MIT