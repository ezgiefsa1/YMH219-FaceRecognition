using System;
using System.Collections.Generic;
using System.Linq;
using OpenCvSharp;
using OpenCvSharp.Face;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// OpenCV'nin LBPH (Local Binary Patterns Histograms) yüz tanıyıcısını sarmalar.
    /// Örnek yüzlerle eğitilir, yeni bir yüz için en yakın etiketi ve mesafeyi verir.
    /// </summary>
    public sealed class YuzTanimayici : IDisposable
    {
        private LBPHFaceRecognizer _model;
        private readonly Dictionary<int, string> _numaradanEtikete = new Dictionary<int, string>();

        /// <summary>
        /// Bu mesafenin üstündeki tahminler "Bilinmiyor" sayılır.
        /// Küçültülürse tanıma daha seçici olur, büyütülürse daha kolay tanır.
        /// </summary>
        public double EsikDegeri { get; set; } = 80;

        public bool EgitildiMi => _model != null;

        public int EtiketSayisi => _numaradanEtikete.Count;

        /// <summary>Modeli verilen örneklerle sıfırdan eğitir.</summary>
        public void Egit(List<KeyValuePair<string, Mat>> ornekler)
        {
            if (ornekler == null || ornekler.Count < 2)
                throw new InvalidOperationException(
                    "Eğitim için en az 2 yüz örneği gerekli. Önce etiket yazıp \"Örnek Ekle\" ile yüz ekleyin.");

            // Her etikete bir numara verilir; OpenCV etiketleri sayı olarak ister.
            _numaradanEtikete.Clear();
            var etikettenNumaraya = new Dictionary<string, int>();
            foreach (string etiket in ornekler.Select(o => o.Key).Distinct())
            {
                int no = etikettenNumaraya.Count;
                etikettenNumaraya[etiket] = no;
                _numaradanEtikete[no] = etiket;
            }

            var yeniModel = LBPHFaceRecognizer.Create();
            yeniModel.Train(
                ornekler.Select(o => o.Value),
                ornekler.Select(o => etikettenNumaraya[o.Key]));

            _model?.Dispose();
            _model = yeniModel;
        }

        /// <summary>Hazırlanmış (gri, 100x100) bir yüz için tahmin yapar.</summary>
        public TahminSonucu TahminEt(Mat hazirYuz)
        {
            if (!EgitildiMi)
                throw new InvalidOperationException("Model henüz eğitilmedi.");

            _model.Predict(hazirYuz, out int numara, out double mesafe);

            string etiket;
            if (!_numaradanEtikete.TryGetValue(numara, out etiket))
                etiket = TahminSonucu.BilinmeyenEtiket;

            return new TahminSonucu(etiket, mesafe, mesafe <= EsikDegeri);
        }

        public void Sifirla()
        {
            _model?.Dispose();
            _model = null;
            _numaradanEtikete.Clear();
        }

        public void Dispose()
        {
            Sifirla();
        }
    }
}
