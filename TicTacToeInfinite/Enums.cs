using System.Drawing;

namespace TicTacToeInfinite
{
    public enum Player
    {
        None = 0,
        X = 1, // Хрестики (Людина)
        O = 2  // Нулики (Комп'ютер або Гравець 2)
    }

    public enum GameMode
    {
        PlayerVsPlayer,
        PlayerVsComputer
    }
}