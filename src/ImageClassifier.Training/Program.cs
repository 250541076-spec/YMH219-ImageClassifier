using ImageClassifier.Training;

// Kullanım: dotnet run --project src/ImageClassifier.Training [veri klasörü] [model yolu]
// Varsayılan: data/images  ->  model/model.zip  (depo kök klasörüne göre)
try
{
    var root = FindRepositoryRoot();
    var imagesFolder = args.Length > 0 ? args[0] : Path.Combine(root, "data", "images");
    var modelPath = args.Length > 1 ? args[1] : Path.Combine(root, "model", "model.zip");

    var trainer = new ModelTrainer();
    var dataset = trainer.LoadDataset(imagesFolder);

    Console.WriteLine($"Veri seti: {imagesFolder}");
    foreach (var group in dataset.GroupBy(d => d.Label).OrderBy(g => g.Key))
        Console.WriteLine($"  {group.Key}: {group.Count()} görüntü");
    Console.WriteLine($"  Toplam: {dataset.Count}");
    Console.WriteLine();

    trainer.TrainAndSave(dataset, modelPath);
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"HATA: {ex.Message}");
    return 1;
}

// .sln dosyasını bulana kadar yukarı çıkar; böylece program nereden çalıştırılırsa çalıştırılsın doğru klasörü bulur.
static string FindRepositoryRoot()
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir != null && !dir.GetFiles("*.sln").Any())
        dir = dir.Parent;
    return dir?.FullName ?? Directory.GetCurrentDirectory();
}
