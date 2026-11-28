using System;
using System.IO;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// OpenCV Mat nesnesi ile dosya / Bitmap arasında dönüşüm yapan yardımcı metotlar.
    /// Not: Cv2.ImRead Türkçe karakterli (ör. "ı") dosya yollarını okuyamadığı için
    /// dosyalar önce File.ReadAllBytes ile byte dizisine alınıp Cv2.ImDecode ile çözülür.
    /// </summary>
    internal static class GoruntuYardimcisi
    {
        /// <summary>Tanıma için kullanılan yüz görüntüsünün boyutu (piksel).</summary>
        public const int YuzBoyutu = 100;

        public static Mat DosyadanOku(string yol)
        {
            if (!File.Exists(yol))
                throw new FileNotFoundException("Resim dosyası bulunamadı.", yol);

            byte[] veri = File.ReadAllBytes(yol);
            Mat goruntu = Cv2.ImDecode(veri, ImreadModes.Color);
            if (goruntu.Empty())
            {
                goruntu.Dispose();
                throw new InvalidDataException("Dosya bir resim olarak açılamadı: " + Path.GetFileName(yol));
            }
            return goruntu;
        }

        public static void DosyayaYaz(Mat goruntu, string yol)
        {
            Cv2.ImEncode(".png", goruntu, out byte[] veri);
            File.WriteAllBytes(yol, veri);
        }

        /// <summary>Mat nesnesini PictureBox'ta gösterilebilecek Bitmap'e çevirir.</summary>
        public static System.Drawing.Bitmap BitmapeCevir(Mat goruntu)
        {
            Cv2.ImEncode(".bmp", goruntu, out byte[] veri);
            using (var akis = new MemoryStream(veri))
            using (var gecici = new System.Drawing.Bitmap(akis))
            {
                // MemoryStream kapandıktan sonra da kullanılabilsin diye kopyası alınır.
                return new System.Drawing.Bitmap(gecici);
            }
        }

        /// <summary>
        /// Renkli karedeki yüz bölgesini kesip gri tonlamaya çevirir, 100x100 boyutuna getirir
        /// ve ışık farklarını azaltmak için histogram eşitleme uygular.
        /// Hem örnek eklerken hem de tahmin yaparken aynı işlem kullanılır.
        /// </summary>
        public static Mat YuzuHazirla(Mat renkliKare, Rect yuzBolgesi)
        {
            Rect guvenliBolge = yuzBolgesi.Intersect(new Rect(0, 0, renkliKare.Width, renkliKare.Height));
            if (guvenliBolge.Width <= 0 || guvenliBolge.Height <= 0)
                throw new ArgumentException("Yüz bölgesi görüntünün dışında.");

            using (var kesit = new Mat(renkliKare, guvenliBolge))
            using (var gri = new Mat())
            using (var kucuk = new Mat())
            {
                if (kesit.Channels() == 1)
                    kesit.CopyTo(gri);
                else
                    Cv2.CvtColor(kesit, gri, ColorConversionCodes.BGR2GRAY);

                Cv2.Resize(gri, kucuk, new Size(YuzBoyutu, YuzBoyutu));
                var sonuc = new Mat();
                Cv2.EqualizeHist(kucuk, sonuc);
                return sonuc;
            }
        }
    }
}
