using System.Diagnostics.CodeAnalysis;
using ConsoleGameFramework.Screens;
using ConsoleGameFramework.Viewport;

namespace Sudoku.Presentation.Game;

public class GameScreen : Screen
{
    private readonly GameRenderer _renderer;
    private readonly GameInputState _gameInputState;
    private readonly Cursor.CursorState _cursorState;
    
    [SetsRequiredMembers]
    public GameScreen(IViewport viewport, Domain.Sudoku sudoku) : base(viewport)
    {
        _cursorState = new Cursor.CursorState(
            sudoku.CurrentState!.SudokuBoard.SideLength,
            sudoku.CurrentState.SudokuBoard.SideLength);
        _renderer = new GameRenderer(sudoku, _cursorState);
        _gameInputState = new GameInputState(_cursorState, sudoku);
        SetInputState(_gameInputState);
    }

    public override void Render()
    {
        _renderer.Render();
    }

    public override void Dispose()
    {
        base.Dispose();
        _renderer.Dispose();
    }
}