namespace GameOfLife.Common;

public interface IGameOfLife
{
    public void Step() ;
    public IGameOfLifeStorage Storage { get; }
}