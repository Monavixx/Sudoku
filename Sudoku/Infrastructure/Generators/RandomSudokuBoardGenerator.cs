using Sudoku.Domain;

namespace Sudoku.Infrastructure.Generators;

public class RandomSudokuBoardGenerator(Random? random) : ISudokuBoardGenerator
{
    public Random Random { get; set; } = random ?? Random.Shared;

    private record CellState(
        Stack<byte> Available,
        uint X,
        uint Y);
    public SudokuBoard GenerateSolved()
    {
        SudokuBoard board = new();
        CellState?[,] states = new CellState[board.SideLength,board.SideLength];
        uint x=0, y=0;
        while(x < board.SideLength && y < board.SideLength)
        {
            if (states[x, y] is { } state)
            {
                if (state.Available.Count == 0)
                {
                    MoveBack();
                    continue;
                }
                board[x,y] = new Cell(state.Available.Pop());
            }
            else
            {
                Stack<byte> available =
                    new(board.GetAvailableValues(x, y).OrderBy(_ => Random.Next()));
                if (available.Count == 0)
                {
                    MoveBack();
                    continue;
                }
                board[x, y] = new Cell(available.Pop());
                states[x, y] = new CellState(available, x, y);
            }

            if (y == board.SideLength - 1)
            {
                y = 0;
                x++;
            }
            else y++;
        }
        
        return board;
        
        void MoveBack()
        {
            board[x, y] = null;
            states[x, y] = null;
            if (y == 0)
            {
                y = (uint)states.GetLength(1) - 1;
                x--;
            }
            else y--;
        }
    }


    public SudokuBoard Generate()
    {
        var board = GenerateSolved();

        Stack<(uint, uint)> coords = new(Enumerable.Range(0, (int)board.SideLength)
            .SelectMany(i =>
                Enumerable.Range(0, (int)board.SideLength)
                    .Select(j => ((uint)i, (uint)j)))
            .OrderBy(_ => Random.Next())
            .ToArray());
        
        while (coords.Count > 0)
        {
            var (randX, randY) = coords.Pop();
            var lastErased = board[randX, randY]!;
            board[randX, randY] = null;
        
            if (!SudokuSolver.ExactlyOneSolution(board))
            {
                board[randX, randY] = lastErased;
                break;
            }
        }
        return board;
    }
}