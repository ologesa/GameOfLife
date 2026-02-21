using BenchmarkDotNet.Attributes;
using GameOfLife.Common;

namespace GameOfLife;
[MemoryDiagnoser]
public class BenchmarkBench
{
    IGameOfLife? _naive;
    
    [GlobalSetup]
    public void Setup()
    {
        Limits.Width = 200;
        Limits.Steps = 100;
        _naive = new GameOfLifeImplementations.Naive.Naive();
        Init(_naive);

    }

    
    [Benchmark]
    public void NaiveRun() => Run(_naive);

    private static void Run(IGameOfLife? gol)
    {
        if(gol is null)
            throw new ArgumentNullException("Initialize the gol before running the benchmark");
        
        for (int i = 0; i < Limits.Steps; i++)
            gol.Step();
    }

    private static void Init(IGameOfLife gol)
    {
        var random = new Random(42);
        
        for (int y = 0; y < Limits.Width; y++)
        {
            for (int x = 0; x < Limits.Width; x++)
            {
                gol.Storage.SetAlive(x, y, random.Next(0, 2) == 1);
            }
        }
    }
}