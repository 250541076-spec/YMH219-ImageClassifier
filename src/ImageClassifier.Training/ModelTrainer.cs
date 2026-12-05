using ImageClassifier.Core.Models;
using ImageClassifier.Core.Services;
using Microsoft.ML;

namespace ImageClassifier.Training;

/// <summary>
/// Görüntü sınıflandırma modelini eğitir, test eder ve kaydeder.
/// Yöntem: Transfer learning. Hazır eğitilmiş ResNet18 ağı her görüntüyü 512 sayılık bir
/// özellik vektörüne çevirir; bu vektörlerin üzerine basit bir çok sınıflı sınıflandırıcı eğitilir.
/// </summary>
public class ModelTrainer
{
    private readonly MLContext _mlContext = new(seed: 1); // seed: her çalıştırmada aynı sonuç

    /// <summary>
    /// data/images/kedi/*.jpg gibi bir klasör yapısından veri setini okur.
    /// Her alt klasörün adı, içindeki görüntülerin etiketidir.
    /// </summary>
    public List<ModelInput> LoadDataset(string imagesFolder)
    {
        if (!Directory.Exists(imagesFolder))
            throw new DirectoryNotFoundException($"Veri seti klasörü bulunamadı: {imagesFolder}");

        var data = Directory.GetDirectories(imagesFolder)
            .SelectMany(dir => ImageFileHelper.GetImagesInFolder(dir)
                .Select(file => new ModelInput { ImagePath = Path.GetFullPath(file), Label = Path.GetFileName(dir) }))
            .ToList();

        var categoryCount = data.Select(d => d.Label).Distinct().Count();
        if (categoryCount < 2)
            throw new InvalidOperationException("En az iki kategori (alt klasör) gerekli.");

        return data;
    }

    /// <summary>Veriyi işleyip modeli eğiten ML.NET işlem hattı (pipeline).</summary>
    private IEstimator<ITransformer> BuildPipeline()
    {
        return _mlContext.Transforms.Conversion.MapValueToKey("LabelKey", nameof(ModelInput.Label))
            // 1) Dosyayı diskten yükle
            .Append(_mlContext.Transforms.LoadImages("Image", imageFolder: "", inputColumnName: nameof(ModelInput.ImagePath)))
            // 2) ResNet18'in beklediği boyuta getir
            .Append(_mlContext.Transforms.ResizeImages("Image", imageWidth: 224, imageHeight: 224))
            // 3) Piksel değerlerini sayı dizisine çevir
            .Append(_mlContext.Transforms.ExtractPixels("Pixels", "Image"))
            // 4) Hazır ResNet18 ağı ile özellik vektörü çıkar
            .Append(_mlContext.Transforms.DnnFeaturizeImage("Features",
                m => m.ModelSelector.ResNet18(_mlContext, m.OutputColumn, m.InputColumn), "Pixels"))
            // 5) Çok sınıflı sınıflandırıcıyı eğit
            .Append(_mlContext.MulticlassClassification.Trainers.LbfgsMaximumEntropy(
                labelColumnName: "LabelKey", featureColumnName: "Features"))
            // 6) Sayısal tahmini tekrar kategori adına çevir
            .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));
    }

    /// <summary>Modeli eğitir, test verisiyle değerlendirir ve dosyaya kaydeder.</summary>
    public void TrainAndSave(List<ModelInput> dataset, string modelPath, double testFraction = 0.2)
    {
        var allData = _mlContext.Data.LoadFromEnumerable(dataset);
        allData = _mlContext.Data.ShuffleRows(allData, seed: 1);
        var split = _mlContext.Data.TrainTestSplit(allData, testFraction, seed: 1);

        Console.WriteLine("Model eğitiliyor... (bilgisayara göre birkaç dakika sürebilir)");
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var model = BuildPipeline().Fit(split.TrainSet);
        Console.WriteLine($"Eğitim süresi: {watch.Elapsed.TotalSeconds:F1} sn");

        Evaluate(model, split.TestSet);

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(modelPath))!);
        _mlContext.Model.Save(model, allData.Schema, modelPath);
        Console.WriteLine($"Model kaydedildi: {Path.GetFullPath(modelPath)}");
    }

    private void Evaluate(ITransformer model, IDataView testSet)
    {
        var predictions = model.Transform(testSet);
        var metrics = _mlContext.MulticlassClassification.Evaluate(predictions, labelColumnName: "LabelKey");

        Console.WriteLine();
        Console.WriteLine("=== Test sonuçları ===");
        Console.WriteLine($"Doğruluk (MicroAccuracy): %{metrics.MicroAccuracy * 100:F1}");
        Console.WriteLine($"Sınıf ortalaması (MacroAccuracy): %{metrics.MacroAccuracy * 100:F1}");
        Console.WriteLine($"LogLoss: {metrics.LogLoss:F3}");
        Console.WriteLine(metrics.ConfusionMatrix.GetFormattedConfusionTable());
    }
}
