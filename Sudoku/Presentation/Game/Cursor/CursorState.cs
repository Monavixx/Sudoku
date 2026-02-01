namespace Sudoku.Presentation.Game.Cursor;

public class CursorState (uint width, uint height)
{
    public event Action<uint, uint>? OnMove;

    public uint X
    {
        get;
        set
        {
            uint oldX = X;
            field = (value + width) % width;
            OnMove?.Invoke(oldX, Y);
        }
    }

    public uint Y
    {
        get;
        set
        {
            uint oldY = Y;
            field = (value + height) % height; 
            OnMove?.Invoke(X, oldY);
        }
    }

    public void Move(CursorMovementDirection direction)
    {
        switch (direction)
        {
            case CursorMovementDirection.Left:
                X--;
                break;
            case CursorMovementDirection.Right:
                X++;
                break;
            case CursorMovementDirection.Up:
                Y--;
                break;
            case CursorMovementDirection.Down:
                Y++;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
        }
    }
}