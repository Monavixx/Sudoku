using Sudoku.Domain;

namespace Sudoku.Infrastructure.Generators;

public interface ISudokuBoardGenerator
{
    SudokuBoard Generate();
}