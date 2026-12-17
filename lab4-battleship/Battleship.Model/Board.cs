using System;
using System.Collections.Generic;
using System.Linq;

namespace Battleship.Model;

public class Board
{
    public const int Size = 10;
    private readonly Cell[,] _cells = new Cell[Size, Size];
    private readonly List<Ship> _ships = new();

    public IReadOnlyList<Ship> Ships => _ships;
    public Cell this[int x, int y] => _cells[x, y];
    public bool AllSunk => _ships.Count > 0 && _ships.All(s => s.IsSunk);
    public int RemainingShips => _ships.Count(s => !s.IsSunk);

    public bool CanPlace(int x, int y, int length, bool horizontal)
    {
        if (length < 1 || length > 4) return false;

        for (int i = 0; i < length; i++)
        {
            int cx = horizontal ? x + i : x;
            int cy = horizontal ? y : y + i;
            if (cx < 0 || cy < 0 || cx >= Size || cy >= Size) return false;
        }

        for (int i = 0; i < length; i++)
        {
            int cx = horizontal ? x + i : x;
            int cy = horizontal ? y : y + i;
            for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
            {
                int nx = cx + dx, ny = cy + dy;
                if (nx < 0 || ny < 0 || nx >= Size || ny >= Size) continue;
                if (_cells[nx, ny] == Cell.Ship) return false;
            }
        }
        return true;
    }

    public Ship PlaceShip(int x, int y, int length, bool horizontal)
    {
        if (!CanPlace(x, y, length, horizontal))
            throw new RuleException("Корабль нельзя поставить в эту позицию");

        var ship = new Ship(x, y, length, horizontal);
        foreach (var (cx, cy) in ship.Cells())
            _cells[cx, cy] = Cell.Ship;
        _ships.Add(ship);
        return ship;
    }

    private static readonly int[] Fleet = { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };

    public void ValidateShot(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Size || y >= Size)
            throw new RuleException("Выстрел за границей поля");

        if (_cells[x, y] == Cell.Miss || _cells[x, y] == Cell.Hit)
            throw new RuleException("В эту клетку уже стреляли");
    }

    public void PlaceFleetRandomly(Random rng)
    {
        _ships.Clear();
        Array.Clear(_cells, 0, _cells.Length);

        foreach (int length in Fleet)
        {
            bool placed = false;
            int guard = 0;
            while (!placed && guard++ < 10_000)
            {
                bool h = rng.Next(2) == 0;
                int x = rng.Next(Size);
                int y = rng.Next(Size);
                if (CanPlace(x, y, length, h))
                {
                    PlaceShip(x, y, length, h);
                    placed = true;
                }
            }
            if (!placed) throw new RuleException("Не удалось расставить флот");
        }
    }

    public ShotResult ReceiveShot(int x, int y)
    {
        ValidateShot(x, y);
        if (x < 0 || y < 0 || x >= Size || y >= Size)
            throw new RuleException("Выстрел за границей поля");
        if (_cells[x, y] == Cell.Miss || _cells[x, y] == Cell.Hit)
            throw new RuleException("В эту клетку уже стреляли");

        var ship = _ships.FirstOrDefault(s => s.Contains(x, y));
        if (ship == null)
        {
            _cells[x, y] = Cell.Miss;
            return ShotResult.Miss;
        }

        ship.RegisterHit(x, y);
        _cells[x, y] = Cell.Hit;

        if (ship.IsSunk)
        {
            MarkAroundSunk(ship);
            return ShotResult.Sunk;
        }
        return ShotResult.Hit;
    }

    private void MarkAroundSunk(Ship ship)
    {
        foreach (var (cx, cy) in ship.Cells())
        {
            for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
            {
                int nx = cx + dx, ny = cy + dy;
                if (nx < 0 || ny < 0 || nx >= Size || ny >= Size) continue;
                if (_cells[nx, ny] == Cell.Empty) _cells[nx, ny] = Cell.Miss;
            }
        }
    }

    // Применяет результат выстрела к полю БЕЗ кораблей (сетевое поле соперника)
    public void ApplyShotResult(int x, int y, ShotResult result)
    {
        ValidateShot(x, y);
        if (x < 0 || y < 0 || x >= Size || y >= Size)
            throw new RuleException("Выстрел за границей поля");

        if (_cells[x, y] == Cell.Miss || _cells[x, y] == Cell.Hit)
            throw new RuleException("В эту клетку уже стреляли");

        if (result == ShotResult.Miss)
        {
            _cells[x, y] = Cell.Miss;
            return;
        }

        _cells[x, y] = Cell.Hit;

        if (result == ShotResult.Sunk)
            MarkAroundHitComponent(x, y);
    }

    // Помечает клетки вокруг потопленного по уже отмеченным Hit-клеткам
    private void MarkAroundHitComponent(int x, int y)
    {
        var visited = new HashSet<(int, int)>();
        var queue = new Queue<(int, int)>();
        queue.Enqueue((x, y));
        visited.Add((x, y));

        while (queue.Count > 0)
        {
            var (cx, cy) = queue.Dequeue();

            for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
            {
                int nx = cx + dx, ny = cy + dy;
                if (nx < 0 || ny < 0 || nx >= Size || ny >= Size) continue;

                if (_cells[nx, ny] == Cell.Empty)
                {
                    _cells[nx, ny] = Cell.Miss;
                }
                else if (_cells[nx, ny] == Cell.Hit &&
                         !visited.Contains((nx, ny)) &&
                         (dx == 0 || dy == 0))
                {
                    visited.Add((nx, ny));
                    queue.Enqueue((nx, ny));
                }
            }
        }
    }
}
