namespace ImageClassifier.Core.Models;

/// <summary>
/// Arayüze gönderilen, okunması kolay tahmin sonucu.
/// </summary>
public class PredictionResult
{
    public PredictionResult(string imagePath, string predictedLabel, IReadOnlyList<ClassScore> allScores)
    {
        ImagePath = imagePath;
        PredictedLabel = predictedLabel;
        AllScores = allScores;
    }

    public string ImagePath { get; }

    /// <summary>Tahmin edilen kategori (klasör adı, ör. "kedi").</summary>
    public string PredictedLabel { get; }

    /// <summary>Kullanıcıya gösterilecek ad (ör. "Kedi").</summary>
    public string DisplayLabel => LabelNames.ToDisplay(PredictedLabel);

    /// <summary>Tüm kategorilerin skorları, büyükten küçüğe sıralı.</summary>
    public IReadOnlyList<ClassScore> AllScores { get; }

    /// <summary>Tahmin edilen kategorinin güven skoru (0-1 arası).</summary>
    public float Confidence => AllScores.Count > 0 ? AllScores[0].Confidence : 0f;
}
