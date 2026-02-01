namespace Sudoku.Domain;

public class SudokuSolver
{
    private record CellState(
        Stack<byte> Available,
        uint X,
        uint Y);
    public static bool ExactlyOneSolution(SudokuBoard inBoard)
    {
        SudokuBoard board = (SudokuBoard)inBoard.Clone();
        
        int solutions = 0;
        var nullCoords = board.NullCoords.ToArray();
        CellState?[] states = new CellState[nullCoords.Length];
        uint nullX, nullY;
        int curCoord = 0;
        while (curCoord < nullCoords.Length && curCoord >= 0)
        {
            (nullX, nullY) = nullCoords[curCoord];
            if (states[curCoord] is { } state)
            {
                if (state.Available.Count == 0)
                {
                    MoveBack();
                    continue;
                }
                board[nullX,nullY] = new Cell(state.Available.Pop());
            }
            else
            {
                Stack<byte> available =
                    new(board.GetAvailableValues(nullX, nullY));
                if (available.Count == 0)
                {
                    MoveBack();
                    continue;
                }
                board[nullX, nullY] = new Cell(available.Pop());
                states[curCoord] = new CellState(available, nullX, nullY);
            }

            if (curCoord == nullCoords.Length - 1)
            {
                solutions++;
                if (solutions > 1) return false;
                MoveBack();
                continue;
            }
            curCoord++;
        }

        return solutions is 0 or 1;

        void MoveBack()
        {
            board[nullX, nullY] = null;
            states[curCoord] = null;
            curCoord--;
        }
    }
}