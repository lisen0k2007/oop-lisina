using System;
using System.Drawing;
using System.Windows.Forms;
using Battleship.Model;

namespace Battleship.App;

public partial class MainForm
{
    private readonly int[] _fleetSizes = { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };
    private bool _manualMode;
    private bool _fleetPlaced;
    private int _placeIdx;
    private bool _horizontal = true;
    private int _hoverX = -1, _hoverY = -1;

    private void StartManualPlacement()
    {
        if (_gameRunning)
        {
            MessageBox.Show("Сначала завершите партию или нажмите «Новая партия».");
            return;
        }

        _game = new Game();
        _fleetPlaced = false;
        _manualMode = true;
        _placeIdx = 0;
        _horizontal = true;
        _hoverX = _hoverY = -1;
        _lastResultText = "";
        _won = null;

        _myBox.Invalidate();
        _enemyBox.Invalidate();
        SetStatus($"Ручная расстановка: {ShipName(_fleetSizes[0])}. ЛКМ — поставить, R или ПКМ — повернуть.");
    }

    private static string ShipName(int len) => len switch
    {
        4 => "линкор (4)",
        3 => "крейсер (3)",
        2 => "эсминец (2)",
        _ => "катер (1)"
    };

    private void MyBox_MouseMove(object? sender, MouseEventArgs e)
    {
        if (!_manualMode) return;

        int x = e.X / CellSize;
        int y = e.Y / CellSize;

        if (x != _hoverX || y != _hoverY)
        {
            _hoverX = x;
            _hoverY = y;
            _myBox.Invalidate();
        }
    }

    private void MyBox_MouseClick(object? sender, MouseEventArgs e)
    {
        if (!_manualMode) return;

        if (e.Button == MouseButtons.Right)
        {
            _horizontal = !_horizontal;
            _myBox.Invalidate();
            return;
        }

        if (e.Button != MouseButtons.Left) return;

        int x = e.X / CellSize;
        int y = e.Y / CellSize;
        if (x < 0 || y < 0 || x >= N || y >= N) return;
        if (_placeIdx >= _fleetSizes.Length) return;

        int len = _fleetSizes[_placeIdx];

        if (!_game.Mine.CanPlace(x, y, len, _horizontal))
        {
            SetStatus("Нельзя: выходит за поле или касается другого корабля.");
            return;
        }

        _game.Mine.PlaceShip(x, y, len, _horizontal);
        _placeIdx++;

        if (_placeIdx >= _fleetSizes.Length)
        {
            _manualMode = false;
            _fleetPlaced = true;
            _hoverX = _hoverY = -1;
            SetStatus("Флот расставлен. Нажмите «Создать игру» или «Подключиться».");
        }
        else
        {
            SetStatus($"Поставьте {ShipName(_fleetSizes[_placeIdx])}. R или ПКМ — повернуть.");
        }

        _myBox.Invalidate();
    }

    private void OnFormKeyDown(object? sender, KeyEventArgs e)
    {
        if (_manualMode && e.KeyCode == Keys.R)
        {
            _horizontal = !_horizontal;
            _myBox.Invalidate();
            e.Handled = true;
        }
    }

    private void DrawManualOverlay(Graphics g)
    {
        if (!_manualMode) return;
        if (_placeIdx >= _fleetSizes.Length) return;
        if (_hoverX < 0 || _hoverY < 0 || _hoverX >= N || _hoverY >= N) return;

        int len = _fleetSizes[_placeIdx];
        bool ok = _game.Mine.CanPlace(_hoverX, _hoverY, len, _horizontal);

        using var brush = new SolidBrush(ok
            ? Color.FromArgb(110, 0, 200, 0)
            : Color.FromArgb(110, 220, 0, 0));

        for (int i = 0; i < len; i++)
        {
            int cx = _hoverX + (_horizontal ? i : 0);
            int cy = _hoverY + (_horizontal ? 0 : i);
            if (cx >= N || cy >= N) break;

            g.FillRectangle(brush, cx * CellSize, cy * CellSize, CellSize, CellSize);
            g.DrawRectangle(Pens.Black, cx * CellSize, cy * CellSize, CellSize, CellSize);
        }
    }
}