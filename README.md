# TimeSort - Organize Your Messy Photos by Date

TimeSort automatically sorts thousands of mixed photos and videos into YEAR / MONTH folders by the date they were taken.

Photos from your phone, camera and WhatsApp all end up mixed in one folder. TimeSort finds the date each photo was taken and sorts them into folders like 2023 / 05, without you doing anything.

## Features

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
- Bilingual: Turkish / English, language is saved in %AppData%\TimeSort\settings.json
- 100+ Formats: JPG, PNG, WEBP, HEIC, RAW (CR2, CR3, NEF, ARW, DNG), PSD, PDF, MP4, MOV, MKV, AVI and many more.

## How to Use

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

## Installation

### For Users

1. Download latest TimeSort.exe from Releases
2. Run it. No installation needed.

### For Developers

    git clone https://github.com/YOUR_USERNAME/TimeSort.git
    cd TimeSort
    dotnet restore
    dotnet run

Requirements: .NET 8.0+, Windows 10/11

## Tech Stack

- C# WinForms
- MetadataExtractor - for EXIF reading
- System.Text.Json - for settings

## Supported Formats

Photos: jpg, jpeg, png, webp, avif, gif, bmp, tiff, tif, heic, heif, raw, cr2, cr3, nef, arw, dng, orf, rw2, psd, psb, xcf, tga, ico, jxl, jp2, svg, eps, ai, pdf, cdr, wmf, emf, dxf, dwg, indd

Videos: mp4, m4v, mov, avi, mkv, webm, wmv, asf, flv, mpg, mpeg, mp2, 3gp, 3g2, ts, mts, m2ts, vob, ogv, rm, rmvb, divx, swf, mxf, hevc, h264, h265

## License

MIT