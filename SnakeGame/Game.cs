namespace SnakeGame;

public class Game
{
    private Snake _snake;
    private Position _apple;
    private Random _random;
    private Board _board;
    private int _delay = 100;


    public Game(Snake snake,  Board board)
    {
        _snake = snake;
        _random = new Random();
        _board = board;
        
        GenerateApple();
        
        Console.SetCursorPosition(_apple.X, _apple.Y);
        Console.Write("@");
        
    }

    private void GenerateApple()
    {
        _apple = new Position(_random.Next(0, _board.MapWidth), _random.Next(0, _board.MapHeight));
    }
    

    public void Play()
    {
        while (true)
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.UpArrow) _snake.ChangeDirection(Direction.Up);
                if (key == ConsoleKey.DownArrow) _snake.ChangeDirection(Direction.Down);
                if (key == ConsoleKey.LeftArrow) _snake.ChangeDirection(Direction.Left);
                if (key == ConsoleKey.RightArrow) _snake.ChangeDirection(Direction.Right);
            }
            
            var nextPos = GetNextPosition(_snake.Head, _snake.CurrentDirection);
            nextPos = _board.WrapPosition(nextPos);
            
            bool isAppleEaten = (nextPos.X == _apple.X && nextPos.Y == _apple.Y);
            
            if (isAppleEaten)
            {
                GenerateApple();
                Console.SetCursorPosition(_apple.X, _apple.Y);
                Console.Write("@");
                
                if (_delay > 30) _delay -= 5; 
            }
            else
            {
                var tail = _snake.Tail; 
                Console.SetCursorPosition(tail.X, tail.Y);
                Console.Write(" ");
            }
            
            Console.SetCursorPosition(_snake.Head.X, _snake.Head.Y);
            Console.Write("O");
            
            _snake.Move(nextPos, isAppleEaten);
            
            if (_snake.IsCollidingWithSelf())
            {
                break;
            }
            
            Console.SetCursorPosition(_snake.Head.X, _snake.Head.Y);
            Console.Write("*");

            Thread.Sleep(_delay);
        }
        
        Console.Clear();
        Console.SetCursorPosition(_board.MapWidth / 2 - 5, _board.MapHeight / 2);
        Console.Write("GAME OVER");
        Console.ReadLine();
    }

    private Position GetNextPosition(Position head, Direction dir)
    {
        switch (dir)
        {
            case Direction.Up:
                return new Position(head.X, head.Y - 1);
            case Direction.Down:
                return new Position(head.X, head.Y + 1);
            case Direction.Left:
                return new Position(head.X - 1, head.Y);
            case Direction.Right:
                return new Position(head.X + 1, head.Y);
            default:
                return head;
        }
    }
}