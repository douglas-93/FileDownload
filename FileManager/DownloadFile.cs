namespace FileManager;

public class DownloadFile : IDisposable
{
    private readonly HttpClient _http;
    private const int BufferSize = 8192;

    public DownloadFile()
    {
        _http = new HttpClient();
    }

    public async Task DownloadAsync(string url, string outputPath,
        IProgress<(long BytesDownloaded, long? TotalBytes, double? ProgressPercentage)>? progress = null,
        CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(url))
            throw new ArgumentNullException(nameof(url));
        if (string.IsNullOrEmpty(outputPath))
            throw new ArgumentNullException(nameof(outputPath));

        try
        {
            var response = await _http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            
            long? totalBytes = response.Content.Headers.ContentLength;
            long bytesDownloaded = 0;
            
            using var responseStream = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
            using var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize, true);
            // var memoryStream = new MemoryStream(); // Salvando em memória
            
            byte[] buffer = new byte[BufferSize];
            int bytesRead;

            while ((bytesRead = await responseStream.ReadAsync(buffer, ct).ConfigureAwait(false)) > 0)
            {
                // await memoryStream.WriteAsync(buffer.AsMemory(0, bytesRead), ct).ConfigureAwait(false);
                await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), ct).ConfigureAwait(false);
                bytesDownloaded += bytesRead;
                
                double? progressPercentage = totalBytes.HasValue ? (double)bytesDownloaded / totalBytes.Value * 100 : null;
                progress?.Report((bytesDownloaded, totalBytes, progressPercentage));
            }
            // Usado se salvando na memória
            // memoryStream.Seek(0, SeekOrigin.Begin);
            // return memoryStream;
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException("Falha ao baixar o arquivo.", ex);
        }
        catch (OperationCanceledException)
        {
            throw; // Propaga o cancelamento para o chamador
        }
    }

    public void Dispose()
    {
        _http?.Dispose();
    }
}