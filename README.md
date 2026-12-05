# YMH219-ImageClassifier — ML.NET ile Görüntü Sınıflandırma

Bir görüntünün **Kedi**, **Köpek** veya **Kuş** olduğunu tahmin eden Windows Forms uygulaması.
Model ML.NET ile **kodla** eğitildi. Uygulama bu modeli yükleyip seçilen görüntü için kategori ve güven skoru gösteriyor.

| | |
|---|---|
| **Öğrenci** | Sabiha Nur Çay |
| **Öğrenci No** | 250541076 |
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
| **Ödev** | ML.NET Image Classifier |

## Kullanılan Teknolojiler / NuGet Paketleri

- C# / .NET 8, Windows Forms, Visual Studio
- `Microsoft.ML` 6.0.0 — ML.NET çekirdeği
- `Microsoft.ML.ImageAnalytics` 6.0.0 — görüntü yükleme, boyutlandırma, piksel çıkarma
- `Microsoft.ML.OnnxTransformer` 6.0.0 ve `Microsoft.ML.OnnxRuntime` 1.32.0 — hazır sinir ağını çalıştırma
- `Microsoft.ML.DnnImageFeaturizer.ResNet18` 0.24.0 — hazır eğitilmiş ResNet18 modeli (yalnızca eğitim projesinde)

## Proje Yapısı

```
YMH219-ImageClassifier.sln
src/
  ImageClassifier.Core/        Ortak sınıflar (arayüzden bağımsız)
    Models/ModelInput.cs         Modele giren veri (görüntü yolu, etiket)
    Models/ModelOutput.cs        Modelin çıktısı (tahmin, skorlar)
    Models/PredictionResult.cs   Arayüze giden sonuç (etiket, güven, tüm skorlar)
    Services/ImageClassifierService.cs  Modeli yükler, tahmin yapar, hata kontrolü yapar
    Services/ResultExporter.cs   Sonuçları CSV'ye kaydeder
  ImageClassifier.Training/    Modeli eğiten konsol uygulaması
    ModelTrainer.cs              Veri okuma, pipeline, eğitim, test, kaydetme
  ImageClassifier.WinForms/    Kullanıcı arayüzü
    MainForm.cs                  Görüntü seçme, PictureBox, sonuç gösterme
data/images/{kedi,kopek,kus}/  Eğitim veri seti
samples/                       Modelin hiç görmediği deneme görüntüleri
model/model.zip                Eğitilmiş model
tools/download_dataset.py      Veri setini indiren betik
```

## Veri Seti ve Eğitim Ortamı

- **Veri seti:** [STL-10](https://cs.stanford.edu/~acoates/stl10/) (Stanford) veri setinin eğitim kısmından alınan
  **3 kategori × 100 görüntü = 300 görüntü** (96×96 piksel). Kaynak: Hugging Face `tanganke/stl10`.
- **Kategori sayısı:** 3 (kedi, köpek, kuş)
- **Bölme:** %80 eğitim / %20 test
- **Yöntem:** Transfer learning. Hazır eğitilmiş **ResNet18** ağı her görüntüyü bir özellik vektörüne çevirir;
  bunun üzerine **LbfgsMaximumEntropy** çok sınıflı sınıflandırıcısı eğitilir.
- **Eğitim ortamı:** CPU (GPU kullanılmadı), Apple M5 işlemci (Mac). Eğitim süresi yaklaşık 3–5 saniye.
- **Test sonucu:** Doğruluk **%97,1** (75 test görüntüsünden 73'ü doğru)

```
          ||========================
PREDICTED ||  kedi |   kus | kopek | Recall
TRUTH     ||========================
     kedi ||    24 |     0 |     1 | 0,9600
      kus ||     0 |    18 |     0 | 1,0000
    kopek ||     1 |     0 |    24 | 0,9600
```

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11 (64 bit), Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü), .NET 8 SDK

1. Depoyu klonlayın:
   ```
   git clone https://github.com/250541076-spec/YMH219-ImageClassifier.git
   ```
2. `YMH219-ImageClassifier.sln` dosyasını Visual Studio ile açın.
3. Solution Explorer'da **ImageClassifier.WinForms** projesine sağ tıklayıp **Set as Startup Project** seçin.
4. **F5** ile çalıştırın. NuGet paketleri ilk derlemede otomatik iner.
5. **"Görüntü Seç ve Tahmin Et"** butonuna basıp `samples/` klasöründen bir görüntü seçin.

Eğitilmiş model depoda hazır (`model/model.zip`), tekrar eğitmeye gerek yok.
Modeli yeniden eğitmek için **ImageClassifier.Training** projesini çalıştırın
(veya komut satırında `dotnet run --project src/ImageClassifier.Training`).
Bu komut `data/images` klasörünü okuyup `model/model.zip` dosyasını yeniden oluşturur.

## Uygulamanın Temel Özellikleri

- Görüntü seçme (OpenFileDialog) veya pencereye **sürükle-bırak**
- Seçilen görüntünün **PictureBox**'ta gösterilmesi
- Tahmin edilen kategori ve **güven skoru** (yüzde ve ilerleme çubuğu; düşük güvende turuncu renk)
- **Tüm sınıfların** güven skorlarının listelenmesi
- Bir klasördeki tüm görüntüleri **toplu tahmin** etme (arka planda, pencere donmadan)
- Toplu tahmin sonuçlarını **CSV dosyasına kaydetme**
- Hata yönetimi: model dosyası yok/bozuk, görüntü yok, desteklenmeyen dosya türü, bozuk görüntü, boş klasör

## Ekran Görüntüleri

![Tek görüntü tahmini](docs/screenshots/tek-tahmin.png)

![Toplu tahmin](docs/screenshots/toplu-tahmin.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Model yalnızca 3 kategoriyi biliyor. Başka bir şeyin (ör. araba) resmi verilirse yine bu üçünden birini söyler.
  Böyle durumlarda güven skoru genelde daha düşük çıkar.
- Eğitim görüntüleri küçük (96×96) ve az sayıda (300). Daha büyük bir veri setiyle doğruluk artabilir.
- `model.zip` dosyası, içinde ResNet18 ağı olduğu için yaklaşık 57 MB.
- Uygulama Windows Forms kullandığı için yalnızca Windows'ta çalışır (Core ve Training projeleri çapraz platformdur).
