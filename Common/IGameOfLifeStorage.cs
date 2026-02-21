namespace GameOfLife.Common;

public interface IGameOfLifeStorage
{
    bool IsAlive(int x, int y);
    void SetAlive(int x, int y, bool alive);
}