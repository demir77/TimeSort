using MetadataExtractor;
using MetadataExtractor.Formats.Exif;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace TimeSort.WinForm
{
    public partial class Form1 : Form
    {
        List<string> secilenDosyalar = new List<string>();
        HashSet<string> secilenDosyalarSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Log dosyası için
        string logDosyaYolu = "";
        object logKilit = new object();

        string[] fotoUzantilar = { ".jpg", ".jpeg", ".png", ".webp", ".avif", ".gif", ".bmp", ".tiff", ".tif", ".heic", ".heif", ".raw", ".cr2", ".cr3", ".nef", ".arw", ".dng", ".orf", ".rw2", ".psd", ".psb", ".xcf", ".tga", ".ico", ".cur", ".dds", ".exr", ".hdr", ".pbm", ".pgm", ".ppm", ".pnm", ".jxl", ".jp2", ".svg", ".eps", ".ai", ".pdf", ".cdr", ".wmf", ".emf", ".dxf", ".dwg", ".indd" };
        string[] videoUzantilar = { ".mp4", ".m4v", ".m4p", ".mov", ".qt", ".avi", ".mkv", ".webm", ".wmv", ".asf", ".flv", ".f4v", ".f4p", ".f4a", ".f4b", ".mpg", ".mpeg", ".mp2", ".mpe", ".mpv", ".m1v", ".m2v", ".3gp", ".3g2", ".3gpp", ".3gp2", ".ts", ".mts", ".m2ts", ".vob", ".ogv", ".ogg", ".ogm", ".rm", ".rmvb", ".divx", ".xvid", ".swf", ".gifv", ".mng", ".yuv", ".amv", ".svi", ".mxf", ".roq", ".nsv", ".mod", ".tod", ".drc", ".viv", ".hevc", ".h264", ".h265" };
        string[] tumUzantilar;

        string aktifDil = "EN";
        string ayarKlasoru => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TimeSort");
        string dilDosyasi => Path.Combine(ayarKlasoru, "settings.json");

        public Form1()
        {
            InitializeComponent();
            tumUzantilar = fotoUzantilar.Concat(videoUzantilar).ToArray();
            DiliYukle();
        }

        void ListeyiGuncelle()
        {
            lstSecilenler.BeginUpdate();
            lstSecilenler.Items.Clear();
            lstSecilenler.Items.AddRange(secilenDosyalar.ToArray());
            lstSecilenler.EndUpdate();
            lblSayi.Text = aktifDil == "EN" ? $"{secilenDosyalar.Count} files selected" : $"{secilenDosyalar.Count} dosya seçili";
        }

        void Temizle()
        {
            secilenDosyalar.Clear();
            secilenDosyalarSet.Clear();
            lstSecilenler.Items.Clear();
            lstLog.Items.Clear();
            txtHedef.Text = "";
            progress.Style = System.Windows.Forms.ProgressBarStyle.Blocks;
            progress.Value = 0;
            progress.Maximum = 100;
            lblSayi.Text = aktifDil == "EN" ? "0 files selected" : "0 dosya seçili";
            lblDurum.Text = aktifDil == "EN" ? "Ready." : "Hazır.";
            chkTasi.Checked = true;
        }

        async void BtnDosyaEkle_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = aktifDil == "EN" ? "Select Photos and Videos" : "Fotoğraf ve Video Seç";
                ofd.Multiselect = true;
                ofd.Filter = "Fotoğraf ve Video|" + string.Join(";", tumUzantilar.Select(uzanti => "*" + uzanti))
                    + "|Tüm Dosyalar|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    await DosyalariEkleAsync(ofd.FileNames.ToList());
                }
            }
        }

        async System.Threading.Tasks.Task DosyalariEkleAsync(List<string> yeniDosyalar)
        {
            btnDosyaEkle.Enabled = false;
            btnKlasorEkle.Enabled = false;
            btnBasla.Enabled = false;
            btnTemizle.Enabled = false;
            progress.Style = System.Windows.Forms.ProgressBarStyle.Blocks;
            progress.Maximum = yeniDosyalar.Count > 0 ? yeniDosyalar.Count : 1;
            progress.Value = 0;

            int i = 0;
            await System.Threading.Tasks.Task.Run(() =>
            {
                foreach (var f in yeniDosyalar)
                {
                    lock (secilenDosyalar)
                    {
                        if (secilenDosyalarSet.Add(f))
                            secilenDosyalar.Add(f);
                    }
                    i++;
                    if (i % 50 == 0)
                    {
                        Invoke(new Action(() =>
                        {
                            progress.Value = Math.Min(i, progress.Maximum);
                            lblDurum.Text = $"{i} / {yeniDosyalar.Count}";
                        }));
                    }
                }
            });

            ListeyiGuncelle();
            progress.Value = progress.Maximum;
            lblDurum.Text = aktifDil == "EN" ? "Ready." : "Hazır.";
            btnDosyaEkle.Enabled = true;
            btnKlasorEkle.Enabled = true;
            btnBasla.Enabled = true;
            btnTemizle.Enabled = true;
        }

        async void BtnKlasorEkle_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = aktifDil == "EN" ? "Select photo / video folder (including subfolders)" : "Fotoğraf / Video klasörünü seç (Alt klasörler dahil)";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    btnDosyaEkle.Enabled = false;
                    btnKlasorEkle.Enabled = false;
                    btnBasla.Enabled = false;
                    btnTemizle.Enabled = false;
                    lblDurum.Text = aktifDil == "EN" ? "Scanning folder..." : "Klasör taranıyor...";
                    progress.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
                    progress.MarqueeAnimationSpeed = 30;

                    int bulunanSayi = 0;
                    int toplamTaranan = 0;
                    var bulunamayanUzantilar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    try
                    {
                        await System.Threading.Tasks.Task.Run(() =>
                        {
                            var yigin = new Stack<string>();
                            yigin.Push(fbd.SelectedPath);

                            while (yigin.Count > 0)
                            {
                                string klasor = yigin.Pop();

                                try
                                {
                                    foreach (var alt in System.IO.Directory.GetDirectories(klasor))
                                        yigin.Push(alt);
                                }
                                catch { continue; }

                                string[] dosyalar;
                                try { dosyalar = System.IO.Directory.GetFiles(klasor); }
                                catch { continue; }

                                foreach (var f in dosyalar)
                                {
                                    toplamTaranan++;
                                    string ext = Path.GetExtension(f).Trim().ToLowerInvariant();

                                    if (!tumUzantilar.Contains(ext))
                                    {
                                        if (!string.IsNullOrEmpty(ext))
                                            lock (bulunamayanUzantilar) { bulunamayanUzantilar.Add(ext); }
                                        continue;
                                    }

                                    lock (secilenDosyalar)
                                    {
                                        if (secilenDosyalarSet.Add(f))
                                            secilenDosyalar.Add(f);
                                    }
                                    bulunanSayi++;

                                    if (bulunanSayi % 50 == 0)
                                    {
                                        Invoke(new Action(() =>
                                        {
                                            lblDurum.Text = $"Taranıyor... {bulunanSayi} dosya bulundu";
                                            lblSayi.Text = $"{secilenDosyalar.Count} dosya seçili";
                                        }));
                                    }
                                }
                            }
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Tararken hata: {ex.Message}");
                    }

                    ListeyiGuncelle();
                    progress.Style = System.Windows.Forms.ProgressBarStyle.Blocks;
                    progress.Maximum = 100;
                    progress.Value = progress.Maximum;
                    lblDurum.Text = aktifDil == "EN" ? $"{bulunanSayi} new files added." : $"{bulunanSayi} dosya bulundu ve eklendi.";

                    if (bulunanSayi == 0)
                    {
                        string uzantilar = bulunamayanUzantilar.Count > 0 ? string.Join(", ", bulunamayanUzantilar) : "(hiç dosya yok)";
                        MessageBox.Show($"Seçilen klasör: {fbd.SelectedPath}\nToplam taranan dosya: {toplamTaranan}\nAtlanan uzantılar: {uzantilar}\n\nEğer toplam taranan 0 ise yanlış klasörü seçmişsin demektir. Eğer uzantılar listede yoksa, o uzantı listede yok demektir.");
                    }

                    btnDosyaEkle.Enabled = true;
                    btnKlasorEkle.Enabled = true;
                    btnBasla.Enabled = true;
                    btnTemizle.Enabled = true;
                }
            }
        }

        void BtnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        void BtnHedefSec_Click(object sender, EventArgs e)
        {
            using (var f = new FolderBrowserDialog())
            {
                if (f.ShowDialog() == DialogResult.OK) txtHedef.Text = f.SelectedPath;
            }
        }

        // Log hem ekrana hem dosyaya yazıyor
        void Log(string msg)
        {
            if (lstLog.Items.Count > 500)
                lstLog.Items.RemoveAt(0);

            lstLog.Items.Add(msg);
            lstLog.TopIndex = lstLog.Items.Count - 1;

            if (!string.IsNullOrEmpty(logDosyaYolu))
            {
                lock (logKilit)
                {
                    try { File.AppendAllText(logDosyaYolu, $"{DateTime.Now:HH:mm:ss} {msg}\r\n"); }
                    catch { }
                }
            }
        }

        async System.Threading.Tasks.Task DosyayiKopyalaAsync(string kaynak, string hedef)
        {
            using (var src = new FileStream(kaynak, FileMode.Open, FileAccess.Read, FileShare.Read, 1024 * 1024, useAsync: true))
            using (var dst = new FileStream(hedef, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1024 * 1024, useAsync: true))
            {
                await src.CopyToAsync(dst);
            }
        }

        async void BtnBasla_Click(object sender, EventArgs e)
        {
            if (secilenDosyalar.Count == 0)
            {
                MessageBox.Show(aktifDil == "EN" ? "First add photos or videos." : "Önce fotoğraf veya video ekle.");
                return;
            }
            if (!System.IO.Directory.Exists(txtHedef.Text))
            {
                MessageBox.Show(aktifDil == "EN" ? "First select target folder." : "Önce hedef klasörü seç.");
                return;
            }

            btnBasla.Enabled = false;
            btnDosyaEkle.Enabled = false;
            btnKlasorEkle.Enabled = false;
            btnTemizle.Enabled = false;
            lstLog.Items.Clear();

            // YENİ: Her çalıştırmada hedef klasöre log dosyası oluştur
            logDosyaYolu = Path.Combine(txtHedef.Text, $"log_{DateTime.Now:yyyy-MM-dd_HH-mm}.txt");
            try { File.WriteAllText(logDosyaYolu, $"TimeSort Log - {DateTime.Now}\r\nHedef: {txtHedef.Text}\r\nToplam: {secilenDosyalar.Count} dosya\r\n\r\n"); }
            catch { logDosyaYolu = ""; }

            progress.Style = System.Windows.Forms.ProgressBarStyle.Blocks;
            progress.Maximum = secilenDosyalar.Count;
            progress.Value = 0;
            int sayac = 0;
            var islenecekler = secilenDosyalar.ToList();

            await System.Threading.Tasks.Task.Run(async () =>
            {
                foreach (var dosya in islenecekler)
                {
                    try
                    {
                        if (!File.Exists(dosya)) continue;

                        var sonuc = TarihiAl(dosya);
                        DateTime tarih = sonuc.Tarih;
                        string kaynak = sonuc.Kaynak;

                        string yilKlasoru = Path.Combine(txtHedef.Text, tarih.Year.ToString());
                        string ayKlasoru = Path.Combine(yilKlasoru, tarih.Month.ToString("00"));
                        System.IO.Directory.CreateDirectory(ayKlasoru);

                        string hedefDosya = Path.Combine(ayKlasoru, Path.GetFileName(dosya));

                        // İsim + Boyut aynıysa ATLA
                        bool atlandi = false;
                        long kaynakBoyut = new FileInfo(dosya).Length;

                        if (File.Exists(hedefDosya))
                        {
                            if (new FileInfo(hedefDosya).Length == kaynakBoyut)
                            {
                                atlandi = true;
                                BeginInvoke(new Action(() => Log($"[SKIP] {Path.GetFileName(dosya)} zaten var, atlandı")));
                            }
                            else
                            {
                                string ad = Path.GetFileNameWithoutExtension(dosya);
                                string ext = Path.GetExtension(dosya);
                                int i = 1;
                                while (File.Exists(hedefDosya))
                                {
                                    if (new FileInfo(hedefDosya).Length == kaynakBoyut)
                                    {
                                        atlandi = true;
                                        BeginInvoke(new Action(() => Log($"[SKIP] {Path.GetFileName(hedefDosya)} zaten var, atlandı")));
                                        break;
                                    }
                                    hedefDosya = Path.Combine(ayKlasoru, $"{ad} ({i}){ext}");
                                    i++;
                                }
                            }
                        }

                        if (atlandi)
                        {
                            sayac++;
                            BeginInvoke(new Action(() => { progress.Value = Math.Min(sayac, progress.Maximum); }));
                            continue;
                        }

                        BeginInvoke(new Action(() => { lblDurum.Text = $"{sayac + 1} / {islenecekler.Count} - {Path.GetFileName(dosya)}"; }));

                        if (chkTasi.Checked)
                        {
                            try { File.Move(dosya, hedefDosya); }
                            catch (IOException) { await DosyayiKopyalaAsync(dosya, hedefDosya); File.Delete(dosya); }
                        }
                        else
                        {
                            await DosyayiKopyalaAsync(dosya, hedefDosya);
                        }

                        string tur = videoUzantilar.Contains(Path.GetExtension(dosya).ToLower()) ? "VIDEO" : "PHOTO";
                        if (aktifDil != "EN") tur = videoUzantilar.Contains(Path.GetExtension(dosya).ToLower()) ? "VİDEO" : "FOTO";
                        BeginInvoke(new Action(() => Log($"[{tur} - {kaynak}] {Path.GetFileName(dosya)} -> {tarih.Year}/{tarih.Month:00}")));
                    }
                    catch (Exception ex)
                    {
                        BeginInvoke(new Action(() => Log($"HATA: {Path.GetFileName(dosya)} - {ex.Message}")));
                    }

                    sayac++;
                    BeginInvoke(new Action(() => { progress.Value = Math.Min(sayac, progress.Maximum); }));
                }
            });

            // Bitiş satırını da dosyaya yaz
            Log($"Bitti! {sayac} dosya işlendi.");

            lblDurum.Text = aktifDil == "EN" ? $"Done! {sayac} files organized." : $"Bitti! {sayac} dosya düzenlendi.";
            MessageBox.Show(aktifDil == "EN" ? $"Done!\n{sayac} files transferred." : $"Bitti!\n{sayac} dosya aktarıldı.");
            btnBasla.Enabled = true;
            btnDosyaEkle.Enabled = true;
            btnKlasorEkle.Enabled = true;
            btnTemizle.Enabled = true;
            secilenDosyalar.Clear();
            secilenDosyalarSet.Clear();
            ListeyiGuncelle();
        }

        (DateTime Tarih, string Kaynak) TarihiAl(string dosya)
        {
            string dosyaAdi = Path.GetFileNameWithoutExtension(dosya);
            string ext = Path.GetExtension(dosya).ToLower();
            bool videoMu = videoUzantilar.Contains(ext);

            if (!videoMu)
            {
                DateTime? exifTarih = ExifTarihiAl(dosya);
                if (exifTarih.HasValue)
                    return (exifTarih.Value, "EXIF");

                if (DosyaAdindanTarihBul(dosyaAdi, out DateTime adTarihi))
                    return (adTarihi, aktifDil == "EN" ? "File Name" : "Dosya Adı");

                return (DosyaTarihiAl(dosya), aktifDil == "EN" ? "File Date" : "Dosya Tarihi");
            }

            if (DosyaAdindanTarihBul(dosyaAdi, out DateTime videoAdTarihi))
                return (videoAdTarihi, aktifDil == "EN" ? "File Name" : "Dosya Adı");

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
                    if (subIfd.TryGetDateTime(ExifSubIfdDirectory.TagDateTimeOriginal, out DateTime dt))
                    {
                        if (dt <= DateTime.Now)
                            return dt;
                    }

                    if (subIfd.TryGetDateTime(ExifSubIfdDirectory.TagDateTimeDigitized, out DateTime dt2))
                    {
                        if (dt2 <= DateTime.Now)
                            return dt2;
                    }
                }
            }
            catch { }
            return null;
        }

        DateTime DosyaTarihiAl(string dosya)
        {
            DateTime olusturma = File.GetCreationTime(dosya);
            DateTime degistirme = File.GetLastWriteTime(dosya);
            return olusturma < degistirme ? olusturma : degistirme;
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
            if (!int.TryParse(yil, out int y) || !int.TryParse(ay, out int m) || !int.TryParse(gun, out int d))
                return false;
            if (y < 1990 || y > DateTime.Now.Year + 1) return false;
            if (m < 1 || m > 12) return false;
            if (d < 1 || d > 31) return false;
            try { tarih = new DateTime(y, m, d); return true; }
            catch { return false; }
        }

        void DiliYukle()
        {
            try
            {
                if (File.Exists(dilDosyasi))
                {
                    string json = File.ReadAllText(dilDosyasi);
                    using (var doc = JsonDocument.Parse(json))
                    {
                        if (doc.RootElement.TryGetProperty("Dil", out var p))
                            aktifDil = (p.GetString() == "TR") ? "TR" : "EN";
                        else if (doc.RootElement.TryGetProperty("dil", out var p2))
                            aktifDil = (p2.GetString() == "TR") ? "TR" : "EN";
                    }
                }
                else
                {
                    aktifDil = "EN";
                }
            }
            catch { aktifDil = "EN"; }

            cmbDil.SelectedItem = aktifDil == "EN" ? "English" : "Türkçe";
            DiliUygula();
        }

        void DiliKaydet()
        {
            try
            {
                System.IO.Directory.CreateDirectory(ayarKlasoru);
                var ayar = new Dictionary<string, string> { { "Dil", aktifDil } };
                string json = JsonSerializer.Serialize(ayar, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(dilDosyasi, json);
            }
            catch { }
        }

        void CmbDil_SelectedIndexChanged(object sender, EventArgs e)
        {
            aktifDil = cmbDil.SelectedItem?.ToString() == "English" ? "EN" : "TR";
            DiliKaydet();
            DiliUygula();
            ListeyiGuncelle();
        }

        void DiliUygula()
        {
            bool en = aktifDil == "EN";
            if (en)
            {
                Text = "V1.0 TimeSort - Organize Your Messy Photos by Date";
                lbl1.Text = "1. Select Photos / Videos (File or Folder):";
                btnDosyaEkle.Text = "📁 Add Files";
                btnKlasorEkle.Text = "📂 Add Folder";
                btnTemizle.Text = "Clear";
                lbl2.Text = "2. Select Target Folder (Will be created here):";
                btnHedefSec.Text = "Browse...";
                chkTasi.Text = "MOVE instead of copy (Delete from source)";
                btnBasla.Text = "3. START ORGANIZING";
                lblDurum.Text = "Ready.";
                lnklblHakkinda.Text = "About";
            }
            else
            {
                Text = "V1.0 TimeSort - Dağınık Fotoğraflarını Tarihe Göre Düzenle";
                lbl1.Text = "1. Fotoğraf / Video Seç (Dosya veya Klasör):";
                btnDosyaEkle.Text = "📁 Dosya Ekle";
                btnKlasorEkle.Text = "📂 Klasör Ekle";
                btnTemizle.Text = "Temizle";
                lbl2.Text = "2. Hedef Klasör Seç (Buraya oluşacak):";
                btnHedefSec.Text = "Seç...";
                chkTasi.Text = "Kopyala yerine TAŞI (Kaynaktan sil)";
                btnBasla.Text = "3. DÜZENLEMEYİ BAŞLAT";
                lblDurum.Text = "Hazır.";
                lnklblHakkinda.Text = "Hakkında";
            }
        }

        private void lnklblHakkinda_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var f = new Hakkinda(aktifDil))
            {
                f.ShowDialog(this);
            }
        }
    }
}
