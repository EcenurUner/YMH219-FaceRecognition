# YMH219 - OpenCV ile Yüz Algılama ve Tanıma Uygulaması

Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında geliştirilmiş, OpenCvSharp4 kütüphanesi ve Haar Cascade sınıflandırıcısı kullanılarak canlı kamera akışından veya seçilen resimlerden yüz algılama, etiketleme ve yüz kırpıp kaydetme işlemlerini gerçekleştiren bir Windows Forms masaüstü uygulamasıdır.

---

## 🚀 Proje Amacı ve Açıklaması
Bu uygulamanın temel amacı; bilgisayarlı görü (Computer Vision) teknikleri ve nesne yönelimli programlama (OOP) prensiplerini birleştirerek:
- Canlı kamera (webcam) veya harici resim dosyaları üzerinden insan yüzlerini eşzamanlı olarak tespit etmek,
- Tespit edilen yüzlerin koordinatlarını belirleyip yeşil sınırlayıcı kutu (bounding box) ve güven skoruyla işaretlemek,
- Tanımlanan gönüllü/yerel etiketleri (Ecenur, Gönüllü 1, Gönüllü 2 vb.) yüzlerle eşleştirmek,
- Algılanan yüz bölgelerini otomatik kırparak `Faces/` klasörüne arşivlemektir.

---

## 🛠️ Kullanılan Teknolojiler
- **Programlama Dili:** C# 13 / .NET 10.0
- **Platform:** Windows Forms (WinForms Desktop)
- **Görüntü İşleme Kütüphanesi:** `OpenCvSharp4.Windows` (v4.10.x)
- **GDI+ Entegrasyonu:** `OpenCvSharp4.Extensions`
- **Algoritma / Model:** Haar Feature-based Cascade Classifier (`haarcascade_frontalface_default.xml`)
- **Sürüm Kontrolü:** Git & GitHub

---

## 💻 Kurulum ve Çalıştırma Adımları

1. **Depoyu Klonlayın:**
   ```bash
   git clone https://github.com/EcenurUner/YMH219-FaceRecognition.git
   ```
2. **Projeyi Açın:**
   - `YMH219-FaceRecognition.sln` veya `.csproj` dosyasını **Visual Studio 2022 / 2026** ile açın.
3. **NuGet Paketlerini Geri Yükleyin:**
   - Proje derlendiğinde `OpenCvSharp4.Windows` ve `OpenCvSharp4.Extensions` paketleri otomatik olarak yüklenecektir.
4. **Çalıştırın:**
   - `F5` tuşuna basarak uygulamayı başlatın.
   - **Görüntü Seç** butonu ile bilgisayarınızdan herhangi bir fotoğraf yükleyebilir veya **Kamerayı Başlat** butonu ile canlı web kamerası üzerinden yüz algılamayı test edebilirsiniz.
   - **Yüzü Kaydet** butonu ile tespit edilen yüzleri kırpıp diske kaydedebilirsiniz.

---

## 🏗️ OOP Mimarisi ve Sınıf Yapısı

Proje, SOLID prensiplerine ve nesne tabanlı programlamanın temel ilkelerine (Kapsülleme, Sorumlulukların Ayrılığı) uygun olarak 4 temel bileşenden oluşmaktadır:

- **`DetectedFace.cs` (Veri Modeli):** Algılanan her bir yüzün koordinatlarını (`Rect Box`), atanan kişiyi (`string Label`), güven katsayısını (`double Confidence`), zaman damgasını ve kırpılmış matris görüntüsünü (`Mat CropImage`) kapsülleyen sınıftır.
- **`FaceDetector.cs` (Algılama Motoru):** Haar Cascade XML model dosyasının otomatik yönetimini sağlayan, görüntü üzerinde gri tonlama ve histogram eşitleme ön işlemleri uygulayarak yüzleri tespit eden ve görsel kutuları çizen motordur. `IDisposable` arayüzü ile unmanaged OpenCV kaynaklarını güvenle serbest bırakır.
- **`FaceRecognizerService.cs` (Tanıma & Arşivleme Servisi):** Gönüllü kişi etiketlerini yöneten, aktif etiketi belirleyen ve tespit edilen yüzleri diske (`Faces/` dizini altına) adlandırarak kaydeden servis katmanıdır.
- **`Form1.cs` (Arayüz & Olay Katmanı):** Kamera döngüsünü, dosya seçim iletişim kutusunu, PictureBox çizimlerini ve kullanıcı kontrollerini asenkron/olay güdümlü olarak yöneten form sınıfıdır.

---

## 📸 Ekran Görüntüleri

### 1. Çoklu Yüz Algılama ve Etiketleme
Uygulamanın birden fazla insan yüzünü eşzamanlı olarak tespit edip sınırlayıcı kutular ve güven oranlarıyla etiketlemesi:
![Çoklu Yüz Algılama](screenshot1.png)

### 2. Yüz Kırpma ve Diske Kaydetme
Tespit edilen yüz bölgelerinin başarıyla kırpılarak `Faces/` klasörüne arşivlenmesi:
![Yüz Kaydetme](screenshot2.png)

---

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları
- Haar Cascade algoritması doğrudan önden bakan (frontal) yüzlerde en yüksek başarıyı gösterir; aşırı profilden veya karanlık açılardan gelen yüzlerde tespit oranı düşebilir.
- Gelecek versiyonlarda derin öğrenme tabanlı DNN (Deep Neural Network) yüz algılama modelleri entegre edilebilir.

---

## 👤 Öğrenci Bilgileri
- **Ad Soyad:** Ecenur Üner
- **Öğrenci No:** [250541078]
- **Ders:** Nesne Tabanlı Programlama (YMH 219)