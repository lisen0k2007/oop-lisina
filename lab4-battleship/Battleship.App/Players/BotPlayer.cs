using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Battleship.Model;

namespace Battleship.App.Players;

public class BotPlayer : Player
{
    private readonly Board _targetBoard;
    private readonly Random _rnd = new();
    private readonly List<(int x, int y)> _shipHits = new();
    private readonly Queue<(int x, int y)> _targets = new();

    public BotPlayer(Board targetBoard) => _targetBoard = targetBoard;

    public override string Name => "Компьютер";

    public override Task<(int x, int y)> MakeShotAsync()
    {
        if (_targets.Count == 0 && _shipHits.Count > 0)
            RebuildTargets();

        while (_targets.Count > 0)
        {
            var target = _targets.Dequeue();
            var cell = _targetBoard[target.x, target.y];
            if (cell == Cell.Empty || cell == Cell.Ship)
                return Task.FromResult(target);
        }

        while (true)
        {
            int x = _rnd.Next(Board.Size);
            int y = _rnd.Next(Board.Size);
            var cell = _targetBoard[x, y];
            if (cell == Cell.Empty || cell == Cell.Ship)
                return Task.FromResult((x, y));
        }
    }

    public override void OnShotResult(ShotResult result, int x, int y)
    {
        if (result == ShotResult.Miss)
            return;

        if (result == ShotResult.Hit)
        {
            _shipHits.Add((x, y));
            RebuildTargets();
            return;
        }

        if (result == ShotResult.Sunk)
        {
            _shipHits.Clear();
            _targets.Clear();
        }
    }

    private void RebuildTargets()
    {
        _targets.Clear();
        if (_shipHits.Count == 0) return;

        if (_shipHits.Count == 1)
        {
            var (hx, hy) = _shipHits[0];
            EnqueueIfEmpty(hx + 1, hy);
            EnqueueIfEmpty(hx - 1, hy);
            EnqueueIfEmpty(hx, hy + 1);
            EnqueueIfEmpty(hx, hy - 1);
            return;
        }

        bool horizontal = _shipHits[0].y == _shipHits[1].y;

        if (horizontal)
        {
            int y = _shipHits[0].y;
            int minX = _shipHits.Min(p => p.x);
            int maxX = _shipHits.Max(p => p.x);

            for (int x = minX - 1; x <= maxX + 1; x++)
                EnqueueIfEmpty(x, y);
        }
        else
        {
            int x = _shipHits[0].x;
            int minY = _shipHits.Min(p => p.y);
            int maxY = _shipHits.Max(p => p.y);

            for (int y = minY - 1; y <= maxY + 1; y++)
                EnqueueIfEmpty(x, y);
        }
    }

    private void EnqueueIfEmpty(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Board.Size || y >= Board.Size) return;

        var cell = _targetBoard[x, y];
        if (cell == Cell.Empty || cell == Cell.Ship)
            _targets.Enqueue((x, y));
    }
}