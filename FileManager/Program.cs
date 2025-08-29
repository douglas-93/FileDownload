using FileManager;

var df = new DownloadFile();
var ct = new CancellationTokenSource(TimeSpan.FromSeconds(10));
var url = "https://ash-speed.hetzner.com/1GB.bin";
var outputPath = "downloaded_file.bin";


var progress = new Progress<(long BytesDownloaded, long? TotalBytes, double? ProgressPercentage)>(p =>
{
    double? totalMegaBytes = 0;
    if (p.TotalBytes.HasValue)
    {
        totalMegaBytes = p.TotalBytes / 1024.0 / 1024.0;
    }
    string message = p.TotalBytes.HasValue && p.ProgressPercentage.HasValue
        ? $"Progresso: {(p.BytesDownloaded / 1024.0 / 1024.0):F2}MB de {totalMegaBytes:F2}MB ({p.ProgressPercentage:F2}%)"
        : $"Progresso: {(p.BytesDownloaded / 1024.0 / 1024.0):F2}MB (tamanho total desconhecido)";

    Console.Write($"\r{message}");
    Console.Out.Flush();
});

try
{
    await df.DownloadAsync(url, outputPath, progress, ct.Token);
    Console.WriteLine();
    Console.WriteLine("Download concluído com sucesso!");
}
catch (OperationCanceledException)
{
    Console.WriteLine();
    Console.WriteLine("Download cancelado!");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine();
    Console.WriteLine($"Erro durante o download: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine();
    Console.WriteLine($"Erro inesperado: {ex.Message}");
}