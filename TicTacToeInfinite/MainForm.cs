using System;
using System.Drawing;
using System.Windows.Forms;

namespace TicTacToeInfinite
{
    public partial class MainForm : Form
    {
        private GameEngine _game;
        private AIEngine _ai;
        private GameMode _currentMode = GameMode.PlayerVsComputer;

        private const int CellSize = 30;
        private Point _cameraOffset = new Point(0, 0);

        private PictureBox _gameBoard;
        private Panel _menuPanel;

        public MainForm()
        {
            Text = "Хрестики-нулики (Нескінченне поле)";
            Size = new Size(800, 600);
            StartPosition = FormStartPosition.CenterScreen;

            SetupUI();
            StartNewGame();
        }

        private void SetupUI()
        {
            _menuPanel = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.LightGray };

            Button btnPvE = new Button { Text = "Гра з ПК", Location = new Point(10, 10), Width = 100 };
            btnPvE.Click += (s, e) => { _currentMode = GameMode.PlayerVsComputer; StartNewGame(); };

            Button btnPvP = new Button { Text = "Гравець vs Гравець", Location = new Point(120, 10), Width = 130 };
            btnPvP.Click += (s, e) => { _currentMode = GameMode.PlayerVsPlayer; StartNewGame(); };

            _menuPanel.Controls.Add(btnPvE);
            _menuPanel.Controls.Add(btnPvP);
            Controls.Add(_menuPanel);

            _gameBoard = new PictureBox { Dock = DockStyle.Fill, BackColor = Color.White };
            _gameBoard.Paint += GameBoard_Paint;
            _gameBoard.MouseClick += GameBoard_MouseClick;
            Controls.Add(_gameBoard);
            _gameBoard.BringToFront();
        }

        private void StartNewGame()
        {
            _game = new GameEngine();
            _ai = new AIEngine(_game);

            // Вирівнюємо зміщення кратно розміру клітинки (CellSize), щоб сітка починалася ідеально рівно
            int offsetX = (ClientSize.Width / 2) / CellSize * CellSize;
            int offsetY = (ClientSize.Height / 2) / CellSize * CellSize;
            _cameraOffset = new Point(offsetX, offsetY);

            _gameBoard.Invalidate();
        }

        private void GameBoard_MouseClick(object sender, MouseEventArgs e)
        {
            if (_game.IsGameOver) return;

            int gridX = (e.X - _cameraOffset.X) / CellSize;
            int gridY = (e.Y - _cameraOffset.Y) / CellSize;
            if (e.X - _cameraOffset.X < 0) gridX--;
            if (e.Y - _cameraOffset.Y < 0) gridY--;

            Point clickedCell = new Point(gridX, gridY);

            if (_game.MakeMove(clickedCell))
            {
                _gameBoard.Invalidate();
                CheckGameOver();

                if (!_game.IsGameOver && _currentMode == GameMode.PlayerVsComputer && _game.CurrentPlayer == Player.O)
                {
                    Point aiMove = _ai.GetBestMove();
                    _game.MakeMove(aiMove);
                    _gameBoard.Invalidate();
                    CheckGameOver();
                }
            }
        }

        private void CheckGameOver()
        {
            if (_game.IsGameOver)
            {
                Player winner = _game.CurrentPlayer == Player.X ? Player.O : Player.X;
                MessageBox.Show($"Гра завершена! Переміг гравець: {winner}", "Результат");
            }
        }

        private void GameBoard_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen gridPen = new Pen(Color.LightGray);
            Pen xPen = new Pen(Color.Blue, 2);
            Pen oPen = new Pen(Color.Red, 2);

            for (int i = _cameraOffset.X % CellSize; i < _gameBoard.Width; i += CellSize)
                g.DrawLine(gridPen, i, 0, i, _gameBoard.Height);
            for (int i = _cameraOffset.Y % CellSize; i < _gameBoard.Height; i += CellSize)
                g.DrawLine(gridPen, 0, i, _gameBoard.Width, i);

            foreach (var kvp in _game.Board)
            {
                int screenX = kvp.Key.X * CellSize + _cameraOffset.X;
                int screenY = kvp.Key.Y * CellSize + _cameraOffset.Y;

                if (kvp.Value == Player.X)
                {
                    g.DrawLine(xPen, screenX + 5, screenY + 5, screenX + CellSize - 5, screenY + CellSize - 5);
                    g.DrawLine(xPen, screenX + CellSize - 5, screenY + 5, screenX + 5, screenY + CellSize - 5);
                }
                else
                {
                    g.DrawEllipse(oPen, screenX + 5, screenY + 5, CellSize - 10, CellSize - 10);
                }
            }
        }
    }
}