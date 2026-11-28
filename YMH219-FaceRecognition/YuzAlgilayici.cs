using System;
using System.IO;
using System.Linq;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// OpenCV'nin Haar Cascade sınıflandırıcısı ile görüntüdeki yüzleri bulur.
    /// Model dosyası: Veri\haarcascade_frontalface_default.xml
    /// </summary>
    public sealed class YuzAlgilayici : IDisposable
    {
        private readonly CascadeClassifier _siniflandirici;

        public string ModelYolu { get; }

        public YuzAlgilayici(string modelYolu)
        {
            ModelYolu = modelYolu;
            if (!File.Exists(modelYolu))
                throw new FileNotFoundException("Yüz algılama model dosyası bulunamadı.", modelYolu);

            _siniflandirici = new CascadeClassifier();

            // Dosya yolu Türkçe karakter içerebileceği için XML önce .NET ile okunur,
            // sonra OpenCV'ye bellekten (Memory modu) verilir.
            bool yuklendi = false;
            try
            {
                string xml = File.ReadAllText(modelYolu);
                using (var depo = new FileStorage(xml, FileStorage.Modes.Read | FileStorage.Modes.Memory))
                using (FileNode dugum = depo.GetFirstTopLevelNode())
                {
                    yuklendi = dugum != null && _siniflandirici.Read(dugum);
                }
            }
            catch (OpenCVException)
            {
                yuklendi = false;
            }

            // Yedek yol: doğrudan dosyadan yüklemeyi dene.
            if (!yuklendi || _siniflandirici.Empty())
                yuklendi = _siniflandirici.Load(modelYolu);

            if (!yuklendi || _siniflandirici.Empty())
            {
                _siniflandirici.Dispose();
                throw new InvalidDataException("Yüz algılama model dosyası okunamadı veya bozuk: " + modelYolu);
            }
        }

        /// <summary>Renkli görüntüdeki yüzlerin dikdörtgenlerini büyükten küçüğe döndürür.</summary>
        public Rect[] YuzleriBul(Mat renkliGoruntu)
        {
            if (renkliGoruntu == null || renkliGoruntu.Empty())
                return new Rect[0];

            using (var gri = new Mat())
            {
                if (renkliGoruntu.Channels() == 1)
                    renkliGoruntu.CopyTo(gri);
                else
                    Cv2.CvtColor(renkliGoruntu, gri, ColorConversionCodes.BGR2GRAY);
                Cv2.EqualizeHist(gri, gri);

                // Çok küçük (uzaktaki) yüzleri ve gürültüyü elemek için en küçük boyut sınırı.
                int enKucuk = Math.Max(40, Math.Min(gri.Width, gri.Height) / 10);

                Rect[] yuzler = _siniflandirici.DetectMultiScale(
                    gri,
                    1.1,                              // ölçek adımı
                    5,                                // komşu sayısı (yanlış algılamayı azaltır)
                    HaarDetectionTypes.ScaleImage,
                    new Size(enKucuk, enKucuk));      // en küçük yüz boyutu

                return yuzler.OrderByDescending(y => y.Width * y.Height).ToArray();
            }
        }

        public void Dispose()
        {
            _siniflandirici.Dispose();
        }
    }
}
