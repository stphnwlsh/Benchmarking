namespace Benchmarking;

using System;
using BenchmarkDotNet.Attributes;

[RankColumn]
[MemoryDiagnoser]
[MarkdownExporterAttribute.Default]
[Orderer(BenchmarkDotNet.Order.SummaryOrderPolicy.FastestToSlowest)]
public class IteratingArrays
{
    private const int N = 10000;

    private string[] benchmarkArray;

    [GlobalSetup]
    public void Setup()
    {
        this.benchmarkArray = new string[N];

        for (var i = 0; i < N; i++)
        {
            this.benchmarkArray[i] = $"i";
        }
    }

    [Benchmark]
    public void ForLoop()
    {
        for (var i = 0; i < N; i++)
        {
            _ = this.benchmarkArray[i];
        }
    }

    [Benchmark]
    public void ForEachLoop()
    {
        foreach (var item in this.benchmarkArray)
        {
            _ = item;
        }
    }

    [Benchmark]
    public void ArrayForEach()
    {
        Array.ForEach(this.benchmarkArray, item => _ = item);
    }

    [Benchmark]
    public void GetEnumerator()
    {
        var enumerator = this.benchmarkArray.GetEnumerator();

        while (enumerator.MoveNext())
        {
            _ = enumerator.Current;
        }
    }

    [Benchmark]
    public void SpanFor()
    {
        var span = this.benchmarkArray.AsSpan();

        for (var i = 0; i < N; i++)
        {
            _ = span[i];
        }
    }

    [Benchmark]
    public void SpanForEach()
    {
        var span = this.benchmarkArray.AsSpan();

        foreach (var item in span)
        {
            _ = item;
        }
    }
}
