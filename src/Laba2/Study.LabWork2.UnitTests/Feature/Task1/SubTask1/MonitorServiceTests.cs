using Study.LabWork2.Feature.Task1.SubTask1;

namespace Study.LabWork2.UnitTests.Feature.Task1.SubTask1;

[TestFixture]
public sealed class MonitorServiceTests
{
    private MonitorService _service;

    [SetUp]
    public void SetUp()
    {
        _service = new MonitorService();
    }

    [Test]
    public void GetVersionName_ReturnsCorrectName()
    {
        var result = _service.GetVersionName();

        Assert.That(result, Is.EqualTo("Monitor (lock)"));
    }

    [Test]
    public void CountPrimes_Range1To10000_Returns1229()
    {
        var result = _service.CountPrimes(1, 10000, 4);

        Assert.That(result.PrimeCount, Is.EqualTo(1229));
    }

    [Test]
    public void CountPrimes_Range1To10_Returns4()
    {
        var result = _service.CountPrimes(1, 10, 2);

        Assert.That(result.PrimeCount, Is.EqualTo(4));
    }

    [Test]
    public void CountPrimes_ReturnsCorrectSynchronizationType()
    {
        var result = _service.CountPrimes(1, 100, 2);

        Assert.That(result.SynchronizationType, Is.EqualTo("Monitor (lock)"));
    }

    [Test]
    public void CountPrimes_ReturnsCorrectThreadCount()
    {
        const int threadCount = 3;

        var result = _service.CountPrimes(1, 100, threadCount);

        Assert.That(result.ThreadCount, Is.EqualTo(threadCount));
    }

    [Test]
    public void CountPrimes_ExecutionTimeIsPositive()
    {
        var result = _service.CountPrimes(1, 1000, 2);

        Assert.That(result.ExecutionTime.TotalMilliseconds, Is.GreaterThan(0));
    }

    [Test]
    public void CountPrimes_FoundPrimesCountMatchesPrimeCount()
    {
        var result = _service.CountPrimes(1, 100, 2);

        Assert.That(result.FoundPrimes.Count, Is.EqualTo(result.PrimeCount));
    }

    [Test]
    public void CountPrimes_SingleThread_Returns1229()
    {
        var result = _service.CountPrimes(1, 10000, 1);

        Assert.That(result.PrimeCount, Is.EqualTo(1229));
    }

    [Test]
    public void CountPrimes_IsValid_ReturnsTrueForCorrectExpected()
    {
        var result = _service.CountPrimes(1, 10000, 4);

        Assert.That(result.IsValid(1229), Is.True);
    }

    [Test]
    public void CountPrimes_IsValid_ReturnsFalseForWrongExpected()
    {
        var result = _service.CountPrimes(1, 10000, 4);

        Assert.That(result.IsValid(999), Is.False);
    }
}
