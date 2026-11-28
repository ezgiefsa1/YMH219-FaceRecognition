using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    public partial class MainForm : Form
    {
        private const string ModelDosyasi = "haarcascade_frontalface_default.xml";

        private readonly KameraServisi _kamera = new KameraServisi();
        private readonly YuzTanimayici _tanimayici = new YuzTanimayici();
        private YuzAlgilayici _algilayici;   // model dosyası yoksa null kalır
        private OrnekDeposu _depo;

        private Mat _sonKare;               // ekranda gösterilen son ham görüntü (çizimsiz)
        private Rect[] _sonYuzler = new Rect[0];
        private bool _kareIsleniyor;
        private bool _modelGuncelDegil;

        private readonly string _veriKlasoru = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-FaceRecognition");

        public MainForm()
        {
            InitializeComponent();
        }

        // ------------------------------------------------------------------
        // Açılış / kapanış
        // ------------------------------------------------------------------

        private void MainForm_Load(object sender, EventArgs e)
        {
            _depo = new OrnekDeposu(Path.Combine(_veriKlasoru, "Ornekler"));

            string modelYolu = Path.Combine(Application.StartupPath, "Veri", ModelDosyasi);
            try
            {
                _algilayici = new YuzAlgilayici(modelYolu);
            }
            catch (Exception ex) when (ex is FileNotFoundException || ex is InvalidDataException)
            {
                MessageBox.Show(
                    ex.Message + Environment.NewLine + Environment.NewLine + modelYolu + Environment.NewLine + Environment.NewLine +
                    "Yüz algılama yapılamayacak. Projede Veri klasöründeki dosyanın \"Copy to Output Directory\" ayarını kontrol edin.",
                    "Model dosyası bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumGoster("Model dosyası yok — yüz algılama kapalı", System.Drawing.Color.Firebrick);
            }
            catch (Exception ex) when (ex is TypeInitializationException || ex is DllNotFoundException || ex is BadImageFormatException)
            {
                // OpenCvSharpExtern.dll yüklenemezse (ör. 32 bit çalıştırma) burada yakalanır.
                MessageBox.Show("OpenCV kütüphanesi yüklenemedi: " + (ex.InnerException?.Message ?? ex.Message) +
                    Environment.NewLine + "Proje x64 olarak derlenmeli ve NuGet paketleri geri yüklenmiş olmalı.",
                    "OpenCV hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumGoster("OpenCV yüklenemedi", System.Drawing.Color.Firebrick);
            }

            EtiketListesiniYenile();
            if (_algilayici != null)
                ModeliEgit(sessiz: true);   // daha önce eklenmiş örnek varsa model hazır gelsin
            ButonlariGuncelle();
            if (_algilayici != null)
                DurumGoster("Hazır", System.Drawing.Color.DimGray);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            kameraTimer.Stop();
            _kamera.Dispose();
            _tanimayici.Dispose();
            _algilayici?.Dispose();
            _sonKare?.Dispose();
        }

        // ------------------------------------------------------------------
        // Kamera ve resim
        // ------------------------------------------------------------------

        private void btnKameraBaslat_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                _kamera.Baslat();
                kameraTimer.Start();
                DurumGoster("Kamera açık", System.Drawing.Color.SeaGreen);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Kamera bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DurumGoster("Kamera açılamadı — Görüntü Seç ile resimden deneyebilirsiniz", System.Drawing.Color.Firebrick);
            }
            finally
            {
                Cursor = Cursors.Default;
                ButonlariGuncelle();
            }
        }

        private void btnKameraDurdur_Click(object sender, EventArgs e)
        {
            KamerayiDurdur();
            DurumGoster("Kamera durduruldu", System.Drawing.Color.DimGray);
        }

        private void KamerayiDurdur()
        {
            kameraTimer.Stop();
            _kamera.Durdur();
            ButonlariGuncelle();
        }

        private void kameraTimer_Tick(object sender, EventArgs e)
        {
            if (_kareIsleniyor) return;   // önceki kare bitmeden yenisini işleme
            _kareIsleniyor = true;
            try
            {
                var kare = new Mat();
                if (!_kamera.KareOku(kare))
                {
                    kare.Dispose();
                    return;
                }
                if (chkAyna.Checked)
                    Cv2.Flip(kare, kare, FlipMode.Y);

                YeniKareAyarla(kare);
            }
            catch (Exception ex)
            {
                KamerayiDurdur();
                MessageBox.Show("Kameradan görüntü alınırken hata oluştu: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _kareIsleniyor = false;
            }
        }

        private void btnGoruntuSec_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Yüz içeren bir resim seçin";
                dlg.Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                KamerayiDurdur();
                try
                {
                    Mat resim = GoruntuYardimcisi.DosyadanOku(dlg.FileName);
                    YeniKareAyarla(resim);
                    DurumGoster("Resim: " + Path.GetFileName(dlg.FileName), System.Drawing.Color.SteelBlue);
                }
                catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show(ex.Message, "Resim açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>Yeni gelen kareyi (kamera ya da resim) saklar, yüzleri bulur ve ekrana çizer.</summary>
        private void YeniKareAyarla(Mat kare)
        {
            _sonKare?.Dispose();
            _sonKare = kare;
            KareyiIsle();
        }

        private void KareyiIsle()
        {
            if (_sonKare == null) return;

            _sonYuzler = _algilayici != null ? _algilayici.YuzleriBul(_sonKare) : new Rect[0];

            var etiketler = new List<KeyValuePair<Rect, TahminSonucu>>();
            using (Mat cizim = _sonKare.Clone())
            {
                foreach (Rect yuz in _sonYuzler)
                {
                    TahminSonucu tahmin = null;
                    if (_tanimayici.EgitildiMi)
                    {
                        using (Mat hazir = GoruntuYardimcisi.YuzuHazirla(_sonKare, yuz))
                            tahmin = _tanimayici.TahminEt(hazir);
                    }
                    etiketler.Add(new KeyValuePair<Rect, TahminSonucu>(yuz, tahmin));

                    // Renk (BGR): tanındıysa yeşil, tanınmadıysa kırmızı, model yoksa sarı.
                    Scalar renk = tahmin == null ? new Scalar(0, 215, 255)
                                : tahmin.Tanindi ? new Scalar(80, 200, 0)
                                : new Scalar(40, 40, 230);
                    int kalinlik = Math.Max(2, _sonKare.Width / 320);
                    Cv2.Rectangle(cizim, yuz, renk, kalinlik);
                }

                System.Drawing.Bitmap bmp = GoruntuYardimcisi.BitmapeCevir(cizim);
                EtiketleriYaz(bmp, etiketler);
                System.Drawing.Image eski = picGoruntu.Image;
                picGoruntu.Image = bmp;
                eski?.Dispose();
            }

            SonucPaneliniGuncelle(etiketler);
        }

        /// <summary>
        /// Etiket yazılarını GDI+ ile çizer. (Cv2.PutText Türkçe karakterleri (ğ, ş, ı) yazamadığı için.)
        /// </summary>
        private static void EtiketleriYaz(System.Drawing.Bitmap bmp, List<KeyValuePair<Rect, TahminSonucu>> etiketler)
        {
            float yaziBoyu = Math.Max(10f, bmp.Width / 45f);
            using (var g = System.Drawing.Graphics.FromImage(bmp))
            using (var font = new System.Drawing.Font("Segoe UI", yaziBoyu, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel))
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                foreach (var oge in etiketler)
                {
                    string yazi = oge.Value == null ? "Yüz" : oge.Value.ToString();
                    System.Drawing.Color arka = oge.Value == null ? System.Drawing.Color.Goldenrod
                        : oge.Value.Tanindi ? System.Drawing.Color.ForestGreen
                        : System.Drawing.Color.Firebrick;

                    System.Drawing.SizeF boyut = g.MeasureString(yazi, font);
                    float x = oge.Key.X;
                    float y = Math.Max(0, oge.Key.Y - boyut.Height - 2);
                    using (var firca = new System.Drawing.SolidBrush(arka))
                        g.FillRectangle(firca, x, y, boyut.Width, boyut.Height);
                    g.DrawString(yazi, font, System.Drawing.Brushes.White, x, y);
                }
            }
        }

        private void SonucPaneliniGuncelle(List<KeyValuePair<Rect, TahminSonucu>> etiketler)
        {
            lblYuzSayisi.Text = "Algılanan yüz: " + etiketler.Count;

            if (etiketler.Count == 0)
            {
                lblTahmin.Text = "-";
                lblTahmin.ForeColor = System.Drawing.Color.Black;
                lblGuven.Text = _algilayici == null ? "Güven: - (yüz algılama kapalı)" : "Güven: - (yüz bulunamadı)";
                return;
            }

            // Panelde en büyük (en öndeki) yüzün sonucu gösterilir.
            TahminSonucu ilk = etiketler[0].Value;
            if (ilk == null)
            {
                lblTahmin.Text = "Model eğitilmedi";
                lblTahmin.ForeColor = System.Drawing.Color.DarkGoldenrod;
                lblGuven.Text = "Güven: - (önce örnek ekleyip Modeli Eğit'e basın)";
            }
            else
            {
                lblTahmin.Text = ilk.Etiket;
                lblTahmin.ForeColor = ilk.Tanindi ? System.Drawing.Color.ForestGreen : System.Drawing.Color.Firebrick;
                lblGuven.Text = string.Format("Güven: %{0}   (mesafe: {1:0.0}, en yakın: {2})",
                    ilk.GuvenYuzdesi, ilk.Mesafe, ilk.TahminEdilenEtiket);
            }
        }

        // ------------------------------------------------------------------
        // Eğitim
        // ------------------------------------------------------------------

        private void btnOrnekEkle_Click(object sender, EventArgs e)
        {
            if (_sonKare == null)
            {
                MessageBox.Show("Önce kamerayı başlatın veya bir resim seçin.", "Görüntü yok",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_algilayici == null)
            {
                MessageBox.Show("Yüz algılama modeli yüklenemediği için örnek eklenemiyor.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Rect[] yuzler = _algilayici.YuzleriBul(_sonKare);
            if (yuzler.Length == 0)
            {
                MessageBox.Show("Görüntüde yüz bulunamadı. Kameraya düz bakın ve ışığın yüzünüze geldiğinden emin olun.",
                    "Yüz yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Birden fazla yüz varsa en büyüğü (kameraya en yakın olan) örnek olarak alınır.
                using (Mat hazir = GoruntuYardimcisi.YuzuHazirla(_sonKare, yuzler[0]))
                    _depo.OrnekEkle(txtEtiket.Text, hazir);

                _modelGuncelDegil = true;
                EtiketListesiniYenile();
                string etiket = txtEtiket.Text.Trim();
                int adet = _depo.EtiketleriGetir().TryGetValue(etiket, out int n) ? n : 0;
                lblModelDurumu.Text = $"\"{etiket}\" için örnek eklendi (toplam {adet}). " +
                                      "Bitince Modeli Eğit'e basın.";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Etiket", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEtiket.Focus();
            }
            catch (IOException ex)
            {
                MessageBox.Show("Örnek kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModeliEgit_Click(object sender, EventArgs e)
        {
            ModeliEgit(sessiz: false);
        }

        private void ModeliEgit(bool sessiz)
        {
            List<KeyValuePair<string, Mat>> ornekler = _depo.TumOrnekleriYukle();
            try
            {
                Cursor = Cursors.WaitCursor;
                _tanimayici.EsikDegeri = (double)nudEsik.Value;
                _tanimayici.Egit(ornekler);
                _modelGuncelDegil = false;
                btnModeliEgit.Text = "Modeli Eğit";

                lblModelDurumu.Text = $"Model eğitildi: {_tanimayici.EtiketSayisi} etiket, {ornekler.Count} örnek.";
                if (!sessiz && _tanimayici.EtiketSayisi < 2)
                {
                    MessageBox.Show("Model tek etiketle eğitildi. Tanımayı göstermek için en az 2 farklı etiket " +
                                    "(ör. iki gönüllü, ya da kendi yüzünüz için \"Gözlüklü\" / \"Gözlüksüz\") eklemeniz önerilir.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (InvalidOperationException ex)
            {
                _tanimayici.Sifirla();
                lblModelDurumu.Text = "Model: eğitilmedi";
                if (!sessiz)
                    MessageBox.Show(ex.Message, "Eğitim yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OpenCVException ex)
            {
                _tanimayici.Sifirla();
                lblModelDurumu.Text = "Model: eğitilmedi";
                if (!sessiz)
                    MessageBox.Show("OpenCV eğitim hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                foreach (var o in ornekler) o.Value.Dispose();
                Cursor = Cursors.Default;
            }

            if (!_kamera.AcikMi) KareyiIsle();   // resim modundaysak sonucu hemen yenile
        }

        private void btnEtiketSil_Click(object sender, EventArgs e)
        {
            if (!(lstEtiketler.SelectedItem is EtiketOgesi secili))
            {
                MessageBox.Show("Silmek için listeden bir etiket seçin.", "Etiket seçilmedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"\"{secili.Ad}\" etiketi ve {secili.Adet} örneği silinsin mi?", "Onay",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _depo.EtiketSil(secili.Ad);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Silinemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            EtiketListesiniYenile();
            ModeliEgit(sessiz: true);
        }

        private void lstEtiketler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstEtiketler.SelectedItem is EtiketOgesi secili)
                txtEtiket.Text = secili.Ad;
        }

        private void btnKlasoruAc_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(_depo.KokKlasor);
            Process.Start("explorer.exe", "\"" + _depo.KokKlasor + "\"");
        }

        private void nudEsik_ValueChanged(object sender, EventArgs e)
        {
            _tanimayici.EsikDegeri = (double)nudEsik.Value;
            if (!_kamera.AcikMi) KareyiIsle();
        }

        // ------------------------------------------------------------------
        // İsteğe bağlı: algılanan yüzleri ayrı klasöre kaydetme
        // ------------------------------------------------------------------

        private void btnYuzleriKaydet_Click(object sender, EventArgs e)
        {
            if (_sonKare == null || _sonYuzler.Length == 0)
            {
                MessageBox.Show("Kaydedilecek algılanmış yüz yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string klasor = Path.Combine(_veriKlasoru, "AlgilananYuzler");
            try
            {
                Directory.CreateDirectory(klasor);
                string zaman = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                Rect sinir = new Rect(0, 0, _sonKare.Width, _sonKare.Height);
                for (int i = 0; i < _sonYuzler.Length; i++)
                {
                    using (var kesit = new Mat(_sonKare, _sonYuzler[i].Intersect(sinir)))
                        GoruntuYardimcisi.DosyayaYaz(kesit, Path.Combine(klasor, $"{zaman}_yuz{i + 1}.png"));
                }
                lblModelDurumu.Text = $"{_sonYuzler.Length} yüz kaydedildi: {klasor}";
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Yüzler kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------------------------------------------------------
        // Arayüz yardımcıları
        // ------------------------------------------------------------------

        private void EtiketListesiniYenile()
        {
            lstEtiketler.Items.Clear();
            foreach (var etiket in _depo.EtiketleriGetir())
                lstEtiketler.Items.Add(new EtiketOgesi(etiket.Key, etiket.Value));

            if (_modelGuncelDegil)
                btnModeliEgit.Text = "Modeli Eğit *";
            else
                btnModeliEgit.Text = "Modeli Eğit";
        }

        private void ButonlariGuncelle()
        {
            bool kameraAcik = _kamera.AcikMi;
            btnKameraBaslat.Enabled = !kameraAcik;
            btnKameraDurdur.Enabled = kameraAcik;
        }

        private void DurumGoster(string yazi, System.Drawing.Color renk)
        {
            lblDurum.Text = yazi;
            pnlDurum.BackColor = renk;
        }

        /// <summary>ListBox'ta "Ezgi (12 örnek)" şeklinde görünen öğe.</summary>
        private sealed class EtiketOgesi
        {
            public EtiketOgesi(string ad, int adet) { Ad = ad; Adet = adet; }
            public string Ad { get; }
            public int Adet { get; }
            public override string ToString() => $"{Ad} ({Adet} örnek)";
        }
    }
}
