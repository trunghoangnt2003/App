using ContactsApp.Models;

namespace ContactsApp.Services;

public interface ISudokuService
{
    bool IsValidPlacement(SudokuBoard board, int row, int col, int value);
    bool HasConflict(SudokuBoard board, int row, int col);
    List<(int row, int col)> FindConflicts(SudokuBoard board, int row, int col);
    bool IsSolved(SudokuBoard board);
    bool Solve(SudokuBoard board);
    SudokuBoard GeneratePuzzle(string difficulty = "Easy");
}

public class SudokuService : ISudokuService
{
    private readonly Random _random = new();

    public bool IsValidPlacement(SudokuBoard board, int row, int col, int value)
    {
        // Check row
        for (int c = 0; c < 9; c++)
        {
            if (c != col && board.Cells[row, c].Value == value)
                return false;
        }

        // Check column
        for (int r = 0; r < 9; r++)
        {
            if (r != row && board.Cells[r, col].Value == value)
                return false;
        }

        // Check 3x3 block
        int blockRow = (row / 3) * 3;
        int blockCol = (col / 3) * 3;
        for (int r = blockRow; r < blockRow + 3; r++)
        {
            for (int c = blockCol; c < blockCol + 3; c++)
            {
                if ((r != row || c != col) && board.Cells[r, c].Value == value)
                    return false;
            }
        }

        return true;
    }

    public bool HasConflict(SudokuBoard board, int row, int col)
    {
        var cell = board.GetCell(row, col);
        if (cell == null || cell.Value == 0)
            return false;

        return !IsValidPlacement(board, row, col, cell.Value);
    }

    public List<(int row, int col)> FindConflicts(SudokuBoard board, int row, int col)
    {
        var conflicts = new List<(int row, int col)>();
        var cell = board.GetCell(row, col);
        
        if (cell == null || cell.Value == 0)
            return conflicts;

        int value = cell.Value;

        // Check row
        for (int c = 0; c < 9; c++)
        {
            if (c != col && board.Cells[row, c].Value == value)
                conflicts.Add((row, c));
        }

        // Check column
        for (int r = 0; r < 9; r++)
        {
            if (r != row && board.Cells[r, col].Value == value)
                conflicts.Add((r, col));
        }

        // Check 3x3 block
        int blockRow = (row / 3) * 3;
        int blockCol = (col / 3) * 3;
        for (int r = blockRow; r < blockRow + 3; r++)
        {
            for (int c = blockCol; c < blockCol + 3; c++)
            {
                if ((r != row || c != col) && board.Cells[r, c].Value == value)
                    conflicts.Add((r, c));
            }
        }

        return conflicts;
    }

    public bool IsSolved(SudokuBoard board)
    {
        if (!board.IsFilled())
            return false;

        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                if (HasConflict(board, row, col))
                    return false;
            }
        }

        return true;
    }

    public bool Solve(SudokuBoard board)
    {
        // Find empty cell
        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                if (board.Cells[row, col].Value == 0)
                {
                    // Try numbers 1-9
                    for (int num = 1; num <= 9; num++)
                    {
                        if (IsValidPlacement(board, row, col, num))
                        {
                            board.Cells[row, col].Value = num;

                            if (Solve(board))
                                return true;

                            board.Cells[row, col].Value = 0;
                        }
                    }
                    return false;
                }
            }
        }
        return true; // Board is filled
    }

    public SudokuBoard GeneratePuzzle(string difficulty = "Easy")
    {
        var board = new SudokuBoard();
        
        
        FillDiagonalBoxes(board); // fill random (0,0) -> (3,3) -> (6,6)
        
        // Solve the rest
        Solve(board); // giai full dap an tu con so da random
        
        // Remove numbers based on difficulty
        int cellsToRemove = difficulty switch
        {
            "Easy" => 30,
            "Medium" => 40,
            "Hard" => 50,
            "Expert" => 60,
            _ => 30
        };

        RemoveNumbers(board, cellsToRemove); //xoa 1 phan dap an de choi
        
        board.Difficulty = difficulty;
        board.StartTime = DateTime.Now;
        
        return board;
    }

    private void FillDiagonalBoxes(SudokuBoard board)
    {
        for (int box = 0; box < 9; box += 3)
        {
            FillBox(board, box, box);
        }
    }

    private void FillBox(SudokuBoard board, int startRow, int startCol)
    {
        var numbers = Enumerable.Range(1, 9).OrderBy(_ => _random.Next()).ToList();
        int idx = 0;

        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                board.Cells[startRow + row, startCol + col].Value = numbers[idx++];
                board.Cells[startRow + row, startCol + col].IsGiven = true;
            }
        }
    }

    private void RemoveNumbers(SudokuBoard board, int count)
    {
        var positions = new List<(int row, int col)>();
        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                positions.Add((row, col));
            }
        }

        // Shuffle positions
        positions = positions.OrderBy(_ => _random.Next()).ToList();

        int removed = 0;
        foreach (var (row, col) in positions)
        {
            if (removed >= count)
                break;

            var cell = board.Cells[row, col];
            if (cell.Value != 0)
            {
                cell.Value = 0;
                cell.IsGiven = false;
                removed++;
            }
        }
    }
}
