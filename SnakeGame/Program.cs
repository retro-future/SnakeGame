namespace SnakeGame
{
    class Program
    {
        
        public static void Main(string[] args)
        {
            Console.CursorVisible = false;
            
            var board = new Board(Console.WindowWidth, Console.WindowHeight);
            var startPos = new Position(Console.WindowWidth / 2, Console.WindowHeight / 2);
            var snake = new Snake(startPos);
            var game = new Game(snake, board);
            
            game.Play();

        }
    }
}