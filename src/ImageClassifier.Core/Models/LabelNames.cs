namespace ImageClassifier.Core.Models;

/// <summary>
/// Klasör adlarını (Türkçe karakter içermeyen) ekranda gösterilecek adlara çevirir.
/// Klasörlerde Türkçe karakter kullanmıyoruz çünkü Windows/Mac arasında dosya adı sorunları çıkabiliyor.
/// </summary>
public static class LabelNames
{
    private static readonly Dictionary<string, string> DisplayNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["kedi"] = "Kedi",
        ["kopek"] = "Köpek",
        ["kus"] = "Kuş",
    };

    public static string ToDisplay(string label) =>
        DisplayNames.TryGetValue(label, out var name) ? name : label;
}
