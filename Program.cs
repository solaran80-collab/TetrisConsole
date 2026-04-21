// See https://aka.ms/new-console-template for more information

using TetrisConsole;

var screen = new ScreenBuffer(80, 25);

var field = PlayingField.Instance;
var blockId = Random.Shared.Next() % 7;
var score = 0;

PlayingField.Screen = screen;
PlayingField.Top = 2;
PlayingField.Left = 2;

var startX = PlayingField.Right / 2;
var startY = PlayingField.Top;
var blocks = new TetrominoCollection(startX, startY);

try
{
    var key = ConsoleKey.None;
    var gameOver = false;
    
    ScreenBuffer.Height += 1; // HACK to stop the flickering!
    
    do
    {
        Thread.Sleep(17);
    
        var block = blocks[blockId];

        key = Input.ReadKey();
        block += PlayingField.FitsBlock(block, Input.Movement) ? Input.Movement : Input.None;

        if (!PlayingField.FitsBlock(block, 0, 1, 0) 
            && (!PlayingField.FitsBlock(block, 1, 0, 0) 
                || !PlayingField.FitsBlock(block, -1, 0, 0)))
        {
            score += PlayingField.AddBlock(block);
            score += PlayingField.LineCheck(block);

            blockId = Random.Shared.Next() % 7;
            block.Reset();
        }

        gameOver = !PlayingField.FitsBlock(block, Input.None);

        screen.DrawField(field);
        screen.DrawBlock(block);
        screen.DrawText(PlayingField.Right + 5, PlayingField.Top,$"SCORE: {score}");
        PlayingField.ClearLines();
        screen.Render();
    }

    while (key != ConsoleKey.Escape && !gameOver);
}
finally
{
    Console.CursorVisible = true;
    Console.Write($"Game Over! Your score was: {score}. (Press any key to exit.)");
    Console.ReadKey();
}

