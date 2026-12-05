namespace ImageClassifier.Core.Models;

/// <summary>Bir kategori ve o kategoriye ait güven skoru.</summary>
public record ClassScore(string Label, float Confidence)
{
    public override string ToString() => $"{LabelNames.ToDisplay(Label)}: %{Confidence * 100:F1}";
}
