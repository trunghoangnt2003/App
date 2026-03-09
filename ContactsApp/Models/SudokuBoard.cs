namespace ContactsApp.Models;

public class SudokuBoard
{
    public SudokuCell[,] Cells { get; }
    public DateTime StartTime { get; set; }
    public TimeSpan ElapsedTime { get; set; }
    public int Mistakes { get; set; }
    public string Difficulty { get; set; } = "Easy";

    public SudokuBoard()
    {
        Cells = new SudokuCell[9, 9];
        InitializeCells();
    }

    private void InitializeCells()
    {
        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                Cells[row, col] = new SudokuCell(row, col);
            }
        }
    }

    public SudokuCell GetCell(int row, int col)
    {
        if (row < 0 || row >= 9 || col < 0 || col >= 9)
            return null!;
        return Cells[row, col];
    }

    public void SetValue(int row, int col, int value, bool isGiven = false)
    {
        var cell = GetCell(row, col);
        if (cell != null)
        {
            cell.Value = value;
            cell.IsGiven = isGiven;
        }
    }

    public bool IsFilled()
    {
        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                if (Cells[row, col].Value == 0)
                    return false;
            }
        }
        return true;
    }

    public SudokuBoard Clone()
    {
        var clone = new SudokuBoard
        {
            StartTime = StartTime,
            ElapsedTime = ElapsedTime,
            Mistakes = Mistakes,
            Difficulty = Difficulty
        };

        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                clone.Cells[row, col] = Cells[row, col].Clone();
            }
        }

        return clone;
    }
}
