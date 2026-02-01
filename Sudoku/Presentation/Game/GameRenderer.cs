using System.Runtime.CompilerServices;
using Sudoku.Domain;
using Sudoku.Presentation.Game.Cursor;

namespace Sudoku.Presentation.Game;

public class GameRenderer : IDisposable
{
    private bool _fullRenderRequired = true;
    private readonly HashSet<(uint x, uint y)> _cellsToRender = new();
    
    private readonly Domain.Sudoku _sudoku;
    private readonly CursorState _cursorState;

    public GameRenderer(Domain.Sudoku sudoku, CursorState cursorState)
    {
        _sudoku = sudoku;
        _cursorState = cursorState;
        _cursorState.OnMove += HandleCursorStateOnMove;
        _sudoku.CurrentState!.SudokuBoard.OnBoardChanged += HandleSudokuBoardOnBoardChanged;
        _sudoku.CurrentState!.SudokuBoard.OnWin += HandleWin;
    }

    private void HandleWin()
    {
        _fullRenderRequired = true;
    }

    private void HandleSudokuBoardOnBoardChanged(IReadOnlyCollection<(uint x, uint y)> changes)
    {
        foreach (var (x,y) in changes)
        {
            _cellsToRender.Add((x, y));
        }
    }

    private void HandleCursorStateOnMove(uint x, uint y)
    {
        _cellsToRender.Add((x, y));
        _cellsToRender.Add((_cursorState.X, _cursorState.Y));
    }


    public void Render()
    {
        if (_sudoku.CurrentState is null) return;

        if (_fullRenderRequired)
        {
            Console.Clear();
            RenderBoard();
            for (uint x = 0; x < _sudoku.CurrentState.SudokuBoard.SideLength; x++)
            {
                for (uint y = 0; y < _sudoku.CurrentState.SudokuBoard.SideLength; y++)
                {
                    RenderItem(x, y);
                }
            }
        }
        else
        {
            foreach (var (x, y) in _cellsToRender)
            {
                RenderItem(x, y);
            }
        }
        ClearCache();
    }

    private void ClearCache()
    {
        _fullRenderRequired = false;
        _cellsToRender.Clear();
    }

    private void RenderBoard()
    {
        int sideLength = (int)_sudoku.CurrentState!.SudokuBoard.SideLength;
        int boxSideLength = (int)_sudoku.CurrentState!.SudokuBoard.BoxSideLength;
        int numberOfBoxes1D = sideLength / boxSideLength;
        
        Console.ResetColor();
        if (_sudoku.CurrentState.SudokuBoard.HasWon)
            Console.ForegroundColor = ConsoleColor.Green;
        Console.SetCursorPosition(0, 0);
        Console.Write('+' + new string('-', sideLength*2+numberOfBoxes1D-1) + '+');
        Console.SetCursorPosition(0, sideLength + numberOfBoxes1D);
        Console.Write('+' + new string('-', sideLength*2+numberOfBoxes1D-1) + '+');
        for (int i = 1; i < sideLength + numberOfBoxes1D; i++)
        {
            Console.SetCursorPosition(0, i);
            Console.Write('|');
            Console.SetCursorPosition(sideLength*2+numberOfBoxes1D, i);
            Console.Write('|');
        }
        for(int i = 1; i < numberOfBoxes1D; i++)
        {
            Console.SetCursorPosition(1, i * (boxSideLength+1));
            Console.Write(new string('-', sideLength*2 + numberOfBoxes1D-1));
            
            for (int y = 1; y < sideLength + numberOfBoxes1D; y++)
            {
                Console.SetCursorPosition(i*(boxSideLength*2+1), y);
                Console.Write('|');
            }
        }
        Console.ResetColor();
    }

    private void RenderItem(uint x, uint y)
    {
        Cell? cell = _sudoku.CurrentState!.SudokuBoard[x, y];
        string renderItem = cell?.Value.ToString() ?? " ";
        int rX = (int)(1 + x * 2 + x / _sudoku.CurrentState.SudokuBoard.BoxSideLength);
        int rY = (int)(1 + y + y / _sudoku.CurrentState.SudokuBoard.BoxSideLength);
        Console.SetCursorPosition(rX, rY);
        Console.Write("  ");
        Console.SetCursorPosition(rX, rY);

        if (cell is not null)
        {
            if (cell.CellCreator == CellCreator.Player)
            {
                if (_sudoku.CurrentState.SudokuBoard.IsInvalid(x, y))
                {
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                else
                {
                    if (_cursorState.X == x && _cursorState.Y == y)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkYellow;
                        Console.ForegroundColor = ConsoleColor.Black;
                    }
                    else
                    {
                        Console.BackgroundColor = ConsoleColor.DarkGray;
                    }
                }
            }
            else
            {
                if (_cursorState.X == x && _cursorState.Y == y)
                {
                    Console.BackgroundColor = ConsoleColor.Yellow;
                    Console.ForegroundColor = ConsoleColor.Black;
                }
            }
        }
        else if (_cursorState.X == x && _cursorState.Y == y)
        {
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;
        }

        Console.Write(renderItem);
        Console.ResetColor();
    }

    public void Dispose()
    {
        _cursorState.OnMove -= HandleCursorStateOnMove;
        _sudoku.CurrentState!.SudokuBoard.OnBoardChanged -= HandleSudokuBoardOnBoardChanged;
    }
}