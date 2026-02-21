using GameOfLife.Common;

namespace GameOfLife.GameOfLifeImplementations.Naive;

public class NaiveStorage: IGameOfLifeStorage
{
    public bool[,] Current { get; } = new bool[Const.Width, Const.Width];
    public bool[,] Next { get;  } = new bool[Const.Width, Const.Width];   

    public bool IsAlive(int x, int y) => Current[x, y];
    public void SetAlive(int x, int y, bool alive) => Current[x, y] = alive;
}