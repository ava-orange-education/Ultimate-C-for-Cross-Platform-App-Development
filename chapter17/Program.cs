using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

var summary = BenchmarkRunner.Run<FibonacciBenchmark>();

Console.WriteLine("\nPressione qualquer tecla para fechar...");
Console.ReadKey();

[MemoryDiagnoser]
[RankColumn]
public class FibonacciBenchmark
{
    private Dictionary<int, long> _memo = new();

    [Params(10, 20, 30, 35)]
    public int N { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _memo.Clear();
    }

    [Benchmark(Baseline = true)]
    public long FibonacciTraditional()
    {
        return CalculateFibonacciTraditional(N);
    }

    [Benchmark]
    public long FibonacciMemoization()
    {
        _memo.Clear();
        return CalculateFibonacciMemoization(N);
    }

    private long CalculateFibonacciTraditional(int n)
    {
        if (n <= 1)
            return n;

        return CalculateFibonacciTraditional(n - 1) + CalculateFibonacciTraditional(n - 2);
    }

    private long CalculateFibonacciMemoization(int n)
    {
        if (n <= 1)
            return n;

        if (_memo.ContainsKey(n))
            return _memo[n];

        long result = CalculateFibonacciMemoization(n - 1) + CalculateFibonacciMemoization(n - 2);
        _memo[n] = result;

        return result;
    }
}