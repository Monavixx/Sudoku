namespace Sudoku.Domain;

public record Cell (byte Value)
{
    public byte Value
    {
        get;
        init
        {
            if (Value == 0) throw new ArgumentOutOfRangeException(nameof(Value));
            field = value;
        }
    } = Value;

    public CellCreator CellCreator { get; init; } = CellCreator.Generator;
}