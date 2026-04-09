namespace SnakeGame;

public class Board
{
    public int MapWidth { get; private set; }
    public int MapHeight { get; private set; }

    public Board(int width, int height)
    {
        MapWidth = width;
        MapHeight = height;
    }
    
    public Position WrapPosition(Position pos)
    {
        int x = ((pos.X % MapWidth) + MapWidth) % MapWidth;
        int y = ((pos.Y % MapHeight) + MapHeight) % MapHeight;
        return new Position(x, y);
    }
}