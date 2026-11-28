using System;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// Tek bir yüz için yapılan tanıma tahmininin sonucu.
    /// </summary>
    public class TahminSonucu
    {
        public const string BilinmeyenEtiket = "Bilinmiyor";

        public TahminSonucu(string etiket, double mesafe, bool tanindi)
        {
            Etiket = tanindi ? etiket : BilinmeyenEtiket;
            TahminEdilenEtiket = etiket;
            Mesafe = mesafe;
            Tanindi = tanindi;
        }

        /// <summary>Ekranda gösterilecek etiket (eşiği geçemezse "Bilinmiyor").</summary>
        public string Etiket { get; }

        /// <summary>Modelin en yakın bulduğu etiket (eşik uygulanmadan).</summary>
        public string TahminEdilenEtiket { get; }

        /// <summary>LBPH mesafesi: 0'a ne kadar yakınsa yüz o kadar benzer.</summary>
        public double Mesafe { get; }

        public bool Tanindi { get; }

        /// <summary>Mesafeyi kullanıcıya anlaşılır bir yüzdeye çevirir (100 - mesafe, 0-100 arası).</summary>
        public int GuvenYuzdesi => (int)Math.Round(Math.Max(0, Math.Min(100, 100 - Mesafe)));

        public override string ToString()
        {
            return $"{Etiket} (%{GuvenYuzdesi})";
        }
    }
}
