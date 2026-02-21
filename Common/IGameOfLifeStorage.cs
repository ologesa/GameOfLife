namespace GameOfLife.Common;

public interface IGameOfLifeStorage
{
    int Width => Const.Width;
    bool IsAlive(int x, int y);
    void SetAlive(int x, int y, bool alive);
}