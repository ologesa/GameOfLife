using GameOfLife.Common;

namespace GameOfLife.GameOfLifeImplementations.Naive;

public class NaiveStorage: IGameOfLifeStorage
{
    public byte[,] Current { get; set; } = new byte[Limits.Width, Limits.Width];
    public byte[,] Next { get; set; } = new byte[Limits.Width, Limits.Width];   

    public bool IsAlive(int x, int y) => Current[x, y] == 1;
    public void SetAlive(int x, int y, bool alive) => Current[x, y] = alive ? (byte)1 : (byte)0;
}