using System;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// Bilgisayarın kamerasını OpenCV VideoCapture ile açar, kare okur ve kapatır.
    /// </summary>
    public sealed class KameraServisi : IDisposable
    {
        private VideoCapture _kamera;

        public bool AcikMi => _kamera != null && _kamera.IsOpened();

        /// <summary>Kamerayı açar. Kamera yoksa veya başka bir uygulama kullanıyorsa hata fırlatır.</summary>
        public void Baslat(int kameraNo = 0)
        {
            if (AcikMi) return;

            // Windows'ta DirectShow ile kamera daha hızlı açılır.
            _kamera = new VideoCapture(kameraNo, VideoCaptureAPIs.DSHOW);
            if (!_kamera.IsOpened())
            {
                // DirectShow başarısız olursa varsayılan arka uçla bir kez daha dene.
                _kamera.Dispose();
                _kamera = new VideoCapture(kameraNo);
            }

            if (!_kamera.IsOpened())
            {
                _kamera.Dispose();
                _kamera = null;
                throw new InvalidOperationException(
                    "Kamera açılamadı. Bilgisayarda kamera olmayabilir, başka bir uygulama kullanıyor olabilir " +
                    "veya Windows kamera izni kapalı olabilir (Ayarlar > Gizlilik > Kamera).");
            }

            _kamera.Set(VideoCaptureProperties.FrameWidth, 640);
            _kamera.Set(VideoCaptureProperties.FrameHeight, 480);
        }

        /// <summary>Kameradan bir kare okur. Okunamazsa false döner.</summary>
        public bool KareOku(Mat hedef)
        {
            if (!AcikMi) return false;
            return _kamera.Read(hedef) && !hedef.Empty();
        }

        public void Durdur()
        {
            if (_kamera == null) return;
            _kamera.Release();
            _kamera.Dispose();
            _kamera = null;
        }

        public void Dispose()
        {
            Durdur();
        }
    }
}
