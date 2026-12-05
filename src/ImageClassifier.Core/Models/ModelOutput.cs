using Microsoft.ML.Data;

namespace ImageClassifier.Core.Models;

/// <summary>
/// Modelin ürettiği çıktı. ML.NET bu sütunları otomatik doldurur.
/// </summary>
public class ModelOutput
{
    /// <summary>Tahmin edilen kategori.</summary>
    [ColumnName("PredictedLabel")]
    public string PredictedLabel { get; set; } = string.Empty;

    /// <summary>Her kategori için olasılık (güven skoru). Sırası modeldeki etiket sırasıdır.</summary>
    public float[] Score { get; set; } = Array.Empty<float>();
}
