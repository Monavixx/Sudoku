namespace Sudoku.Domain;

public class SudokuState
{
    public SudokuBoard SudokuBoard { get; }

    public SudokuState(SudokuBoard sudokuBoard)
    {
        SudokuBoard = sudokuBoard;
    }
}