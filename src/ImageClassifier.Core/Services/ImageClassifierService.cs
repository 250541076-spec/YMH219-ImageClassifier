using ImageClassifier.Core.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Core.Services;

/// <summary>
/// Eğitilmiş modeli (model.zip) yükler ve görüntüler için tahmin üretir.
/// Arayüz (WinForms) yalnızca bu sınıfla konuşur; ML.NET ayrıntılarını bilmez.
/// </summary>
public sealed class ImageClassifierService : IDisposable
{
    private readonly PredictionEngine<ModelInput, ModelOutput> _engine;
    private readonly string[] _labels;

    /// <summary>Modeldeki kategoriler (ör. kedi, kopek, kus).</summary>
    public IReadOnlyList<string> Labels => _labels;

    public ImageClassifierService(string modelPath)
    {
        if (string.IsNullOrWhiteSpace(modelPath) || !File.Exists(modelPath))
            throw new FileNotFoundException($"Model dosyası bulunamadı: {modelPath}\nÖnce eğitim projesini çalıştırıp model.zip oluşturun.", modelPath);

        var mlContext = new MLContext();
        ITransformer model;
        try
        {
            model = mlContext.Model.Load(modelPath, out _);
        }
        catch (Exception ex)
        {
            throw new InvalidDataException($"Model dosyası okunamadı veya bozuk: {modelPath}", ex);
        }

        _engine = mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(model);
        _labels = ReadLabelNames(_engine.OutputSchema);
    }

    /// <summary>Tek bir görüntü için tahmin yapar.</summary>
    public PredictionResult Predict(string imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
            throw new FileNotFoundException($"Görüntü dosyası bulunamadı: {imagePath}", imagePath);
        if (!ImageFileHelper.IsSupported(imagePath))
            throw new ArgumentException($"Desteklenmeyen dosya türü: {Path.GetExtension(imagePath)}");

        ModelOutput output;
        try
        {
            output = _engine.Predict(new ModelInput { ImagePath = imagePath });
        }
        catch (Exception ex)
        {
            throw new InvalidDataException($"Görüntü işlenemedi (dosya bozuk olabilir): {Path.GetFileName(imagePath)}", ex);
        }

        var scores = output.Score
            .Select((score, i) => new ClassScore(i < _labels.Length ? _labels[i] : $"#{i}", score))
            .OrderByDescending(s => s.Confidence)
            .ToList();

        return new PredictionResult(imagePath, output.PredictedLabel, scores);
    }

    /// <summary>
    /// Bir klasördeki tüm görüntüleri toplu olarak tahmin eder.
    /// İşlenemeyen dosyalar atlanır ve <paramref name="errors"/> listesine eklenir.
    /// </summary>
    public List<PredictionResult> PredictFolder(string folder, out List<string> errors, IProgress<int>? progress = null)
    {
        if (!Directory.Exists(folder))
            throw new DirectoryNotFoundException($"Klasör bulunamadı: {folder}");

        var results = new List<PredictionResult>();
        errors = new List<string>();
        var files = ImageFileHelper.GetImagesInFolder(folder).ToList();

        for (int i = 0; i < files.Count; i++)
        {
            try
            {
                results.Add(Predict(files[i]));
            }
            catch (Exception ex)
            {
                errors.Add($"{Path.GetFileName(files[i])}: {ex.Message}");
            }
            progress?.Report((i + 1) * 100 / files.Count);
        }
        return results;
    }

    /// <summary>Score sütunundaki sıra ile eşleşen kategori adlarını modelden okur.</summary>
    private static string[] ReadLabelNames(DataViewSchema schema)
    {
        var scoreColumn = schema["Score"];
        VBuffer<ReadOnlyMemory<char>> names = default;
        scoreColumn.GetSlotNames(ref names);
        return names.DenseValues().Select(n => n.ToString()).ToArray();
    }

    public void Dispose() => _engine.Dispose();
}
