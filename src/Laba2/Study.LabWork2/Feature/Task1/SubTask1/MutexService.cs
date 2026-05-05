using Study.LabWork2.Abstractions.Feature.Task1.SubTask1;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask1.DtoModels;
using System.Diagnostics;

namespace Study.LabWork2.Feature.Task1.SubTask1;

/// <summary>
/// Версия 2. Использует Mutex для синхронизации
/// </summary>
public sealed class MutexService : IPrimeCounter
{
    private static readonly Mutex _mutex = new();

    public PrimeCountResultDto CountPrimes(int start, int end, int threadCount)
    {
        int primeCount = 0;
        var foundPrimes = new List<int>();
        var stopwatch = Stopwatch.StartNew();

        int range = (end - start + 1) / threadCount;
        var threads = new Thread[threadCount];

        for (int i = 0; i < threadCount; i++)
        {
            int threadIndex = i;
            int rangeStart = start + threadIndex * range;
            int rangeEnd = (threadIndex == threadCount - 1) ? end : rangeStart + range - 1;

            threads[i] = new Thread(() =>
            {
                for (int number = rangeStart; number <= rangeEnd; number++)
                {
                    Console.WriteLine($"[Mutex] Поток {Thread.CurrentThread.ManagedThreadId} проверяет число {number}");

                    if (IsPrime(number))
                    {
                        _mutex.WaitOne();
                        try
                        {
                            primeCount++;
                            foundPrimes.Add(number);
                            Console.WriteLine($"[Mutex] Поток {Thread.CurrentThread.ManagedThreadId} нашёл простое: {number} (всего: {primeCount})");
                        }
                        finally
                        {
                            _mutex.ReleaseMutex();
                        }
                    }
                }
            });
        }

        foreach (var thread in threads) thread.Start();
        foreach (var thread in threads) thread.Join();

        stopwatch.Stop();

        return new PrimeCountResultDto
        {
            PrimeCount = primeCount,
            ExecutionTime = stopwatch.Elapsed,
            ThreadCount = threadCount,
            SynchronizationType = GetVersionName(),
            FoundPrimes = foundPrimes
        };
    }

    public string GetVersionName() => "Mutex";

    private static bool IsPrime(int number)
    {
        if (number < 2) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;
        for (int i = 3; i * i <= number; i += 2)
            if (number % i == 0) return false;
        return true;
    }
}
