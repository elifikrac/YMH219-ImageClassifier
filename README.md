# YMH219 - ML.NET ile Görüntü Sınıflandırma

Nesne Tabanlı Programlama (YMH 219) dersi için geliştirilen Windows Forms uygulaması. ML.NET ile **kodla eğitilen** bir görüntü sınıflandırma modeli, kullanıcının seçtiği görüntünün hangi kategoriye ait olduğunu tahmin eder ve güven skorunu gösterir.

## Kullanılan Teknolojiler / NuGet Paketleri
- C# / .NET 10, Windows Forms (PictureBox, Button, Label, OpenFileDialog)
- **Microsoft.ML** 4.0.2: ML.NET çekirdeği (MLContext, veri yükleme, değerlendirme, model kaydetme/yükleme)
- **Microsoft.ML.ImageAnalytics** 4.0.2: görüntü dosyalarını okuma (`LoadRawImageBytes`)
- **Microsoft.ML.Vision** 4.0.2: `ImageClassificationTrainer` ile transfer öğrenme
- **SciSharp.TensorFlow.Redist** 2.3.1: ML.NET Vision'ın kullandığı TensorFlow çalışma zamanı
- Visual Studio 2022

## Veri Seti ve Eğitim Ortamı
| Bilgi | Değer |
|---|---|
| Kategoriler | 2: **Daire**, **Kare** |
| Eğitim verisi | 120 görüntü (kategori başına 60), 128×128 PNG |
| Test ayrımı | %20 test (eğitimde kullanılmaz), ayrıca `test_images/` altında 10 ek test görüntüsü |
| Model | ML.NET `ImageClassificationTrainer`, hazır ağ: **MobilenetV2** (transfer öğrenme), 20 epoch |
| Eğitim ortamı | Dizüstü bilgisayar, **CPU** (GPU kullanılmadı) |
| Sonuç | Test doğruluğu **%100** |

Veri seti, `tools/veri_seti_olustur.py` betiğiyle üretilmiş **sentetik** görüntülerden oluşur: her görüntüde rastgele renk, boyut, konum ve (karelerde) açıyla çizilmiş tek bir daire veya kare vardır. Böylece lisans/gizlilik sorunu olmayan, tekrar üretilebilir küçük bir veri seti elde edilmiştir.

## Kurulum ve Çalıştırma
1. Depoyu indirin: `git clone https://github.com/elifikrac/YMH219-ImageClassifier.git`
2. `ImageClassifier.slnx` dosyasını Visual Studio ile açın (NuGet paketleri otomatik geri yüklenir).
3. **F5** ile çalıştırın.
4. **Modeli Eğit** butonuna basın. İlk eğitimde hazır ağ internetten indirilir; eğitim birkaç dakika sürebilir. Model `model.zip` olarak program klasörüne kaydedilir ve sonraki açılışlarda otomatik yüklenir.
5. **Görüntü Seç** ile `test_images` klasöründen bir görüntü seçin.

## Temel Özellikler
- Etiketli klasör yapısından (`dataset/KategoriAdi/...`) ML.NET ile model eğitimi ve test doğruluğunun gösterilmesi.
- Seçilen görüntünün PictureBox'ta gösterilmesi.
- Tahmin edilen kategori ve güven skorunun (olasılık, %) gösterilmesi.
- Model dosyası bulunamazsa, veri seti klasörü eksikse veya seçilen dosya geçersiz/bozuksa kullanıcıya hata mesajı gösterilir.
- Eğitim arka planda çalıştığı için arayüz donmaz.

## Sınıf Yapısı
| Sınıf | Görevi |
|---|---|
| `ImageData` | Modelin girdisi: görüntü yolu ve etiket |
| `ImagePrediction` | Modelin çıktısı: tahmin edilen etiket ve sınıf olasılıkları |
| `ModelTrainer` | Veri setini okur, ML.NET eğitim hattını kurar, modeli eğitir, değerlendirir ve kaydeder |
| `ImageClassifierModel` | Kaydedilen modeli yükler ve tek görüntü için tahmin yapar |
| `Form1` | Arayüz ve buton işlemleri |

## Ekran Görüntüleri
**Model eğitimi tamamlandı**

![Eğitim](screenshots/egitim.png)

**Seçilen görüntü için tahmin**

![Tahmin](screenshots/tahmin.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Veri seti sentetik ve basit olduğu için yüksek doğruluk gerçek fotoğraflara doğrudan genellenemez.
- ML.NET Vision (TensorFlow) yalnızca 64 bit Windows/Linux üzerinde çalışır; proje x64 olarak derlenir.
- İlk eğitim için internet bağlantısı gerekir (hazır MobilenetV2 ağı indirilir).
- Üç veya daha fazla kategori, tüm sınıfların skorlarını listeleme ve toplu tahmin eklenmemiştir.

## Öğrenci Bilgileri
- **Ad Soyad:** Elif İkra Çakmak
- **Öğrenci No:** 250541010
