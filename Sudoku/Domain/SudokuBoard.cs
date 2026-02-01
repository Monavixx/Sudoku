
namespace Sudoku.Domain;

public class SudokuBoard : ICloneable
{
    private Cell?[][] _cells;

    public uint SideLength => 9;
    public uint BoxSideLength => 3;
    private HashSet<(uint x, uint y)> _lastInvalids = [];

    public event Action<IReadOnlyCollection<(uint x, uint y)>>? OnBoardChanged;

    public event Action? OnWin;
    public bool HasWon
    {
        get;
        private set
        {
            if (field == value) return;
            field = value;
            if(value) OnWin?.Invoke();
        }
    } = false;

    private void CallOnBoardChanged(uint x, uint y)
    {
        if(OnBoardChanged?.GetInvocationList().Length <= 0) return;
        
        List<(uint x, uint y)> changes = [(x,y)];
        HashSet<(uint x, uint y)> newInvalids = new();
        for(uint ix = 0; ix < SideLength; ix++)
        {
            for (uint iy = 0; iy < SideLength; iy++)
            {
                bool isInvalid = IsInvalid(ix, iy);
                if(isInvalid != _lastInvalids.Contains((ix, iy)))
                    changes.Add((ix, iy));
                if(isInvalid)
                    newInvalids.Add((ix, iy));
            }
        }
        if(newInvalids.Count == 0 && !NullCoords.Any()) HasWon = true;
        else HasWon = false;
        
        _lastInvalids = newInvalids;
        OnBoardChanged?.Invoke(changes);
    }

    public IEnumerable<(uint x, uint y)> NullCoords
    {
        get
        {
            for (uint x = 0; x < SideLength; x++)
            {
                for (uint y = 0; y < SideLength; y++)
                {
                    if (_cells[x][y] is null) yield return (x, y);
                }
            }
        }
    }
    
    public SudokuBoard()
    {
        _cells = new Cell[9][];
        for (int i = 0; i < 9; i++)
        {
            _cells[i] = new Cell[9];
        }
    }

    public IEnumerable<byte> GetAvailableValues(uint x, uint y)
    {
        if (this[x, y] is not null) return Enumerable.Empty<byte>();
        var usedValues = new HashSet<byte>();
        for (uint i = 0; i < SideLength; i++)
        {
            if (_cells[i][y] is { } cell1) usedValues.Add(cell1.Value);
            if (_cells[x][i] is { } cell2) usedValues.Add(cell2.Value);
        }
        uint boxX = (x / BoxSideLength) * BoxSideLength;
        uint boxY = (y / BoxSideLength) * BoxSideLength;
        for (uint bX = 0; bX < BoxSideLength; bX++)
            for(uint bY = 0; bY < BoxSideLength; bY++)
                if(_cells[boxX + bX][boxY + bY] is { } cell) usedValues.Add(cell.Value);
        
        return Enumerable.Range(1, (int)SideLength)
            .Select(i => (byte)i)
            .Where(i => !usedValues.Contains(i));
    }
    
    public Cell? this[uint x, uint y]
    {
        get => _cells[x][y];
        set
        {
            if(value is not null && value.Value > SideLength) throw new ArgumentOutOfRangeException(nameof(value));
            _cells[x][y] = value;
            CallOnBoardChanged(x, y);
        }
    }

    public bool IsInvalid(uint x, uint y)
    {
        if (this[x, y] is null) return false;
        
        var usedValues = new HashSet<byte>();
        for (uint i = 0; i < SideLength; i++)
        {
            if (i != x && _cells[i][y] is { } cell1) usedValues.Add(cell1.Value);
            if (i != y && _cells[x][i] is { } cell2) usedValues.Add(cell2.Value);
        }
        uint boxX = (x / BoxSideLength) * BoxSideLength;
        uint boxY = (y / BoxSideLength) * BoxSideLength;
        for (uint bX = 0; bX < BoxSideLength; bX++)
        for(uint bY = 0; bY < BoxSideLength; bY++)
            if(boxX + bX != x && boxY + bY != y &&
               _cells[boxX + bX][boxY + bY] is { } cell) usedValues.Add(cell.Value);

        return usedValues.Contains(this[x, y]!.Value);
    }

    public object Clone()
    {
        Cell[][] c = new Cell[SideLength][];
        for (int i = 0;i < SideLength;i++)
        {
            c[i] = (Cell[])_cells[i].Clone();
        }
        return new SudokuBoard() {_cells = c};
    }
}