using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace TetrisConsole;

public sealed class PlayingField
{
    private static readonly char[] _bounds;
    private static readonly PlayingField _instance;
    private static List<int> _lines;

    public static PlayingField Instance => _instance;

    public static int Width => 12 + 2; // 12 + left and right borders
    public static int Height => 18 + 1; // 18 + bottom border

    public static int Top { get; set; } = 3;
    public static int Left { get; set; } = 3;
    public static char[] Bounds => _bounds;

    public static List<int> Lines { get => _lines; private set => _lines = value; }

    static PlayingField()
    {
        _instance = new PlayingField();
        _bounds = new char[Width * Height];
        _lines = [];

        for (var y = 0; y < Height; y++)
            for (var x = 0; x < Width; x++)
            {
                var index = Index(x, y);
                _bounds[index] = IsBorder(x, y) ? (char)9 : (char)0;
            }
    }

    private static bool IsBorder(int x, int y)
    {
        return x == 0 || x == Width - 1 || y == Height - 1;
    }

    private char this[int i]
    {
        get => _bounds[i];
        set => _bounds[i] = value;
    }

    public char this[int x, int y]
    {
        get => this[Index(x, y)];
        private set => this[Index(x, y)] = value;
    }
    
    public static int Bottom => Top + Height - 1;
    public static int Right => Left + Width - 1;
    public static ScreenBuffer? Screen { get; set; }

    public static string Details => $"Field: Left={Left}, Top={Top}, Width={Width}, Height={Height}, Right={Right}, Bottom={Bottom}";

    private static int Index(int  x, int y)
    {
        return Width * y + x;
    }

    public static bool FitsBlock(Tetromino block, int dX, int dY, int dR)
    {
        return FitsBlock(block, new Input.Move(dX, dY, dR));
    }
    
    public static bool FitsBlock(Tetromino block, Input.Move move)
    {
        var newX = block.Left + move.X;
        var newY = block.Top + move.Y;
        var newR = block.Rotation + move.R;
        
        var occupiedY = new int[4];
        var i = 0;
        
        for (var x = 0; x < Tetromino.Width; x++)
        {
            for (var y = 0; y < Tetromino.Height; y++)
            {
                if (block[x, y, newR] == Tetromino.Solid)
                    occupiedY[i++] = y;

                var fX = (newX - Left) + x;
                var fY = (newY - Top) + y;

                if (fX < 0 || fX >= Width) continue;
                if (fY < 0 || fY >= Height) continue;
                if (block[x, y, newR] != Tetromino.Empty && Instance[fX, fY] != 0)
                    return false;
            }
        }

        var minY = occupiedY.Min();
        
        return (minY + newY) >= Top;
    }

    public static int AddBlock(Tetromino block)
    {
        for (var x = 0; x < Tetromino.Width; x++)
            for (var y = 0; y < Tetromino.Height; y++)
            {
                var fX = block.Left - Left + x;
                var fY = block.Top - Top + y;

                if (block[x, y] == Tetromino.Solid)
                    Instance[fX, fY] = (char)(block.Id + 1);
            }

        return 25;
    }

    public static int LineCheck(Tetromino block)
    {
        for (var y = 0; y <= Tetromino.Height; y++)
        {
            var fY = block.Top - Top + y;

            if (fY >= Height - 1) continue;

            var isLine = true;
            for (var fX = 1; fX < Width - 1; fX++)
                isLine &= Instance[fX, fY] != 0;

            if (!isLine) continue;

            for (var fX = 1; fX < Width - 1; fX++)
                Instance[fX, fY] = (char)8;

            Lines.Add(fY);
        }

        return Lines.Count * 100;
    }

    public static void ClearLines()
    {
        if (Lines.Count <= 0) return;

        Screen?.DrawField(Instance);
        Screen?.Render();
        
        Thread.Sleep(400);
        
        foreach (var line in Lines)
            for (var x = 1; x < Width - 1; x++)
            {
                for (var y = line; y > 0; y--)
                    Instance[x, y] = Instance[x, y - 1];
                    
                Instance[x] = (char)0;
            }
        
        Lines.Clear();
        
    }
}