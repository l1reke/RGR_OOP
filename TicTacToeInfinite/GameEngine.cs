using System.Collections.Generic;
using System.Drawing;

namespace TicTacToeInfinite
{
    public class GameEngine
    {
        // Словник дозволяє мати "нескінченне" поле. Зберігаємо лише зайняті клітинки.
        public Dictionary<Point, Player> Board { get; private set; }
        public Player CurrentPlayer { get; private set; }
        public bool IsGameOver { get; private set; }

        public GameEngine()
        {
            Board = new Dictionary<Point, Player>();
            CurrentPlayer = Player.X; // Першими завжди ходять хрестики
            IsGameOver = false;
        }

        public bool MakeMove(Point cell)
        {
            if (IsGameOver || Board.ContainsKey(cell))
                return false;

            Board[cell] = CurrentPlayer;

            if (CheckWin(cell, CurrentPlayer))
            {
                IsGameOver = true;
                return true;
            }

            // Зміна гравця
            CurrentPlayer = CurrentPlayer == Player.X ? Player.O : Player.X;
            return true;
        }

        // Перевірка 5 в ряд навколо останнього ходу
        private bool CheckWin(Point lastMove, Player player)
        {
            int[][] directions = new int[][]
            {
                new int[] { 1, 0 },  // Горизонталь
                new int[] { 0, 1 },  // Вертикаль
                new int[] { 1, 1 },  // Головна діагональ
                new int[] { 1, -1 }  // Побічна діагональ
            };

            foreach (var dir in directions)
            {
                int count = 1;

                // Перевірка в один бік
                count += CountInDirection(lastMove, dir[0], dir[1], player);
                // Перевірка в протилежний бік
                count += CountInDirection(lastMove, -dir[0], -dir[1], player);

                if (count >= 5) return true;
            }
            return false;
        }

        private int CountInDirection(Point start, int dx, int dy, Player player)
        {
            int count = 0;
            Point current = new Point(start.X + dx, start.Y + dy);

            while (Board.ContainsKey(current) && Board[current] == player)
            {
                count++;
                current = new Point(current.X + dx, current.Y + dy);
            }
            return count;
        }
    }
}