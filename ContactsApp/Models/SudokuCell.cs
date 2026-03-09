using CommunityToolkit.Mvvm.ComponentModel;

namespace ContactsApp.Models;

public partial class SudokuCell : ObservableObject
{
    [ObservableProperty]
    private int _row;

    [ObservableProperty]
    private int _col;

    [ObservableProperty]
    private int _value; 

    [ObservableProperty]
    private bool _isGiven; 

    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    private bool _isConflict; 

    [ObservableProperty]
    private bool _isHighlighted; 

    [ObservableProperty]
    private string _notes = string.Empty; 

    public int BlockRow => Row / 3;
    public int BlockCol => Col / 3;

    public SudokuCell(int row, int col, int value = 0, bool isGiven = false)
    {
        Row = row;
        Col = col;
        Value = value;
        IsGiven = isGiven;
    }

    public SudokuCell Clone()
    {
        return new SudokuCell(Row, Col, Value, IsGiven)
        {
            Notes = Notes,
            IsSelected = IsSelected,
            IsConflict = IsConflict,
            IsHighlighted = IsHighlighted
        };
    }
}
