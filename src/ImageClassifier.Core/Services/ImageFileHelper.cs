namespace ImageClassifier.Core.Services;

/// <summary>Desteklenen görüntü dosyası türleriyle ilgili yardımcı metotlar.</summary>
public static class ImageFileHelper
{
    public static readonly string[] SupportedExtensions = { ".jpg", ".jpeg", ".png", ".bmp" };

    /// <summary>OpenFileDialog için filtre metni.</summary>
    public const string DialogFilter = "Görüntü dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

    public static bool IsSupported(string path) =>
        SupportedExtensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);

    /// <summary>Bir klasördeki (alt klasörler dahil değil) tüm desteklenen görüntüleri döndürür.</summary>
    public static IEnumerable<string> GetImagesInFolder(string folder, bool recursive = false) =>
        Directory.EnumerateFiles(folder, "*.*", recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly)
                 .Where(IsSupported)
                 .OrderBy(p => p);
}
