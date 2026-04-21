namespace TetrisConsole
{
    public static class Input
    {
        public readonly struct Move(int x, int y, int r)
        {
            public readonly int X = x;
            public readonly int Y = y;
            public readonly int R = r;
        }

        private static Move _movement;
        public static ConsoleKey Key { get; private set; }

        public static ConsoleKey ReadKey()
        {
            Console.CursorVisible = false;
            
            Key = ConsoleKey.None;
            
            if (KeyAvailable)
                Key = Console.ReadKey(true).Key;
            
            return Key;
        }
        
        public static bool KeyAvailable => Console.KeyAvailable;

        public static Move None => new(0, 0, 0);

        public static Move Movement
        {
            get
            {
                _movement = Key switch
                {
                    ConsoleKey.UpArrow or ConsoleKey.W => new Move(0, -1, 0),
                    ConsoleKey.DownArrow or ConsoleKey.S => new Move(0, +1, 0),
                    ConsoleKey.LeftArrow or ConsoleKey.A => new Move(-1, 0, 0),
                    ConsoleKey.RightArrow or ConsoleKey.D => new Move(1, 0, 0),
                    ConsoleKey.R or ConsoleKey.NumPad0 => new Move(0, 0, 90),
                    _ => new Move(0, 0, 0)
                };

                return _movement;
            }
        }

        static Input()
        {
            _movement = new Move(0, 0, 0);
        }
    }
}
