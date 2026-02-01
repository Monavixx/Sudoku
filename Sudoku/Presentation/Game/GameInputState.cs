using ConsoleGameFramework.Input.InputStates;
using Sudoku.Application.Commands;
using Sudoku.Presentation.Game.Cursor;
using Sudoku.Presentation.Game.Cursor.Commands;

namespace Sudoku.Presentation.Game;

public class GameInputState : InputState
{
    public GameInputState(CursorState cursorState, Domain.Sudoku sudoku)
    {
        RegisterCommand(ConsoleKey.DownArrow, () => new MoveCursorCommand(CursorMovementDirection.Down, cursorState));
        RegisterCommand(ConsoleKey.UpArrow, () => new MoveCursorCommand(CursorMovementDirection.Up, cursorState));
        RegisterCommand(ConsoleKey.RightArrow, () => new MoveCursorCommand(CursorMovementDirection.Right, cursorState));
        RegisterCommand(ConsoleKey.LeftArrow, () => new MoveCursorCommand(CursorMovementDirection.Left, cursorState));
        
        RegisterCommand(ConsoleKey.D1, () => new SetCellValueCommand(cursorState.X, cursorState.Y, 1, sudoku));
        RegisterCommand(ConsoleKey.D2, () => new SetCellValueCommand(cursorState.X, cursorState.Y, 2, sudoku));
        RegisterCommand(ConsoleKey.D3, () => new SetCellValueCommand(cursorState.X, cursorState.Y, 3, sudoku));
        RegisterCommand(ConsoleKey.D4, () => new SetCellValueCommand(cursorState.X, cursorState.Y, 4, sudoku));
        RegisterCommand(ConsoleKey.D5, () => new SetCellValueCommand(cursorState.X, cursorState.Y, 5, sudoku));
        RegisterCommand(ConsoleKey.D6, () => new SetCellValueCommand(cursorState.X, cursorState.Y, 6, sudoku));
        RegisterCommand(ConsoleKey.D7, () => new SetCellValueCommand(cursorState.X, cursorState.Y, 7, sudoku));
        RegisterCommand(ConsoleKey.D8, () => new SetCellValueCommand(cursorState.X, cursorState.Y, 8, sudoku));
        RegisterCommand(ConsoleKey.D9, () => new SetCellValueCommand(cursorState.X, cursorState.Y, 9, sudoku));
        
        RegisterCommand(ConsoleKey.D0, () => new ClearCellCommand(cursorState.X, cursorState.Y, sudoku));
    }
}