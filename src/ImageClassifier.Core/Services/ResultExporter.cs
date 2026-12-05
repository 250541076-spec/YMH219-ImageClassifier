using System.Globalization;
using System.Text;
using ImageClassifier.Core.Models;

namespace ImageClassifier.Core.Services;

/// <summary>Tahmin sonuçlarını CSV dosyasına kaydeder (Excel ile açılabilir).</summary>
public static class ResultExporter
{
    public static void SaveToCsv(string filePath, IEnumerable<PredictionResult> results)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Dosya;Tahmin;Guven(%);Tum Skorlar");
        foreach (var r in results)
        {
            var all = string.Join(" | ", r.AllScores.Select(s => s.ToString()));
            sb.AppendLine(string.Join(';',
                Path.GetFileName(r.ImagePath),
                r.DisplayLabel,
                (r.Confidence * 100).ToString("F1", CultureInfo.InvariantCulture),
                all));
        }
        // UTF-8 BOM: Excel'in Türkçe karakterleri doğru göstermesi için
        File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
    }
}
