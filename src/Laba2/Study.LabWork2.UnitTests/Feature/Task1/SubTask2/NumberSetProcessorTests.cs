using Study.LabWork2.Feature.Task1.SubTask2;

namespace Study.LabWork2.UnitTests.Feature.Task1.SubTask2;

[TestFixture]
public sealed class NumberSetProcessorTests
{
    private NumberSetProcessor _processor;

    [SetUp]
    public void SetUp()
    {
        _processor = new NumberSetProcessor();
    }

    [Test]
    public void Process_Then_GetResult_Returns15Sets()
    {
        _processor.Process();
        var result = _processor.GetResult();

        Assert.That(result.ProcessedSetsCount, Is.EqualTo(15));
    }

    [Test]
    public void Process_Then_GetResult_ResultsContain15Entries()
    {
        _processor.Process();
        var result = _processor.GetResult();

        Assert.That(result.Results.Count, Is.EqualTo(15));
    }

    [Test]
    public void Process_Then_GetResult_TotalSumEqualsSum_OfAllSets()
    {
        _processor.Process();
        var result = _processor.GetResult();

        var expectedTotal = result.Results.Sum(r => r.Sum);
        Assert.That(result.TotalSum, Is.EqualTo(expectedTotal));
    }

    [Test]
    public void Process_Then_GetResult_AllSetNumbersAreUnique()
    {
        _processor.Process();
        var result = _processor.GetResult();

        var setNumbers = result.Results.Select(r => r.SetNumber).ToList();
        Assert.That(setNumbers.Distinct().Count(), Is.EqualTo(setNumbers.Count));
    }

    [Test]
    public void Process_Then_GetResult_SetNumbersRangeFrom1To15()
    {
        _processor.Process();
        var result = _processor.GetResult();

        var setNumbers = result.Results.Select(r => r.SetNumber).OrderBy(n => n).ToList();
        Assert.That(setNumbers.First(), Is.EqualTo(1));
        Assert.That(setNumbers.Last(), Is.EqualTo(15));
    }

    [Test]
    public void Process_Then_GetResult_AllSumsArePositive()
    {
        _processor.Process();
        var result = _processor.GetResult();

        Assert.That(result.Results.All(r => r.Sum > 0), Is.True);
    }

    [Test]
    public void Process_Then_GetResult_ExecutionTimeIsPositive()
    {
        _processor.Process();
        var result = _processor.GetResult();

        Assert.That(result.ExecutionTime.TotalMilliseconds, Is.GreaterThan(0));
    }

    [Test]
    public void Process_Then_GetResult_AllThreadIdsArePositive()
    {
        _processor.Process();
        var result = _processor.GetResult();

        Assert.That(result.Results.All(r => r.ThreadId > 0), Is.True);
    }

    [Test]
    public void Process_Then_GetResult_ResultsOrderedBySetNumber()
    {
        _processor.Process();
        var result = _processor.GetResult();

        var setNumbers = result.Results.Select(r => r.SetNumber).ToList();
        Assert.That(setNumbers, Is.Ordered.Ascending);
    }

    [Test]
    public void Process_CalledTwice_ResultsAreConsistent()
    {
        _processor.Process();
        var first = _processor.GetResult().TotalSum;

        _processor.Process();
        var second = _processor.GetResult().TotalSum;

        Assert.That(first, Is.EqualTo(second));
    }
}
