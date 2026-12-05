namespace ImageClassifier.Core.Models;

/// <summary>
/// Modele verilen tek bir satır: görüntünün dosya yolu ve (eğitimde) etiketi.
/// </summary>
public class ModelInput
{
    /// <summary>Görüntü dosyasının tam yolu.</summary>
    public string ImagePath { get; set; } = string.Empty;

    /// <summary>Görüntünün kategorisi (klasör adı). Tahminde boş bırakılır.</summary>
    public string Label { get; set; } = string.Empty;
}
