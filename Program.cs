// See https://aka.ms/new-console-template for more information

using BenchmarkDotNet.Running;
using GameOfLife;
using GameOfLife.Common;
using GameOfLife.GameOfLifeImplementations.Naive;

//Limits.Width = 50;
//Limits.Steps = 100;
//ConsoleRun(new Naive());

BenchmarkRunner.Run<BenchmarkBench>();

return;

void ConsoleRun(IGameOfLife gol)
{
    var random = new Random(42);

    for (int y = 1; y < Limits.Width - 1; y++)
    for (int x = 1; x < Limits.Width - 1; x++)
        gol.Storage.SetAlive(x, y, random.Next(0, 2) == 1);

    Console.Clear();
    int step = 0;
    while (step < Limits.Steps )
    {
        Console.SetCursorPosition(0, 0);
        for (int y = 0; y < Limits.Width; y++)
        {
            for (int x = 0; x < Limits.Width; x++)
            {
                Console.Write(gol.Storage.IsAlive(x, y) ? "██ " : "   ");
            }

            Console.WriteLine();
        }

        Console.WriteLine($"Step: {step++}");
        Thread.Sleep(10);
        gol.Step();
    }
}