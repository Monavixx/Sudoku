using ConsoleGameFramework.Commands;
using ConsoleGameFramework.Input;
using Sudoku.Domain;

namespace Sudoku.Application.Commands;

public class SetCellValueCommand (uint x, uint y, byte value, Domain.Sudoku sudoku) : ICommand
{
    public InputHandleResult? Execute()
    {
        sudoku.TryMakeMove(x, y, value);
        return InputHandleResult.None();
    }
}