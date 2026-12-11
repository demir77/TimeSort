using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using MetadataExtractor;
using MetadataExtractor.Formats.Exif;
using Directory = System.IO.Directory;
using TextBlock = Avalonia.Controls.TextBlock;
using System.Diagnostics;

namespace TimeSort.Avalonia;

public partial class MainWindow : Window
{
    ObservableCollection<string> secilenDosyalar = new();
    HashSet<string> secilenDosyalarSet = new(StringComparer.OrdinalIgnoreCase);
    ObservableCollection<string> logList = new();
    string logDosyaYolu = "";
    object logKilit = new();

    string[] fotoUzantilar = { ".jpg", ".jpeg", ".png", ".webp", ".avif", ".gif", ".bmp", ".tiff", ".tif", ".heic", ".heif", ".raw", ".cr2", ".cr3", ".nef", ".arw", ".dng", ".orf", ".rw2", ".psd", ".psb", ".xcf", ".tga", ".ico", ".cur", ".dds", ".exr", ".hdr", ".pbm", ".pgm", ".ppm", ".pnm", ".jxl", ".jp2", ".svg", ".eps", ".ai", ".pdf", ".cdr", ".wmf", ".emf", ".dxf", ".dwg", ".indd" };
    string[] videoUzantilar = { ".mp4", ".m4v", ".m4p", ".mov", ".qt", ".avi", ".mkv", ".webm", ".wmv", ".asf", ".flv", ".f4v", ".f4p", ".f4a", ".f4b", ".mpg", ".mpeg", ".mp2", ".mpe", ".mpv", ".m1v", ".m2v", ".3gp", ".3g2", ".3gpp", ".3gp2", ".ts", ".mts", ".m2ts", ".vob", ".ogv", ".ogg", ".ogm", ".rm", ".rmvb", ".divx", ".xvid", ".swf", ".gifv", ".mng", ".yuv", ".amv", ".svi", ".mxf", ".roq", ".nsv", ".mod", ".tod", ".drc", ".viv", ".hevc", ".h264", ".h265" };
    string[] tumUzantilar;

    string aktifDil = "EN";
    string ayarKlasoru => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TimeSort");
    string dilDosyasi => Path.Combine(ayarKlasoru, "settings.json");

    public MainWindow()
    {
        InitializeComponent();
        tumUzantilar = fotoUzantilar.Concat(videoUzantilar).ToArray();
        lstSecilenler.ItemsSource = secilenDosyalar;
        lstLog.ItemsSource = logList;
        DiliYukle();
    }

    void ListeyiGuncelle()
    {
        if (lblSayi == null) return;
        lblSayi.Text = aktifDil == "EN" ? $"{secilenDosyalar.Count} files selected" : $"{secilenDosyalar.Count} dosya seçili";
    }

    void Log(string msg)
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (logList.Count > 500) logList.RemoveAt(0);
            logList.Add(msg);
        });
        if (!string.IsNullOrEmpty(logDosyaYolu))
        {
            lock (logKilit)
            {
                try { File.AppendAllText(logDosyaYolu, $"{DateTime.Now:HH:mm:ss} {msg}\r\n"); } catch { }
            }
        }
    }

    async void BtnDosyaEkle_Click(object sender, RoutedEventArgs e)
    {
        var top = TopLevel.GetTopLevel(this);
        if (top == null) return;
        var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = aktifDil == "EN" ? "Select Photos and Videos" : "Fotoğraf ve Video Seç",
            AllowMultiple = true,
            FileTypeFilter = new[] { new FilePickerFileType("Fotoğraf ve Video") { Patterns = tumUzantilar.Select(x => "*" + x).ToArray() } }
        });
        foreach (var f in files)
        {
            var path = f.TryGetLocalPath();
            if (path != null && secilenDosyalarSet.Add(path))
                secilenDosyalar.Add(path);
        }
        ListeyiGuncelle();
    }

    async void BtnKlasorEkle_Click(object sender, RoutedEventArgs e)
    {
        var top = TopLevel.GetTopLevel(this);
        if (top == null) return;
        var klasorler = await top.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = aktifDil == "EN" ? "Select photo / video folder" : "Fotoğraf / Video klasörünü seç", AllowMultiple = false });
        if (klasorler.Count == 0) return;
        var root = klasorler[0].TryGetLocalPath();
        if (root == null) return;

        lblDurum.Text = aktifDil == "EN" ? "Scanning folder..." : "Klasör taranıyor...";
        await Task.Run(() =>
        {
            var yigin = new Stack<string>();
            yigin.Push(root);
            while (yigin.Count > 0)
            {
                string k = yigin.Pop();
                try { foreach (var alt in Directory.GetDirectories(k)) yigin.Push(alt); } catch { continue; }
                string[] dosyalar;
                try { dosyalar = Directory.GetFiles(k); } catch { continue; }
                foreach (var f in dosyalar)
                {
                    string ext = Path.GetExtension(f).Trim().ToLowerInvariant();
                    if (!tumUzantilar.Contains(ext)) continue;
                    lock (secilenDosyalarSet)
                    {
                        if (secilenDosyalarSet.Add(f))
                            Dispatcher.UIThread.Post(() => secilenDosyalar.Add(f));
                    }
                }
            }
        });
        ListeyiGuncelle();
        lblDurum.Text = aktifDil == "EN" ? "Ready." : "Hazır.";
    }

    void BtnTemizle_Click(object sender, RoutedEventArgs e)
    {
        secilenDosyalar.Clear(); secilenDosyalarSet.Clear(); logList.Clear();
        txtHedef.Text = ""; progress.Value = 0;
        lblDurum.Text = aktifDil == "EN" ? "Ready." : "Hazır.";
        chkTasi.IsChecked = true;
        ListeyiGuncelle();
    }

    async void BtnHedefSec_Click(object sender, RoutedEventArgs e)
    {
        var top = TopLevel.GetTopLevel(this);
        if (top == null) return;
        var klasorler = await top.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = "Hedef Klasör" });
        if (klasorler.Count > 0) txtHedef.Text = klasorler[0].TryGetLocalPath();
    }

    async void BtnBasla_Click(object sender, RoutedEventArgs e)
    {
        if (secilenDosyalar.Count == 0) { lblDurum.Text = aktifDil == "EN" ? "First add photos or videos." : "Önce fotoğraf veya video ekle."; return; }
        if (!Directory.Exists(txtHedef.Text)) { lblDurum.Text = aktifDil == "EN" ? "First select target folder." : "Önce hedef klasörü seç."; return; }

        btnBasla.IsEnabled = false;
        logList.Clear();

        string hedefKlasor = txtHedef.Text;
        bool tasiMi = chkTasi.IsChecked == true;

        logDosyaYolu = Path.Combine(hedefKlasor, $"log_{DateTime.Now:yyyy-MM-dd_HH-mm}.txt");
        try { File.WriteAllText(logDosyaYolu, $"TimeSort Log - {DateTime.Now}\r\nHedef: {hedefKlasor}\r\nToplam: {secilenDosyalar.Count} dosya\r\n\r\n"); } catch { logDosyaYolu = ""; }

        var islenecekler = secilenDosyalar.ToList();
        int sayac = 0;
        progress.Maximum = islenecekler.Count;
        progress.Value = 0;

        await Task.Run(async () =>
        {
            foreach (var dosya in islenecekler)
            {
                try
                {
                    if (!File.Exists(dosya)) continue;
                    var (tarih, kaynak) = TarihiAl(dosya);
                    string ayKlasoru = Path.Combine(hedefKlasor, tarih.Year.ToString(), tarih.Month.ToString("00"));
                    Directory.CreateDirectory(ayKlasoru);
                    string hedefDosya = Path.Combine(ayKlasoru, Path.GetFileName(dosya));
                    bool atlandi = false;
                    long kaynakBoyut = new FileInfo(dosya).Length;
                    if (File.Exists(hedefDosya) && new FileInfo(hedefDosya).Length == kaynakBoyut)
                    {
                        atlandi = true;
                        Log($"[SKIP] {Path.GetFileName(dosya)} zaten var, atlandı");
                    }
                    else if (File.Exists(hedefDosya))
                    {
                        string ad = Path.GetFileNameWithoutExtension(dosya);
                        string ext = Path.GetExtension(dosya);
                        int i = 1;
                        while (File.Exists(hedefDosya))
                        {
                            if (new FileInfo(hedefDosya).Length == kaynakBoyut) { atlandi = true; Log($"[SKIP] {Path.GetFileName(hedefDosya)} zaten var"); break; }
                            hedefDosya = Path.Combine(ayKlasoru, $"{ad} ({i}){ext}"); i++;
                        }
                    }
                    if (atlandi) { sayac++; Dispatcher.UIThread.Post(() => progress.Value = sayac); continue; }
                    if (tasiMi)
                    {
                        try { File.Move(dosya, hedefDosya); }
                        catch { await DosyayiKopyalaAsync(dosya, hedefDosya); File.Delete(dosya); }
                    }
                    else await DosyayiKopyalaAsync(dosya, hedefDosya);
                    string tur = videoUzantilar.Contains(Path.GetExtension(dosya).ToLower()) ? (aktifDil == "EN" ? "VIDEO" : "VİDEO") : (aktifDil == "EN" ? "PHOTO" : "FOTO");
                    Log($"[{tur} - {kaynak}] {Path.GetFileName(dosya)} -> {tarih.Year}/{tarih.Month:00}");
                }
                catch (Exception ex) { Log($"HATA: {Path.GetFileName(dosya)} - {ex.Message}"); }
                sayac++;
                Dispatcher.UIThread.Post(() => progress.Value = sayac);
            }
        });

        Log($"Bitti! {sayac} dosya işlendi.");
        lblDurum.Text = aktifDil == "EN" ? $"Done! {sayac} files organized." : $"Bitti! {sayac} dosya düzenlendi.";
        btnBasla.IsEnabled = true;
        secilenDosyalar.Clear(); secilenDosyalarSet.Clear(); ListeyiGuncelle();
    }

    async Task DosyayiKopyalaAsync(string kaynak, string hedef)
    {
        using var src = new FileStream(kaynak, FileMode.Open, FileAccess.Read, FileShare.Read, 1024 * 1024, true);
        using var dst = new FileStream(hedef, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1024 * 1024, true);
        await src.CopyToAsync(dst);
    }

    (DateTime Tarih, string Kaynak) TarihiAl(string dosya)
    {
        string dosyaAdi = Path.GetFileNameWithoutExtension(dosya);
        string ext = Path.GetExtension(dosya).ToLower();
        bool videoMu = videoUzantilar.Contains(ext);
        if (!videoMu)
        {
            var exif = ExifTarihiAl(dosya);
            if (exif.HasValue) return (exif.Value, "EXIF");
            if (DosyaAdindanTarihBul(dosyaAdi, out DateTime ad)) return (ad, aktifDil == "EN" ? "File Name" : "Dosya Adı");
            return (DosyaTarihiAl(dosya), aktifDil == "EN" ? "File Date" : "Dosya Tarihi");
        }
        if (DosyaAdindanTarihBul(dosyaAdi, out DateTime vAd)) return (vAd, aktifDil == "EN" ? "File Name" : "Dosya Adı");
        return (DosyaTarihiAl(dosya), aktifDil == "EN" ? "File Date" : "Dosya Tarihi");
    }

    DateTime? ExifTarihiAl(string dosya)
    {
        try
        {
            var dirs = ImageMetadataReader.ReadMetadata(dosya);
            var subIfd = dirs.OfType<ExifSubIfdDirectory>().FirstOrDefault();
            if (subIfd != null)
            {
                if (subIfd.TryGetDateTime(ExifSubIfdDirectory.TagDateTimeOriginal, out DateTime dt) && dt <= DateTime.Now) return dt;
                if (subIfd.TryGetDateTime(ExifSubIfdDirectory.TagDateTimeDigitized, out DateTime dt2) && dt2 <= DateTime.Now) return dt2;
            }
        }
        catch { }
        return null;
    }

    DateTime DosyaTarihiAl(string dosya)
    {
        var o = File.GetCreationTime(dosya); var d = File.GetLastWriteTime(dosya);
        return o < d ? o : d;
    }

    bool DosyaAdindanTarihBul(string dosyaAdi, out DateTime tarih)
    {
        tarih = DateTime.MinValue;
        string[] desenler =
        {
            @"(?<!\d)(20\d{2})(0[1-9]|1[0-2])(0[1-9]|[12]\d|3[01])(?!\d)",
            @"(?<!\d)(20\d{2})[-_.](0[1-9]|1[0-2])[-_.](0[1-9]|[12]\d|3[01])(?!\d)",
            @"(?<!\d)(0[1-9]|[12]\d|3[01])[-_.](0[1-9]|1[0-2])[-_.](20\d{2})(?!\d)",
            @"(?<!\d)(20\d{2})[-_.]([1-9]|1[0-2])[-_.]([1-9]|[12]\d|3[01])(?!\d)",
        };
        var m1 = Regex.Match(dosyaAdi, desenler[0]);
        if (m1.Success && TarihGecerliMi(m1.Groups[1].Value, m1.Groups[2].Value, m1.Groups[3].Value, out tarih)) return true;
        var m2 = Regex.Match(dosyaAdi, desenler[1]);
        if (m2.Success && TarihGecerliMi(m2.Groups[1].Value, m2.Groups[2].Value, m2.Groups[3].Value, out tarih)) return true;
        var m3 = Regex.Match(dosyaAdi, desenler[2]);
        if (m3.Success && TarihGecerliMi(m3.Groups[3].Value, m3.Groups[2].Value, m3.Groups[1].Value, out tarih)) return true;
        var m4 = Regex.Match(dosyaAdi, desenler[3]);
        if (m4.Success && TarihGecerliMi(m4.Groups[1].Value, m4.Groups[2].Value, m4.Groups[3].Value, out tarih)) return true;
        return false;
    }

    bool TarihGecerliMi(string yil, string ay, string gun, out DateTime tarih)
    {
        tarih = DateTime.MinValue;
        if (!int.TryParse(yil, out int y) || !int.TryParse(ay, out int m) || !int.TryParse(gun, out int d)) return false;
        if (y < 1990 || y > DateTime.Now.Year + 1 || m < 1 || m > 12 || d < 1 || d > 31) return false;
        try { tarih = new DateTime(y, m, d); return true; } catch { return false; }
    }

    void DiliYukle()
    {
        try
        {
            if (File.Exists(dilDosyasi))
            {
                string json = File.ReadAllText(dilDosyasi);
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("Dil", out var p)) aktifDil = (p.GetString() == "TR") ? "TR" : "EN";
            }
            else aktifDil = "EN";
        }
        catch { aktifDil = "EN"; }
        if (cmbDil != null) cmbDil.SelectedIndex = aktifDil == "EN" ? 0 : 1;
        DiliUygula();
    }

    void DiliKaydet()
    {
        try
        {
            Directory.CreateDirectory(ayarKlasoru);
            var ayar = new Dictionary<string, string> { { "Dil", aktifDil } };
            File.WriteAllText(dilDosyasi, JsonSerializer.Serialize(ayar, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }

    void CmbDil_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (cmbDil == null) return;
        if (lblAciklama == null) return;
        if (cmbDil.SelectedIndex < 0) return;
        aktifDil = cmbDil.SelectedIndex == 0 ? "EN" : "TR";
        DiliKaydet();
        DiliUygula();
        ListeyiGuncelle();
    }

    void DiliUygula()
    {
        if (lblAciklama == null) return;
        bool en = aktifDil == "EN";
        if (en)
        {
            Title = "V1.0 TimeSort - Organize Your Messy Photos by Date";
            lblAciklama.Text = "Automatically sorts thousands of mixed photos and videos into YEAR / MONTH folders by the date they were taken. It copies, your originals are never deleted unless you choose Move.";
            lbl1.Text = "1. Select Photos / Videos (File or Folder):";
            btnDosyaEkle.Content = "📁 Add Files"; btnKlasorEkle.Content = "📂 Add Folder";
            btnTemizle.Content = "Clear"; lbl2.Text = "2. Select Target Folder (Will be created here):";
            btnHedefSec.Content = "Browse..."; lblTasi.Text = "MOVE instead of copy (Delete from source)";
            btnBasla.Content = "3. START ORGANIZING"; lblDurum.Text = "Ready."; btnHakkinda.Content = "About";
        }
        else
        {
            Title = "V1.0 TimeSort - Dağınık Fotoğraflarını Tarihe Göre Düzenle";
            lblAciklama.Text = "Binlerce karışık fotoğraf ve videonu, çekildiği tarihe göre YIL / AY klasörlerine otomatik ayırır. Kopyalar, taşımazsan orijinallerin silinmez.";
            lbl1.Text = "1. Fotoğraf / Video Seç (Dosya veya Klasör):";
            btnDosyaEkle.Content = "📁 Dosya Ekle"; btnKlasorEkle.Content = "📂 Klasör Ekle";
            btnTemizle.Content = "Temizle"; lbl2.Text = "2. Hedef Klasör Seç (Buraya oluşacak):";
            btnHedefSec.Content = "Seç..."; lblTasi.Text = "Kopyala yerine TAŞI (Kaynaktan sil)";
            btnBasla.Content = "3. DÜZENLEMEYİ BAŞLAT"; lblDurum.Text = "Hazır."; btnHakkinda.Content = "Hakkında";
        }
    }

    async void BtnHakkinda_Click(object sender, RoutedEventArgs e)
    {
        bool en = aktifDil == "EN";

        var w = new Window
        {
            Title = en ? "About" : "Hakkında",
            Width = 480,
            Height = 320,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false
        };

        var aciklama = new TextBlock
        {
            Text = en
                ? "TimeSort - Organize Your Messy Photos by Date\n\nAutomatically sorts thousands of mixed photos and videos into YEAR / MONTH folders by the date they were taken."
                : "TimeSort - Dağınık Fotoğraflarını Tarihe Göre Düzenle\n\nBinlerce karışık fotoğraf ve videonu, çekildiği tarihe göre YIL / AY klasörlerine otomatik ayırır.",
            //TextWrapping = Avalonia.Media.TextWrapping.Wrap
        };

        var btnMail = new HyperlinkButton
        {
            Content = "✉️ mehmetdemir1903@gmail.com",
            NavigateUri = new Uri("mailto:mehmetdemir1903@gmail.com")
        };

        var btnLinkedin = new HyperlinkButton
        {
            Content = "🔗 linkedin.com/in/mehmet-demir-b557791a6",
            NavigateUri = new Uri("https://www.linkedin.com/in/mehmet-demir-b557791a6")
        };

        // Tıklayınca tarayıcı / mail uygulaması açılsın
        btnMail.Click += (_, _) => LinkAc("mailto:mehmetdemir1903@gmail.com");
        btnLinkedin.Click += (_, _) => LinkAc("https://www.linkedin.com/in/mehmet-demir-b557791a6");

        var panel = new StackPanel
        {
            Spacing = 12,
            //Margin = new Avalonia.Thickness(20)
        };
        panel.Children.Add(aciklama);
        panel.Children.Add(btnMail);
        panel.Children.Add(btnLinkedin);

        w.Content = panel;
        await w.ShowDialog(this);
    }

    void LinkAc(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch { }
    }
}