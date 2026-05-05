using Study.LabWork2.Feature.Task1.SubTask1;
using Study.LabWork2.Feature.Task1.SubTask2;
using Study.LabWork2.Feature.Task2;
using Study.LabWork2.Abstractions.Feature.Task2.DtoModels;

namespace Study.LabWork2;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Выберите задание");
        Console.WriteLine("1 - Задание 1.1 (Monitor / Mutex / Semaphore)");
        Console.WriteLine("2 - Задание 1.2 (Обработка наборов чисел)");
        Console.WriteLine("3 - Задание 2   (Запросы к серверам)");
        Console.Write("Ваш выбор: ");

        switch (Console.ReadLine())
        {
            case "1": RunTask11(); break;
            case "2": RunTask12(); break;
            case "3": RunTask2(); break;
            default: Console.WriteLine("Неверный выбор."); break;
        }
    }

    private static void RunTask11()
    {
        const int Start = 1;
        const int End = 10_000;
        const int ThreadCount = 4;

        Console.WriteLine($"\n=== Задание 1.1: простые числа от {Start} до {End}, потоков: {ThreadCount} ===\n");

        var services = new (string Name, Study.LabWork2.Abstractions.Feature.Task1.SubTask1.IPrimeCounter Counter)[]
        {
            ("Monitor",   new MonitorService()),
            ("Mutex",     new MutexService()),
            ("Semaphore", new SemaphoreService())
        };

        foreach (var (name, counter) in services)
        {
            Console.WriteLine($"\n--- Версия: {name} ---");
            var result = counter.CountPrimes(Start, End, ThreadCount);
            Console.WriteLine();
            Console.WriteLine(result.ToString());
            Console.WriteLine(new string('-', 50));
        }
    }

    private static void RunTask12()
    {
        Console.WriteLine("\nЗадание 1.2: обработка 15 наборов чисел\n");

        var processor = new NumberSetProcessor();
        processor.Process();
        var result = processor.GetResult();

        Console.WriteLine("\nРезультаты");
        foreach (var r in result.Results)
            Console.WriteLine(r.ToString());

        Console.WriteLine($"\nОбщий итог: {result.TotalSum}");
        Console.WriteLine($"Обработано наборов: {result.ProcessedSetsCount}");
        Console.WriteLine($"Время выполнения: {result.ExecutionTime.TotalMilliseconds:F2} мс");
    }

    private static void RunTask2()
    {
        Console.WriteLine("\nЗадание 2: запросы к серверам\n");

        var servers = new[]
        {
            new ServerConfigDto { Name = "Posts",  Url = "https://jsonplaceholder.typicode.com/posts/1",  Method = "GET" },
            new ServerConfigDto { Name = "Users",  Url = "https://jsonplaceholder.typicode.com/users/1",  Method = "GET" },
            new ServerConfigDto { Name = "Todos",  Url = "https://jsonplaceholder.typicode.com/todos/1",  Method = "GET" }
        };

        Console.WriteLine("Синхронная версия");
        var syncApp = new SynchronousServerRequestApp();
        var syncResult = syncApp.ExecuteRequests<object>(servers);
        Console.WriteLine($"\n[Sync] Успешно: {syncResult.SuccessfulRequests}, Ошибок: {syncResult.FailedRequests}");
        Console.WriteLine($"[Sync] Общее время: {syncResult.TotalExecutionTime.TotalMilliseconds:F2} мс\n");

        Console.WriteLine("Асинхронная версия");
        var asyncApp = new AsynchronousServerRequestApp();
        var asyncResult = asyncApp.ExecuteRequests<object>(servers);
        Console.WriteLine($"\n[Async] Успешно: {asyncResult.SuccessfulRequests}, Ошибок: {asyncResult.FailedRequests}");
        Console.WriteLine($"[Async] Общее время: {asyncResult.TotalExecutionTime.TotalMilliseconds:F2} мс");
    }
}
