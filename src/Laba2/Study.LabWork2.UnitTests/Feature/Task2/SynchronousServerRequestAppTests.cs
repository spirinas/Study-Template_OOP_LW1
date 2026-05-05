using Study.LabWork2.Abstractions.Feature.Task2;
using Study.LabWork2.Abstractions.Feature.Task2.DtoModels;
using System.Diagnostics;

namespace Study.LabWork2.Feature.Task2;

/// <summary>
/// Синхронная версия приложения (без использования async/await)
/// </summary>
public sealed class SynchronousServerRequestApp : IServerRequestApp
{
    private readonly HttpClient _httpClient;

    public SynchronousServerRequestApp() : this(new HttpClient()) { }

    public SynchronousServerRequestApp(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public ExecutionResultDto<TResponse> ExecuteRequests<TResponse>(ServerConfigDto[] servers)
    {
        var responses = new List<TResponse>();
        int successCount = 0;
        int failCount = 0;
        var stopwatch = Stopwatch.StartNew();

        foreach (var server in servers)
        {
            if (!server.IsValid())
            {
                Console.WriteLine($"[Sync] Некорректная конфигурация сервера: {server.Name}");
                failCount++;
                continue;
            }

            try
            {
                using var request = new HttpRequestMessage(new HttpMethod(server.Method), server.Url);

                foreach (var header in server.Headers)
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);

                if (server.Body is not null && server.Method != "GET")
                {
                    var json = System.Text.Json.JsonSerializer.Serialize(server.Body);
                    request.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                }

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(server.TimeoutSeconds));
                var response = _httpClient.Send(request, cts.Token);

                response.EnsureSuccessStatusCode();

                var raw = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                Console.WriteLine($"[Sync] Ответ от {server.Name}:");
                Console.WriteLine(raw);

                var data = System.Text.Json.JsonSerializer.Deserialize<TResponse>(raw);
                responses.Add(data!);
                successCount++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Sync] Ошибка при запросе к {server.Name}: {ex.Message}");
                failCount++;
            }
        }

        stopwatch.Stop();

        return new ExecutionResultDto<TResponse>
        {
            Responses = responses,
            TotalExecutionTime = stopwatch.Elapsed,
            SuccessfulRequests = successCount,
            FailedRequests = failCount,
            Version = GetVersion()
        };
    }

    public string GetVersion() => "Synchronous";
}
