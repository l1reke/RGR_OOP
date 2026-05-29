using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace TicTacToeInfinite
{
    public class AIEngine
    {
        private GameEngine _game;

        public AIEngine(GameEngine game)
        {
            _game = game;
        }

        public Point GetBestMove()
        {
            if (_game.Board.Count == 0)
                return new Point(0, 0); // Перший хід у центр

            // Знаходимо всі вільні клітинки, які знаходяться поруч із зайнятими
            HashSet<Point> candidates = GetCandidates();

            Point bestMove = candidates.First();
            int bestScore = int.MinValue;

            foreach (var cell in candidates)
            {
                int score = EvaluateCell(cell);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = cell;
                }
            }
            return bestMove;
        }

        private HashSet<Point> GetCandidates()
        {
            HashSet<Point> candidates = new HashSet<Point>();
            int[] offsets = { -1, 0, 1 };

            foreach (var cell in _game.Board.Keys)
            {
                foreach (int dx in offsets)
                {
                    foreach (int dy in offsets)
                    {
                        if (dx == 0 && dy == 0) continue;
                        Point neighbor = new Point(cell.X + dx, cell.Y + dy);
                        if (!_game.Board.ContainsKey(neighbor))
                        {
                            candidates.Add(neighbor);
                        }
                    }
                }
            }
            return candidates;
        }

        private int EvaluateCell(Point cell)
        {
            int attackScore = CalculateLineScore(cell, Player.O);
            int defenseScore = CalculateLineScore(cell, Player.X);

            // Захист трохи пріоритетніший, щоб не дати людині виграти
            return attackScore + (defenseScore * 2);
        }

        private int CalculateLineScore(Point cell, Player targetPlayer)
        {
            int totalScore = 0;
            int[][] directions = new int[][] { new int[] { 1, 0 }, new int[] { 0, 1 }, new int[] { 1, 1 }, new int[] { 1, -1 } };

            foreach (var dir in directions)
            {
                int piecesInLine = 1;
                piecesInLine += CountPieces(cell, dir[0], dir[1], targetPlayer);
                piecesInLine += CountPieces(cell, -dir[0], -dir[1], targetPlayer);

                if (piecesInLine >= 5) totalScore += 100000; // Перемога або блокування перемоги
                else if (piecesInLine == 4) totalScore += 10000;
                else if (piecesInLine == 3) totalScore += 1000;
                else if (piecesInLine == 2) totalScore += 10;
            }
            return totalScore;
        }

        private int CountPieces(Point start, int dx, int dy, Player player)
        {
            int count = 0;
            Point current = new Point(start.X + dx, start.Y + dy);
            while (_game.Board.ContainsKey(current) && _game.Board[current] == player)
            {
                count++;
                current = new Point(current.X + dx, current.Y + dy);
            }
            return count;
        }
    }
}