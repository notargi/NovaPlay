using System.Net.NetworkInformation;

namespace NovaPlay.Services;

/// <summary>
/// Verifica rapidamente se esiste una connessione Internet reale prima di ricerche, anteprime o download.
/// </summary>
public static class NetworkService
{
    private static readonly HttpClient ProbeClient = new()
    {
        Timeout = TimeSpan.FromSeconds(3.5)
    };

    private static readonly string[] ProbeUrls =
    {
        "https://www.google.com/generate_204",
        "https://www.youtube.com/generate_204",
        "https://api.github.com"
    };

    public static async Task<bool> HasInternetConnectionAsync(CancellationToken ct = default)
    {
        try
        {
            if (!NetworkInterface.GetIsNetworkAvailable())
                return false;
        }
        catch
        {
        }

        foreach (string url in ProbeUrls)
        {
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Head, url);
                req.Headers.UserAgent.ParseAdd($"NovaPlay/{AppConfig.AppVersion}");
                using var resp = await ProbeClient.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
                if ((int)resp.StatusCode >= 200 && (int)resp.StatusCode < 500)
                    return true;
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch
            {
            }
        }

        return false;
    }
}
