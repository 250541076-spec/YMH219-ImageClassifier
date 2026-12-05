using ImageClassifier.Core.Models;
using ImageClassifier.Core.Services;

namespace ImageClassifier.WinForms;

/// <summary>
/// Ana pencere. Sadece arayüz işlerini yapar; tahmin işini ImageClassifierService'e bırakır.
/// </summary>
public partial class MainForm : Form
{
    private const string ModelFileName = "model.zip";

    private ImageClassifierService? _classifier;
    private readonly List<PredictionResult> _batchResults = new();

    public MainForm()
    {
        InitializeComponent();
    }

    // Form açılınca modeli yükle. Model yoksa kullanıcıya söyle ve tahmin butonlarını kapat.
    private void MainForm_Load(object? sender, EventArgs e)
    {
        var modelPath = Path.Combine(AppContext.BaseDirectory, ModelFileName);
        try
        {
            Cursor = Cursors.WaitCursor;
            SetStatus("Model yükleniyor...");
            _classifier = new ImageClassifierService(modelPath);
            var labels = string.Join(", ", _classifier.Labels.Select(LabelNames.ToDisplay));
            SetStatus($"Model yüklendi. Kategoriler: {labels}");
        }
        catch (Exception ex)
        {
            SetPredictionButtonsEnabled(false);
            SetStatus("Model yüklenemedi!");
            ShowError("Model yüklenemedi", ex.Message);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void btnSelectImage_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Sınıflandırılacak görüntüyü seçin",
            Filter = ImageFileHelper.DialogFilter,
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            ClassifyImage(dialog.FileName);
    }

    /// <summary>Seçilen görüntüyü gösterir ve tahmin sonucunu ekrana yazar.</summary>
    private void ClassifyImage(string path)
    {
        if (_classifier == null)
        {
            ShowError("Model yok", "Model yüklenmediği için tahmin yapılamıyor.");
            return;
        }

        try
        {
            Cursor = Cursors.WaitCursor;
            ShowImage(path);
            var result = _classifier.Predict(path);
            ShowResult(result);
            SetStatus($"Tahmin tamamlandı: {Path.GetFileName(path)}");
        }
        catch (Exception ex)
        {
            ClearResult();
            SetStatus("Tahmin yapılamadı.");
            ShowError("Tahmin hatası", ex.Message);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// Görüntüyü PictureBox'a yükler. Dosyayı kilitlememek için önce belleğe kopyalanır.
    /// </summary>
    private void ShowImage(string path)
    {
        Image newImage;
        try
        {
            using var stream = new MemoryStream(File.ReadAllBytes(path));
            using var temp = Image.FromStream(stream);
            newImage = new Bitmap(temp);
        }
        catch (Exception ex) when (ex is ArgumentException or OutOfMemoryException)
        {
            throw new InvalidDataException($"Dosya geçerli bir görüntü değil: {Path.GetFileName(path)}");
        }

        picImage.Image?.Dispose();
        picImage.Image = newImage;
    }

    private void ShowResult(PredictionResult result)
    {
        lblPrediction.Text = result.DisplayLabel;
        lblConfidence.Text = $"Güven skoru: %{result.Confidence * 100:F1}";
        prgConfidence.Value = (int)Math.Round(result.Confidence * 100);
        lblPrediction.ForeColor = result.Confidence >= 0.6f ? Color.SteelBlue : Color.DarkOrange;

        lstScores.Items.Clear();
        foreach (var score in result.AllScores)
            lstScores.Items.Add(score);
    }

    private void ClearResult()
    {
        lblPrediction.Text = "-";
        lblConfidence.Text = "Güven skoru: -";
        prgConfidence.Value = 0;
        lstScores.Items.Clear();
    }

    // ---- Toplu tahmin (isteğe bağlı geliştirme) ----

    private async void btnPredictFolder_Click(object? sender, EventArgs e)
    {
        if (_classifier == null) return;

        using var dialog = new FolderBrowserDialog { Description = "Görüntülerin bulunduğu klasörü seçin" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var folder = dialog.SelectedPath;
        if (!ImageFileHelper.GetImagesInFolder(folder).Any())
        {
            ShowError("Görüntü bulunamadı", "Seçilen klasörde desteklenen görüntü dosyası (jpg, png, bmp) yok.");
            return;
        }

        SetPredictionButtonsEnabled(false);
        prgBatch.Visible = true;
        prgBatch.Value = 0;
        SetStatus("Toplu tahmin yapılıyor...");

        try
        {
            var progress = new Progress<int>(p => prgBatch.Value = p);
            List<string> errors = new();
            // Uzun süren işi arka planda yap ki pencere donmasın
            var results = await Task.Run(() => _classifier.PredictFolder(folder, out errors, progress));

            _batchResults.Clear();
            _batchResults.AddRange(results);
            FillResultsGrid();

            SetStatus($"{results.Count} görüntü tahmin edildi." + (errors.Count > 0 ? $" {errors.Count} dosya atlandı." : ""));
            if (errors.Count > 0)
                MessageBox.Show(this, "Şu dosyalar işlenemedi:\n\n" + string.Join("\n", errors.Take(15)),
                    "Bazı dosyalar atlandı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            SetStatus("Toplu tahmin başarısız.");
            ShowError("Toplu tahmin hatası", ex.Message);
        }
        finally
        {
            prgBatch.Visible = false;
            SetPredictionButtonsEnabled(true);
            btnSaveResults.Enabled = _batchResults.Count > 0;
        }
    }

    private void FillResultsGrid()
    {
        dgvResults.Rows.Clear();
        foreach (var r in _batchResults)
            dgvResults.Rows.Add(Path.GetFileName(r.ImagePath), r.DisplayLabel, $"%{r.Confidence * 100:F1}");
    }

    // Tablodan bir satır seçilince o görüntüyü ve skorlarını göster
    private void dgvResults_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvResults.CurrentRow == null) return;
        var index = dgvResults.CurrentRow.Index;
        if (index < 0 || index >= _batchResults.Count) return;

        var result = _batchResults[index];
        try
        {
            ShowImage(result.ImagePath);
            ShowResult(result);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message);
        }
    }

    private void btnSaveResults_Click(object? sender, EventArgs e)
    {
        if (_batchResults.Count == 0) return;

        using var dialog = new SaveFileDialog
        {
            Title = "Tahmin sonuçlarını kaydet",
            Filter = "CSV dosyası (*.csv)|*.csv",
            FileName = $"tahminler_{DateTime.Now:yyyyMMdd_HHmm}.csv",
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            ResultExporter.SaveToCsv(dialog.FileName, _batchResults);
            SetStatus($"Sonuçlar kaydedildi: {dialog.FileName}");
        }
        catch (Exception ex)
        {
            ShowError("Kaydetme hatası", ex.Message);
        }
    }

    // ---- Sürükle-bırak ----

    private void MainForm_DragEnter(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
            e.Effect = DragDropEffects.Copy;
    }

    private void MainForm_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
            ClassifyImage(files[0]);
    }

    // ---- Yardımcılar ----

    private void SetPredictionButtonsEnabled(bool enabled)
    {
        btnSelectImage.Enabled = enabled && _classifier != null;
        btnPredictFolder.Enabled = enabled && _classifier != null;
        AllowDrop = enabled && _classifier != null;
    }

    private void SetStatus(string text) => lblStatus.Text = text;

    private void ShowError(string title, string message) =>
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
}
