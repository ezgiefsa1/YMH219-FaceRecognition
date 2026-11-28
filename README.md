# YMH219-FaceRecognition — OpenCV ile Yüz Algılama ve Tanıma

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. **OpenCvSharp** (OpenCV'nin C# sürümü) kullanılarak kameradan veya resim dosyasından görüntü alınır, yüzler **dikdörtgenle işaretlenir** ve kullanıcının kendi eklediği küçük yerel örnek kümesiyle eğitilen **LBPH** modeli ile yüzün kime ait olduğu tahmin edilir. Tahmin edilen etiket ve güven skoru arayüzde gösterilir.

## Kullanılan Teknolojiler / NuGet Paketleri

- C# / .NET Framework 4.8, Windows Forms
- [`OpenCvSharp4`](https://www.nuget.org/packages/OpenCvSharp4) — OpenCV'nin C# sarmalayıcısı
- [`OpenCvSharp4.runtime.win`](https://www.nuget.org/packages/OpenCvSharp4.runtime.win) — Windows için OpenCV native DLL'leri (contrib `face` modülü dahil)
- OpenCV sınıfları:
  - `VideoCapture` — kameradan görüntü alma
  - `CascadeClassifier` + `haarcascade_frontalface_default.xml` — yüz algılama (Haar Cascade)
  - `LBPHFaceRecognizer` (`OpenCvSharp.Face`) — yüz tanıma
  - `Cv2.CvtColor`, `Cv2.EqualizeHist`, `Cv2.Resize`, `Cv2.Rectangle` — görüntü işleme ve çizim

## Proje Yapısı

| Sınıf | Görevi |
|---|---|
| `MainForm` | Arayüz; butonları servis sınıflarına bağlar, kareleri işleyip PictureBox'ta gösterir |
| `KameraServisi` | `VideoCapture`'ı sarmalar: Başlat, KareOku, Durdur. Kamera yoksa anlaşılır hata fırlatır |
| `YuzAlgilayici` | Haar Cascade modelini yükler, görüntüdeki yüzlerin dikdörtgenlerini bulur. Model dosyası yoksa hata fırlatır |
| `YuzTanimayici` | `LBPHFaceRecognizer`'ı sarmalar: örneklerle eğitir, yeni yüz için etiket + mesafe döndürür |
| `OrnekDeposu` | Eğitim örneklerini her etiket için ayrı klasörde `.png` olarak saklar ve geri yükler |
| `TahminSonucu` | Tek bir tahminin sonucu (etiket, mesafe, güven yüzdesi, tanındı mı) |
| `GoruntuYardimcisi` | Mat ↔ dosya / Bitmap dönüşümleri ve yüzü tanıma için hazırlama (gri, 100x100, histogram eşitleme) |

## Kurulum ve Çalıştırma

1. Depoyu klonlayın veya ZIP olarak indirin.
2. `YMH219-FaceRecognition.slnx` dosyasını **Visual Studio 2026** ile açın (Visual Studio 2022 17.13 ve sonrası da açabilir).
3. Visual Studio NuGet paketlerini (OpenCvSharp4) otomatik indirir. İndirmezse *Solution Explorer'da çözüme sağ tık > Restore NuGet Packages* yapın. İnternet bağlantısı gerekir.
4. **F5** ile çalıştırın. Uygulama 64 bit (x64) olarak derlenir.
5. Kamera kullanmak için Windows'ta *Ayarlar > Gizlilik ve güvenlik > Kamera* bölümünden masaüstü uygulamalarına izin verilmiş olmalıdır. Kamera yoksa **Görüntü Seç** ile resim dosyasından da çalışır.

## Kullanım

1. **Kamera Başlat** (veya **Görüntü Seç**) — yüzler sarı dikdörtgenle işaretlenir.
2. **Etiket** kutusuna bir isim yazın (ör. `Ezgi`), kameraya bakarken **Örnek Ekle**'ye 8–10 kez basın (başınızı hafifçe çevirerek).
3. İkinci bir etiket ekleyin: bir gönüllü arkadaş, ya da kendi yüzünüz için `Ezgi-Gözlüklü` gibi farklı bir durum. Resimden örnek eklemek için önce **Görüntü Seç** ile resmi açıp sonra **Örnek Ekle**'ye basın.
4. **Modeli Eğit**'e basın. Artık yüzün üstünde tahmin edilen isim ve güven yüzdesi görünür (yeşil: tanındı, kırmızı: Bilinmiyor).

## Temel Özellikler

- Kameradan canlı görüntü (**Kamera Başlat / Durdur**) veya dosyadan resim (**Görüntü Seç**)
- Haar Cascade ile yüz algılama; **birden fazla yüz** aynı karede ayrı ayrı işaretlenir
- **Basit eğitim ekranı:** etiket yazıp örnek ekleme, etiket listesi (örnek sayılarıyla), etiket silme, örnek klasörünü açma
- LBPH ile tanıma; **etiket + güven yüzdesi + mesafe** hem resmin üstünde hem Sonuç panelinde gösterilir
- Ayarlanabilir **eşik değeri**: mesafe eşikten büyükse yüz "Bilinmiyor" sayılır
- **Algılanan yüzleri ayrı klasöre kaydetme** (`%AppData%\YMH219-FaceRecognition\AlgilananYuzler`)
- Örnekler kalıcıdır: uygulama yeniden açıldığında model kayıtlı örneklerle otomatik eğitilir
- Üstteki renkli şerit uygulamanın durumunu gösterir (gri: Hazır, yeşil: Kamera açık, mavi: Resim, kırmızı: Hata)
- **Hata yönetimi:** kamera açılamazsa, model dosyası bulunamazsa, resim bozuksa, örnek yetersizse uygulama kapanmaz; kullanıcıya mesaj gösterilir

## Ekran Görüntüleri

### Yüz algılama
![Yüz algılama](screenshots/algilama.png)

### Yüz tanıma
![Yüz tanıma](screenshots/tanima.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Haar Cascade yalnızca **önden bakan** yüzleri iyi algılar; yandan bakış, düşük ışık veya çok uzak yüzler kaçabilir.
- LBPH basit bir yöntemdir; az örnekle ışık ve açı değişince güven düşer. Her etiket için 8–15 örnek önerilir.
- "Güven yüzdesi", LBPH mesafesinden basitçe `100 - mesafe` olarak hesaplanır; gerçek bir olasılık değildir.
- OpenCvSharp'ın Windows paketi yalnızca 64 bit DLL içerdiği için uygulama x64 derlenir.
- Örnekler bilgisayarda `%AppData%\YMH219-FaceRecognition\Ornekler` klasöründe tutulur ve depoya yüklenmez.

## Kapsam ve Güvenlik

Bu uygulama yalnızca ders kapsamında, **yerel ve gönüllü** örneklerle denenmiştir. Görüntüler hiçbir yere gönderilmez; tüm işlem bilgisayarın kendisinde yapılır.

## Öğrenci Bilgileri

- **Ad Soyad:** Ezgi Efsa Güleç
- **Öğrenci No:** 250541023
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
