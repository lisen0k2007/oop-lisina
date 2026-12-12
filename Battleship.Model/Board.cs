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

    // Проверяет, все ли корабли потоплены
    public bool AllSunk => _ships.Count > 0 && _ships.All(s => s.IsSunk);

    // ГЛАВНЫЙ МЕТОД: можно ли поставить корабль?
    public bool CanPlace(int x, int y, int length, bool horizontal)
    {
        if (length < 1 || length > 4) return false;

        // 1. Проверка границ поля
        for (int i = 0; i < length; i++)
        {
            int cx = horizontal ? x + i : x;
            int cy = horizontal ? y : y + i;
            if (cx < 0 || cy < 0 || cx >= Size || cy >= Size) return false;
        }

        // 2. Проверка, что не касается других кораблей (включая углы)
        for (int i = 0; i < length; i++)
        {
            int cx = horizontal ? x + i : x;
            int cy = horizontal ? y : y + i;

            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int nx = cx + dx, ny = cy + dy;
                    if (nx < 0 || ny < 0 || nx >= Size || ny >= Size) continue;
                    if (_cells[nx, ny] == Cell.Ship) return false;
                }
            }
        }
        return true;
    }

    // Ставит корабль на поле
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

    // Выстрел по полю
    public ShotResult ReceiveShot(int x, int y)
    {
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

    // Помечает клетки вокруг потопленного корабля как промахи
    private void MarkAroundSunk(Ship ship)
    {
        foreach (var (cx, cy) in ship.Cells())
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int nx = cx + dx, ny = cy + dy;
                    if (nx < 0 || ny < 0 || nx >= Size || ny >= Size) continue;
                    if (_cells[nx, ny] == Cell.Empty) _cells[nx, ny] = Cell.Miss;
                }
            }
        }
    }
}