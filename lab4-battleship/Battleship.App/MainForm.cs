using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Battleship.App.Network;
using Battleship.App.Players;
using Battleship.Model;

namespace Battleship.App;

public partial class MainForm : Form
{
    private const int N = Board.Size;
    private const int CellSize = 36;

    private readonly Random _rnd = new();
    private readonly PictureBox _myBox = new();
    private readonly PictureBox _enemyBox = new();
    private readonly Label _statusLabel = new();
    private readonly Button _createBtn = new();
    private readonly Button _connectBtn = new();
    private readonly Button _newGameBtn = new();
    private readonly Button _manualBtn = new();
    private readonly CheckBox _vsBotCheck = new();

    private Game _game = new();
    private Player _me = new LocalPlayer();
    private Player? _enemy;
    private Connection? _conn;

    private bool _networkMode;
    private bool _botMode;
    private bool _gameRunning;
    private bool _awaitingMyShot;
    private int _gameId;
    private bool? _won;
    private string _lastResultText = "";

    public MainForm()
    {
        Text = "Морской бой";
        ClientSize = new Size(820, 500);
        KeyPreview = true;

        BuildUi();
        ResetToIdle();

        KeyDown += OnFormKeyDown;

        FormClosing += (s, e) =>
        {
            _gameId++;
            _gameRunning = false;
            try { _me.CancelShot(); } catch { }
            _conn?.Dispose();
        };
    }

    private void BuildUi()
    {
        _createBtn.Text = "Создать игру";
        _createBtn.Location = new Point(20, 10);
        _createBtn.Size = new Size(110, 28);
        _createBtn.Click += CreateBtn_Click;

        _connectBtn.Text = "Подключиться";
        _connectBtn.Location = new Point(140, 10);
        _connectBtn.Size = new Size(120, 28);
        _connectBtn.Click += ConnectBtn_Click;

        _newGameBtn.Text = "Новая партия";
        _newGameBtn.Location = new Point(270, 10);
        _newGameBtn.Size = new Size(110, 28);
        _newGameBtn.Click += NewGameBtn_Click;

        _manualBtn.Text = "Ручная расстановка";
        _manualBtn.Location = new Point(390, 10);
        _manualBtn.Size = new Size(150, 28);
        _manualBtn.Click += ManualBtn_Click;

        _vsBotCheck.Text = "Против компьютера";
        _vsBotCheck.Location = new Point(560, 12);
        _vsBotCheck.Size = new Size(200, 24);
        _vsBotCheck.CheckedChanged += (s, e) =>
        {
            if (!_gameRunning)
                _connectBtn.Enabled = !_vsBotCheck.Checked;
        };

        _myBox.Location = new Point(20, 60);
        _myBox.Size = new Size(CellSize * N, CellSize * N);
        _myBox.BackColor = Color.White;
        _myBox.Paint += (s, e) =>
        {
            DrawBoard(e.Graphics, _game.Mine, true);
            DrawManualOverlay(e.Graphics);
        };
        _myBox.MouseMove += MyBox_MouseMove;
        _myBox.MouseClick += MyBox_MouseClick;

        _enemyBox.Location = new Point(420, 60);
        _enemyBox.Size = new Size(CellSize * N, CellSize * N);
        _enemyBox.BackColor = Color.White;
        _enemyBox.Paint += (s, e) => DrawBoard(e.Graphics, _game.Enemy, false);
        _enemyBox.MouseClick += EnemyBox_MouseClick;

        _statusLabel.Location = new Point(20, 445);
        _statusLabel.Size = new Size(780, 40);

        var myLabel = new Label
        {
            Text = "Ваше поле",
            Location = new Point(20, 40),
            Size = new Size(200, 20)
        };

        var enemyLabel = new Label
        {
            Text = "Поле соперника",
            Location = new Point(420, 40),
            Size = new Size(200, 20)
        };

        Controls.AddRange(new Control[]
        {
            _createBtn, _connectBtn, _newGameBtn, _manualBtn, _vsBotCheck,
            myLabel, enemyLabel,
            _myBox, _enemyBox, _statusLabel
        });
    }

    private void SetStatus(string text) => _statusLabel.Text = text;
    private void ShowRuleError(string message)
    {
        SetStatus(message);
        MessageBox.Show(this, message, "Нарушение правил",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void ResetToIdle()
    {
        _gameId++;
        _gameRunning = false;
        _awaitingMyShot = false;
        try { _me.CancelShot(); } catch { }

        _conn?.Dispose();
        _conn = null;
        _networkMode = false;
        _botMode = false;
        _enemy = null;
        _won = null;
        _lastResultText = "";

        _game = new Game();
        _me = new LocalPlayer();

        _fleetPlaced = false;
        _manualMode = false;
        _placeIdx = 0;
        _hoverX = _hoverY = -1;
        _horizontal = true;

        _createBtn.Enabled = true;
        _connectBtn.Enabled = !_vsBotCheck.Checked;
        _newGameBtn.Enabled = false;
        _manualBtn.Enabled = true;

        _myBox.Invalidate();
        _enemyBox.Invalidate();
        SetStatus("Создайте игру или подключитесь.");
    }

    private void ManualBtn_Click(object? sender, EventArgs e) => StartManualPlacement();

    private async void CreateBtn_Click(object? sender, EventArgs e)
    {
        if (_gameRunning) return;

        if (_game.State == GameState.Over)
        {
            _game = new Game();
            _fleetPlaced = false;
            _manualMode = false;
        }

        _createBtn.Enabled = false;
        _connectBtn.Enabled = false;
        _manualBtn.Enabled = false;

        try
        {
            _botMode = _vsBotCheck.Checked;
            _networkMode = !_botMode;

            if (!_fleetPlaced)
            {
                _game = new Game();
                _game.Mine.PlaceFleetRandomly(_rnd);
                _fleetPlaced = true;
                _manualMode = false;
            }

            if (_networkMode)
            {
                _conn = new Connection();
                SetStatus("Ожидание подключения на порту 5555...");
                await _conn.StartServerAsync(5555);
                await _conn.SendAsync("HELLO");
                _enemy = new NetworkPlayer(_conn);
                _game.Start(myTurnFirst: true);
            }
            else
            {
                _game.Enemy.PlaceFleetRandomly(_rnd);
                _enemy = new BotPlayer(_game.Mine);
                _game.Start(myTurnFirst: true);
            }

            _me = new LocalPlayer();
            await StartGameLoopAsync();
        }
        catch (Exception ex)
        {
            SetStatus("Ошибка создания игры: " + ex.Message);
            _conn?.Dispose();
            _conn = null;
            _networkMode = false;
            _gameRunning = false;
            _createBtn.Enabled = true;
            _connectBtn.Enabled = !_vsBotCheck.Checked;
            _manualBtn.Enabled = true;
        }
    }

    private async void ConnectBtn_Click(object? sender, EventArgs e)
    {
        if (_gameRunning) return;

        string? host = Prompt.Show("Подключение", "Введите IP сервера:", "127.0.0.1");
        if (string.IsNullOrWhiteSpace(host)) return;

        if (_game.State == GameState.Over)
        {
            _game = new Game();
            _fleetPlaced = false;
            _manualMode = false;
        }

        _createBtn.Enabled = false;
        _connectBtn.Enabled = false;
        _manualBtn.Enabled = false;

        try
        {
            _botMode = false;
            _networkMode = true;

            if (!_fleetPlaced)
            {
                _game = new Game();
                _game.Mine.PlaceFleetRandomly(_rnd);
                _fleetPlaced = true;
                _manualMode = false;
            }

            _conn = new Connection();
            SetStatus("Подключение...");
            await _conn.ConnectAsync(host.Trim(), 5555);

            string hello = await _conn.ReceiveAsync();
            if (hello != "HELLO")
            {
                SetStatus("Неверный протокол: " + hello);
                _conn.Dispose();
                _conn = null;
                _networkMode = false;
                _createBtn.Enabled = true;
                _connectBtn.Enabled = !_vsBotCheck.Checked;
                _manualBtn.Enabled = true;
                return;
            }

            _enemy = new NetworkPlayer(_conn);
            _game.Start(myTurnFirst: false);
            _me = new LocalPlayer();
            await StartGameLoopAsync();
        }
        catch (Exception ex)
        {
            SetStatus("Ошибка подключения: " + ex.Message);
            _conn?.Dispose();
            _conn = null;
            _networkMode = false;
            _gameRunning = false;
            _createBtn.Enabled = true;
            _connectBtn.Enabled = !_vsBotCheck.Checked;
            _manualBtn.Enabled = true;
        }
    }

    private async void NewGameBtn_Click(object? sender, EventArgs e)
    {
        _gameId++;
        _gameRunning = false;
        _awaitingMyShot = false;
        try { _me.CancelShot(); } catch { }

        if (_botMode)
        {
            _game = new Game();
            _game.Mine.PlaceFleetRandomly(_rnd);
            _game.Enemy.PlaceFleetRandomly(_rnd);
            _fleetPlaced = true;
            _manualMode = false;
            _me = new LocalPlayer();
            _enemy = new BotPlayer(_game.Mine);
            _game.Start(myTurnFirst: true);
            _won = null;
            _lastResultText = "";
            await StartGameLoopAsync();
        }
        else
        {
            ResetToIdle();
            SetStatus("Партия завершена. Создайте игру или подключитесь заново (без перезапуска программ).");
        }
    }

    private async Task StartGameLoopAsync()
    {
        _gameId++;
        int currentId = _gameId;

        _gameRunning = true;
        _awaitingMyShot = false;
        _won = null;
        _lastResultText = "";

        _createBtn.Enabled = false;
        _connectBtn.Enabled = false;
        _manualBtn.Enabled = false;
        _newGameBtn.Enabled = true;

        _myBox.Invalidate();
        _enemyBox.Invalidate();
        UpdateStatus();

        try
        {
            await GameLoopAsync(currentId);
        }
        catch (TaskCanceledException) { }
        catch (OperationCanceledException) { }
        catch (IOException)
        {
            if (currentId == _gameId) SetStatus("Соединение разорвано.");
        }
        catch (RuleException ex)
        {
            if (currentId == _gameId) SetStatus("Нарушение правил: " + ex.Message);
        }
        catch (Exception ex)
        {
            if (currentId == _gameId) SetStatus("Ошибка: " + ex.Message);
        }
        finally
        {
            if (currentId == _gameId)
            {
                _gameRunning = false;
                _awaitingMyShot = false;

                if (_networkMode)
                {
                    _createBtn.Enabled = false;
                    _connectBtn.Enabled = false;
                    _manualBtn.Enabled = false;
                    _newGameBtn.Enabled = true;
                }
                else
                {
                    _createBtn.Enabled = true;
                    _connectBtn.Enabled = !_vsBotCheck.Checked;
                    _manualBtn.Enabled = true;
                    _newGameBtn.Enabled = true;
                }

                _myBox.Invalidate();
                _enemyBox.Invalidate();
            }
        }
    }

    private async Task GameLoopAsync(int gameId)
    {
        while (gameId == _gameId && _gameRunning && _game.State != GameState.Over)
        {
            if (_game.State == GameState.Placing) break;

            if (_game.State == GameState.MyTurn)
                await DoMyTurnAsync(gameId);
            else if (_game.State == GameState.EnemyTurn)
                await DoEnemyTurnAsync(gameId);

            UpdateStatus();
            _myBox.Invalidate();
            _enemyBox.Invalidate();
        }
    }

    private async Task DoMyTurnAsync(int gameId)
    {
        _awaitingMyShot = true;
        UpdateStatus();

        var (x, y) = await _me.MakeShotAsync();
        if (gameId != _gameId) return;
        _awaitingMyShot = false;

        ShotResult result;
        bool gameOver = false;

        try
        {
            if (_networkMode)
            {
                await _conn!.SendAsync($"SHOT {x} {y}");
                string resp = await _conn.ReceiveAsync();
                if (gameId != _gameId) return;

                var parts = resp.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2 || parts[0] != "RESULT")
                    throw new RuleException("Неожиданный ответ: " + resp);

                result = Enum.Parse<ShotResult>(parts[1]);
                if (parts.Length >= 3 && parts[2] == "GAMEOVER")
                    gameOver = true;

                _game.Enemy.ApplyShotResult(x, y, result);
            }
            else
            {
                result = _game.Enemy.ReceiveShot(x, y);
                if (_game.Enemy.AllSunk) gameOver = true;
            }

            _lastResultText = ShotResultText(result);
            _game.RegisterMyShot(result, gameOver);
            if (gameOver) _won = true;

            _enemyBox.Invalidate();
        }
        catch (RuleException ex)
        {
            ShowRuleError(ex.Message);
            // ход не меняется — цикл снова попросит выстрел
        }
    }
    private async Task DoEnemyTurnAsync(int gameId)
    {
        UpdateStatus();

        if (!_networkMode)
            await Task.Delay(250);

        var (x, y) = await _enemy!.MakeShotAsync();
        if (gameId != _gameId) return;

        ShotResult result;
        try
        {
            result = _game.ReceiveEnemyShot(x, y);
        }
        catch (RuleException ex)
        {
            ShowRuleError("Ход соперника отклонён: " + ex.Message);
            if (_networkMode)
                await _conn!.SendAsync("ERROR " + ex.Message);
            return;
        }
        _lastResultText = ShotResultText(result);

        bool gameOver = _game.State == GameState.Over;

        if (_networkMode)
        {
            string msg = $"RESULT {result}" + (gameOver ? " GAMEOVER" : "");
            await _conn!.SendAsync(msg);
        }
        else
        {
            _enemy.OnShotResult(result, x, y);
        }

        _myBox.Invalidate();

        if (gameOver) _won = false;
    }

    private void EnemyBox_MouseClick(object? sender, MouseEventArgs e)
    {
        if (_me is not LocalPlayer local) return;

        int x = e.X / CellSize;
        int y = e.Y / CellSize;
        if (x < 0 || y < 0 || x >= N || y >= N) return;

        try
        {
            _game.ValidateMyTurn();
            _game.Enemy.ValidateShot(x, y);

            if (!_awaitingMyShot)
                throw new RuleException("Сейчас не ваш ход");
        }
        catch (RuleException ex)
        {
            ShowRuleError(ex.Message);
            return;
        }

        _awaitingMyShot = false;
        local.SubmitShot(x, y);
    }

    private void DrawBoard(Graphics g, Board board, bool showShips)
    {
        for (int x = 0; x < N; x++)
            for (int y = 0; y < N; y++)
            {
                var cell = board[x, y];
                Brush? brush = cell switch
                {
                    Cell.Ship when showShips => Brushes.Gray,
                    Cell.Miss => Brushes.LightBlue,
                    Cell.Hit => Brushes.Red,
                    _ => null
                };

                if (brush != null)
                    g.FillRectangle(brush, x * CellSize, y * CellSize, CellSize, CellSize);

                g.DrawRectangle(Pens.Black, x * CellSize, y * CellSize, CellSize, CellSize);
            }
    }

    private void UpdateStatus()
    {
        string stateText = _game.State switch
        {
            GameState.Placing => "Расстановка",
            GameState.MyTurn => "Ваш ход",
            GameState.EnemyTurn => "Ход соперника",
            GameState.Over => _won == true ? "ПОБЕДА!" : _won == false ? "ПОРАЖЕНИЕ" : "Игра окончена",
            _ => ""
        };

        string result = string.IsNullOrEmpty(_lastResultText) ? "" : " " + _lastResultText;
        SetStatus(stateText + result);
    }

    private static string ShotResultText(ShotResult r) => r switch
    {
        ShotResult.Miss => "Мимо",
        ShotResult.Hit => "Ранил",
        ShotResult.Sunk => "Убил",
        _ => ""
    };
}