using System.Runtime.CompilerServices;

namespace TetrisConsole
{
    public class TetrominoCollection
    {
        private readonly Tetromino[] _tetrominos;

        public TetrominoCollection(int x, int y)
        {
            _tetrominos =
            [
                new(x, y, 0),
                new(x, y, 1),
                new(x, y, 2),
                new(x, y, 3),
                new(x, y, 4),
                new(x, y, 5),
                new(x, y, 6)
            ];

            this[0].Shape = "..X."
                          + "..X."
                          + "..X."
                          + "..X.";

            this[1].Shape = "..X."
                          + ".XX."
                          + "..X."
                          + "....";

            this[2].Shape = "...."
                          + ".XX."
                          + ".XX."
                          + "....";

            this[3].Shape = "..X."
                          + ".XX."
                          + ".X.."
                          + "....";

            this[4].Shape = ".X.."
                          + ".XX."
                          + "..X."
                          + "....";

            this[5].Shape = ".X.."
                          + ".X.."
                          + ".XX."
                          + "....";

            this[6].Shape = "..X."
                          + "..X."
                          + ".XX."
                          + "....";
        }

        public Tetromino this[int index] => _tetrominos[index];
    }
}
