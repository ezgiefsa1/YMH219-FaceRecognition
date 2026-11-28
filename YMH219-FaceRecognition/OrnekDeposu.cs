using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// Eğitim için eklenen yüz örneklerini diskte saklar.
    /// Her etiket (kişi) için ayrı bir klasör açılır, örnekler o klasöre .png olarak kaydedilir:
    ///   %AppData%\YMH219-FaceRecognition\Ornekler\Ezgi\20261128_183012_123.png
    /// </summary>
    public class OrnekDeposu
    {
        public OrnekDeposu(string kokKlasor)
        {
            KokKlasor = kokKlasor;
            Directory.CreateDirectory(KokKlasor);
        }

        public string KokKlasor { get; }

        /// <summary>Etiketleri ve her etiketteki örnek sayısını döndürür.</summary>
        public Dictionary<string, int> EtiketleriGetir()
        {
            var sonuc = new Dictionary<string, int>();
            foreach (string klasor in Directory.GetDirectories(KokKlasor).OrderBy(k => k))
            {
                int adet = Directory.GetFiles(klasor, "*.png").Length;
                if (adet > 0)
                    sonuc[Path.GetFileName(klasor)] = adet;
            }
            return sonuc;
        }

        /// <summary>Hazırlanmış (gri, 100x100) bir yüz görüntüsünü verilen etiketle kaydeder.</summary>
        public void OrnekEkle(string etiket, Mat hazirYuz)
        {
            etiket = EtiketiDogrula(etiket);
            string klasor = Path.Combine(KokKlasor, etiket);
            Directory.CreateDirectory(klasor);

            string dosyaAdi = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
            GoruntuYardimcisi.DosyayaYaz(hazirYuz, Path.Combine(klasor, dosyaAdi));
        }

        /// <summary>Tüm örnekleri (etiket, görüntü) çiftleri olarak diskten okur.</summary>
        public List<KeyValuePair<string, Mat>> TumOrnekleriYukle()
        {
            var ornekler = new List<KeyValuePair<string, Mat>>();
            foreach (string klasor in Directory.GetDirectories(KokKlasor))
            {
                string etiket = Path.GetFileName(klasor);
                foreach (string dosya in Directory.GetFiles(klasor, "*.png"))
                {
                    try
                    {
                        Mat renkli = GoruntuYardimcisi.DosyadanOku(dosya);
                        var gri = new Mat();
                        Cv2.CvtColor(renkli, gri, ColorConversionCodes.BGR2GRAY);
                        renkli.Dispose();
                        ornekler.Add(new KeyValuePair<string, Mat>(etiket, gri));
                    }
                    catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is OpenCVException)
                    {
                        // Bozuk veya açılamayan örnek dosyası atlanır, eğitim devam eder.
                    }
                }
            }
            return ornekler;
        }

        public void EtiketSil(string etiket)
        {
            string klasor = Path.Combine(KokKlasor, etiket);
            if (Directory.Exists(klasor))
                Directory.Delete(klasor, true);
        }

        private static string EtiketiDogrula(string etiket)
        {
            etiket = (etiket ?? "").Trim();
            if (etiket.Length == 0)
                throw new ArgumentException("Lütfen örnek eklemeden önce bir etiket (isim) yazın.");
            if (etiket.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new ArgumentException("Etiket şu karakterleri içeremez: \\ / : * ? \" < > |");
            return etiket;
        }
    }
}
