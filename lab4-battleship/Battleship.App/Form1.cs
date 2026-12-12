using System;
using System.Drawing;
using System.Windows.Forms;
using Battleship.Model; // Подключаем нашу модель

namespace Battleship.App
{
    public partial class Form1 : Form
    {
        private Game _game;
        private int[] _fleetToPlace = { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };
        private int _currentShipIndex = 0;
        private bool _isHorizontal = true;
        private int _mouseX = -1;
        private int _mouseY = -1;

        public Form1()
        {
            InitializeComponent();
            _game = new Game();
        }

        // Кнопка "Расставить флот"
        private void button1_Click(object sender, EventArgs e)
        {
            _game = new Game();
            _currentShipIndex = 0;
            _isHorizontal = true;
            _fleetToPlace = new int[] { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };

            boardPictureBox.Invalidate(); // Перерисовать поле
            MessageBox.Show("Расстановка начата. Кликайте по полю. R или правая кнопка мыши - поворот.");
        }

        // Метод для рисования поля, кораблей и подсветки
        private void boardPictureBox_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int cellSize = boardPictureBox.Width / 10;

            // 1. Рисуем сетку
            for (int i = 0; i <= 10; i++)
            {
                g.DrawLine(Pens.Black, i * cellSize, 0, i * cellSize, boardPictureBox.Height);
                g.DrawLine(Pens.Black, 0, i * cellSize, boardPictureBox.Width, i * cellSize);
            }

            // 2. Рисуем уже поставленные корабли
            for (int x = 0; x < 10; x++)
            {
                for (int y = 0; y < 10; y++)
                {
                    var cell = _game.Mine[x, y];
                    if (cell == Cell.Ship)
                        g.FillRectangle(Brushes.Gray, x * cellSize, y * cellSize, cellSize, cellSize);
                }
            }

            // 3. Рисуем подсветку (зеленую/красную)
            if (_currentShipIndex < _fleetToPlace.Length && _mouseX >= 0 && _mouseY >= 0)
            {
                int length = _fleetToPlace[_currentShipIndex];
                bool canPlace = _game.Mine.CanPlace(_mouseX, _mouseY, length, _isHorizontal);

                Brush highlightBrush = canPlace ? Brushes.LightGreen : Brushes.IndianRed;

                for (int i = 0; i < length; i++)
                {
                    int cx = _isHorizontal ? _mouseX + i : _mouseX;
                    int cy = _isHorizontal ? _mouseY : _mouseY + i;

                    if (cx < 10 && cy < 10)
                    {
                        g.FillRectangle(highlightBrush, cx * cellSize, cy * cellSize, cellSize, cellSize);
                        g.DrawRectangle(Pens.Black, cx * cellSize, cy * cellSize, cellSize, cellSize);
                    }
                }
            }
        }

        // Отслеживаем движение мыши
        private void boardPictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            int cellSize = boardPictureBox.Width / 10;
            _mouseX = e.X / cellSize;
            _mouseY = e.Y / cellSize;

            boardPictureBox.Invalidate(); // Заставляем поле перерисоваться
        }

        // Клик мышкой по полю
        private void boardPictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (_currentShipIndex >= _fleetToPlace.Length) return; // Если все расставлены

            int cellSize = boardPictureBox.Width / 10;
            int x = e.X / cellSize;
            int y = e.Y / cellSize;
            int length = _fleetToPlace[_currentShipIndex];

            // Правая кнопка - поворот
            if (e.Button == MouseButtons.Right)
            {
                _isHorizontal = !_isHorizontal;
                boardPictureBox.Invalidate();
                return;
            }

            // Левая кнопка - поставить корабль
            if (e.Button == MouseButtons.Left)
            {
                try
                {
                    _game.Mine.PlaceShip(x, y, length, _isHorizontal);
                    _currentShipIndex++; // Берем следующий корабль
                    boardPictureBox.Invalidate();
                }
                catch (RuleException ex)
                {
                    MessageBox.Show(ex.Message); // Если нельзя - показываем текст ошибки
                }
            }
        }

        // Нажатие клавиши R
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.R)
            {
                _isHorizontal = !_isHorizontal;
                boardPictureBox.Invalidate();
            }
        }
    }
}