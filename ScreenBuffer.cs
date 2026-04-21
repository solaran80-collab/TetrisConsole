using System.Text;

namespace TetrisConsole;

public class ScreenBuffer
{
    private const string Symbols = " ABCDEFG=#";
    private const char Empty = ' ';
    private char _clear = Empty;

    //private readonly char[] _buffer;
    private readonly StringBuilder _frame;
    private Tetromino? _block;

    private static int Width {get => Console.WindowWidth; set => Console.WindowWidth = value; }
    public static int Height {get=> Console.WindowHeight; set => Console.WindowHeight = value; }

    public ScreenBuffer(int width, int height)
    {
        Width = width;
        Height = height;

        Console.CursorVisible = false;
        Console.SetWindowPosition(0,0);

        try { Console.SetBufferSize(Width, Height); }
        catch (Exception e)
        {
            // ignored
        }

        _frame = new StringBuilder(Width * Height);
        ClearFrame();
    }

    private static int Index(int x, int y)
    {
        return Width * y + x;
    }

    private char this[int x, int y]
    {
        get => _frame[Index(x, y)];
        set => _frame[Index(x, y)] = value;
    }

    public void DrawField(PlayingField field)
    {
        // ClearFrame(0, 0, Width, PlayingField.Top);
        
        for (var x = 0; x < PlayingField.Width; x++)
            for (var y = 0; y < PlayingField.Height; y++)
            {
                var offsetX = PlayingField.Left + x;
                var offsetY = PlayingField.Top + y;

                if (offsetX >= 0 && offsetY >= 0)
                    this[offsetX, offsetY] = Symbols[field[x, y]];
            }
    }

    public void DrawBlock(Tetromino block)
    {
        _block = block;

        for (var x = 0; x < Tetromino.Width; x++)
        for (var y = 0; y < Tetromino.Height; y++)
            if (block[x, y] == Tetromino.Solid)
            {
                var offsetX = block.Left + x;
                var offsetY = block.Top + y;

                if (offsetX >= 0 && offsetY >= 0)
                    this[offsetX, offsetY] = block.Glyph;
            }
    }

    private void DrawCoordinates()
    {
        var x = PlayingField.Right + 5;
        var y = PlayingField.Bottom;

        var bd = _block?.Details ?? string.Empty;

        DrawText(x, --y, PlayingField.Details);
        DrawText(x, ++y, bd);
    }

    private void ClearLine(int x, int y, int width, char c)
    {
        Console.CursorVisible = false;

        for (; x < width; x++)
            this[x, y] = c;
    }

    public void ClearFrame()
    {
        ClearFrame(0, 0, Width, Height, ' ');
    }

    public void ClearFrame(char c)
    {
        _clear = c;
        
        ClearFrame(0, 0, Width, Height, c);
    }

    private void ClearFrame(int x, int y, int width, int height, char c)
    {
        _frame.Clear();
        _clear = c;
        _frame.Append(c, width * height);
    }

    public void DrawText(int x, int y, string text)
    {
        if (x + text.Length > Width) return;
        
        // ClearLine(x, y, text.Length, _clear);

        for (var c = 0; c < text.Length; c++)
            this[x + c, y] = text[c];
    }

    private void DrawBorder(int width, int height, char c)
    {
        for (var x = 0; x < width; x++)
        for (var y = 0; y < height; y++)
            if (x==0||y==1||x==width-1||y==height-1)
                this[x, y] = c;
    }

    public void DrawBorder(char c)
    {
        DrawBorder(Width, Height, c);
    }
    
    public void Render()
    {
        Console.CursorVisible = false;
        Console.SetCursorPosition(0, 0);
        //ShiftDown();        
        Console.Write(_frame.ToString());
    }

    private void ShiftDown()
    {
        for(var x = 0; x < Width; x++)
        for (var y = 0; y < Height; y++)
            this[x, y] = this[x, y];
    }

    // private void WriteToBuffer()
    // {
    //     for (var x = 0; x < Width; x++)
    //     for (var y = 0; y < Height; y++)
    //         SetBuffer(x, y, this[x, y]);
    // }

    // private bool FrameChanged
    // {
    //     get
    //     {
    //         var isSame = true;
    //         for (var x = 0; x < Width; x++)
    //         for (var y = 0; y < Height; y++)
    //             isSame &= this[x, y] == Buffer(x, y);
    //
    //         return !isSame;
    //     }
    // }
}