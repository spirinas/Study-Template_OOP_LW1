using Study.LabWork2.Abstractions.Feature.Task2;
using Study.LabWork2.Abstractions.Feature.Task2.DtoModels;
using System.Diagnostics;

namespace Study.LabWork2.Feature.Task2;

/// <summary>
/// Асинхронная версия приложения (с использованием async/await)
/// </summary>
public sealed class AsynchronousServerRequestApp : IServerRequestApp
{
    private readonly HttpClient _httpClient;

    public AsynchronousServerRequestApp() : this(new HttpClient()) { }

    public AsynchronousServerRequestApp(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public ExecutionResultDto<TResponse> ExecuteRequests<TResponse>(ServerConfigDto[] servers)
    {
        return ExecuteRequestsAsync<TResponse>(servers).GetAwaiter().GetResult();
    }

    public string GetVersion() => "Asynchronous";

    /// <summary>
    /// Асинхронное выполнение запросов
    /// </summary>
    private async Task<ExecutionResultDto<TResponse>> ExecuteRequestsAsync<TResponse>(ServerConfigDto[] servers)
    {
        var stopwatch = Stopwatch.StartNew();

        var tasks = servers.Select(server => FetchFromServerAsync<TResponse>(server)).ToArray();
        var results = await Task.WhenAll(tasks);

        stopwatch.Stop();

        var responses = results.Where(r => r.data is not null).Select(r => r.data!).ToList();

        return new ExecutionResultDto<TResponse>
        {
            Responses = responses,
            TotalExecutionTime = stopwatch.Elapsed,
            SuccessfulRequests = results.Count(r => r.success),
            FailedRequests = results.Count(r => !r.success),
            Version = GetVersion()
        };
    }

    private async Task<(TResponse? data, bool success)> FetchFromServerAsync<TResponse>(ServerConfigDto server)
    {
        if (!server.IsValid())
        {
            Console.WriteLine($"[Async] Некорректная конфигурация сервера: {server.Name}");
            return (default, false);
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
            var response = await _httpClient.SendAsync(request, cts.Token);

            response.EnsureSuccessStatusCode();

            var raw = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"[Async] Ответ от {server.Name}:");
            Console.WriteLine(raw);

            var data = System.Text.Json.JsonSerializer.Deserialize<TResponse>(raw);
            return (data, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Async] Ошибка при запросе к {server.Name}: {ex.Message}");
            return (default, false);
        }
    }
}
