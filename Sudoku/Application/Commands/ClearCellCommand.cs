using ConsoleGameFramework.Commands;
using ConsoleGameFramework.Input;

namespace Sudoku.Application.Commands;

public class ClearCellCommand (uint x, uint y, Domain.Sudoku sudoku) : ICommand
{
    public InputHandleResult? Execute()
    {
        sudoku.TryClearCell(x, y);
        return InputHandleResult.None();
    }
}