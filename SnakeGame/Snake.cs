namespace SnakeGame;

public class Snake
{
    private Queue<Position> _body;
    private Direction _currentDirection;

    private Position _head;

    public Snake(Position initialHead)
    {
        _body = new Queue<Position>();
        _head = initialHead;
        
        _body.Enqueue(new Position(_head.X - 2, _head.Y));
        _body.Enqueue(new Position(_head.X - 1, _head.Y));
        _body.Enqueue(_head);
        
        _currentDirection = Direction.Right;
    }

    public Position Head => _head;
    public Position Tail => _body.Peek();
    
    public Direction CurrentDirection 
    { 
        get => _currentDirection; 
        set => _currentDirection = value; 
    }

    public void ChangeDirection(Direction newDirection)
    {
        if ((_currentDirection == Direction.Up && newDirection != Direction.Down) ||
            (_currentDirection == Direction.Down && newDirection != Direction.Up) ||
            (_currentDirection == Direction.Left && newDirection != Direction.Right) ||
            (_currentDirection == Direction.Right && newDirection != Direction.Left))
        {
            _currentDirection = newDirection;
        }
    }

    public void Move(Position newHeadPosition, bool grow = false)
    {
        _head = newHeadPosition;
        _body.Enqueue(_head);
        
        if (!grow)
        {
            _body.Dequeue();
        }
    }

    public bool IsCollidingWithSelf()
    {
        return _body.Count > 1 && _body.Take(_body.Count - 1).Contains(_head);
    }
}