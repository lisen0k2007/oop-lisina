namespace Battleship.Model;

public class Ship
{
    public int Length { get; }
    public bool Horizontal { get; }
    public int X { get; }
    public int Y { get; }
    public int Hits { get; private set; }
    public bool IsSunk => Hits >= Length;

    public Ship(int x, int y, int length, bool horizontal)
    {
        if (length < 1 || length > 4)
            throw new RuleException("Длина корабля должна быть от 1 до 4");

        X = x;
        Y = y;
        Length = length;
        Horizontal = horizontal;
    }

    // Возвращает список всех клеток, которые занимает корабль
    public IEnumerable<(int x, int y)> Cells()
    {
        for (int i = 0; i < Length; i++)
        {
            yield return Horizontal ? (X + i, Y) : (X, Y + i);
        }
    }

    // Проверяет, находится ли эта клетка в корабле
    public bool Contains(int x, int y)
    {
        foreach (var c in Cells())
        {
            if (c.x == x && c.y == y) return true;
        }
        return false;
    }

    // Регистрирует попадание в корабль
    public bool RegisterHit(int x, int y)
    {
        if (!Contains(x, y)) return false;
        Hits++;
        return true;
    }
}