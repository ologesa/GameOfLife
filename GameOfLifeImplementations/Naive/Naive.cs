using GameOfLife.Common;

namespace GameOfLife.GameOfLifeImplementations.Naive;

public sealed class Naive: IGameOfLife
{
    readonly NaiveStorage _storage= new();
    public void Step()
    {
        for (int y = 1; y < Limits.Width - 1; y++)
        {
            for (int x = 1; x < Limits.Width - 1; x++)
            {
                var neighbors =  _storage.Current[y - 1, x - 1] + _storage.Current[y, x - 1] + _storage.Current[y + 1, x - 1] +
                                 _storage.Current[y - 1, x] + _storage.Current[y + 1, x] +
                                 _storage.Current[y - 1, x + 1] + _storage.Current[y, x + 1] + _storage.Current[y + 1, x + 1];
                
                _storage.Next[y, x] = (neighbors == 3) || (neighbors == 2 && _storage.Current[y, x]  == 1) ? (byte)1 : (byte)0;
                
            }
        }
        
        (_storage.Current, _storage.Next) = (_storage.Next, _storage.Current);
    }

    public IGameOfLifeStorage Storage => _storage;
}