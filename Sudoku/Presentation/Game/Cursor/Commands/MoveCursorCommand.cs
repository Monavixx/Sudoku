using ConsoleGameFramework.Commands;
using ConsoleGameFramework.Input;

namespace Sudoku.Presentation.Game.Cursor.Commands;

public class MoveCursorCommand (CursorMovementDirection direction, CursorState cursorState) : ICommand
{
    public InputHandleResult? Execute()
    {
        cursorState.Move(direction);
        return InputHandleResult.None();
    }
}