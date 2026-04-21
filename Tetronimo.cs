using System.Diagnostics;

namespace TetrisConsole
{
    public class Tetromino
    { 
        private int _rotation;
        
        public const int Width  = 4;
        public const int Height = 4;
        public const char Empty = '.';
        public const char Solid = 'X';
        
        public Tetromino(int left, int top, int id)
        {
            Id = id;
            Top = top;
            Left = left;
            PrevLeft = Left;
            PrevTop = Top;
            Shape = string.Empty;  
        }

        public int Id { get; }
        public int Left { get; private set; }
        public int Top { get; private set; }
        
        public int Right => Left + Width - 1;
        public int Bottom => Top + Height - 1;

        public int PrevTop { get; set; }
        public int PrevLeft { get; set; }
        public string Shape { get; set; }
        
        public int Rotation
        { 
            get => _rotation;
            private set
            {
                _rotation = value;
                _rotation = (_rotation == 360) ? 0 : _rotation;
            }
        }

        private char this[int i] => Shape[i];

        public char this[int x, int y]
        {
            get
            {
                var i = Index(x, y, Rotation);
                return this[i];
            }
        }

        public char this[int x, int y, int r]
        {
            get
            {
                var i = Index(x, y, r);
                return this[i];
            }
        }

        public char Glyph => (char)(Id + 65);

        public string Details => $"Block: Id={Id}, Left={Left}, Top={Top}, Rotation={Rotation}";

        public void Reset()
        {
            Left = PlayingField.Right / 2;
            Top = PlayingField.Top;
            Rotation = 0;
        }

        private static int Index(int x, int y, int r)
        {
            return r switch
            {
                0 => Width * y + x,
                90 => 12 + y - (x * Width),
                180 => 15 - (y * Width) - x,
                270 => 3 - y + (x * Width),
                _ => 0
            };
        }

        public static Tetromino operator +(Tetromino t, Input.Move m)
        {
            t.Top += m.Y;
            t.Left += m.X;
            t.Rotation += m.R;

            return t;
        }
    }
}
