namespace Sudoku.Domain;

public class Sudoku
{
    public SudokuState? CurrentState { get; set; }

    public event Action? OnUnload;
    public event Action? OnLoad;

    public Sudoku()
    {
        
    }

    public void LoadGame(SudokuState state)
    {
        if (CurrentState != null) OnUnload?.Invoke();
        CurrentState = state;
        OnLoad?.Invoke();
    }
    
    public bool TryMakeMove(uint x, uint y, byte value)
    {
        if(CurrentState is null) throw new InvalidOperationException();
        if(CurrentState.SudokuBoard[x, y] is {CellCreator:CellCreator.Generator}) return false;
        CurrentState.SudokuBoard[x, y] = new Cell(value){CellCreator = CellCreator.Player};
        return true;
    }

    public bool TryClearCell(uint x, uint y)
    {
        if(CurrentState is null) throw new InvalidOperationException();
        if (CurrentState.SudokuBoard[x, y] is null or {CellCreator:CellCreator.Generator}) return false;
        CurrentState.SudokuBoard[x, y] = null;
        return true;
    }
}