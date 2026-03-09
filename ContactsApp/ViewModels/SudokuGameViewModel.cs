using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Models;
using ContactsApp.Services;

namespace ContactsApp.ViewModels;

public partial class SudokuGameViewModel : BaseViewModel
{
    private readonly ISudokuService _sudokuService;
    private SudokuBoard? _solution;
    private Stopwatch _stopwatch = new();

    [ObservableProperty]
    private ObservableCollection<SudokuCell> _cells = new();

    [ObservableProperty]
    private SudokuCell? _selectedCell;

    [ObservableProperty]
    private SudokuBoard? _currentBoard;

    [ObservableProperty]
    private string _difficulty = "Easy";

    [ObservableProperty]
    private int _mistakes;

    [ObservableProperty]
    private string _elapsedTime = "00:00";

    [ObservableProperty]
    private bool _isNoteMode;

    [ObservableProperty]
    private bool _isGameCompleted;

    private bool _isTimerActive;

    public SudokuGameViewModel(ISudokuService sudokuService)
    {
        _sudokuService = sudokuService;
    }

    public override async Task InitializeAsync()
    {
        await StartNewGameAsync("Easy");
    }

    [RelayCommand]
    private async Task StartNewGameAsync(string difficulty)
    {
        try
        {
            IsLoading = true;
            Difficulty = difficulty;
            Mistakes = 0;
            IsGameCompleted = false;
            IsNoteMode = false;
            _isTimerActive = false; // Reset timer flag

            await Task.Run(() =>
            {
                // Generate puzzle
                CurrentBoard = _sudokuService.GeneratePuzzle(difficulty);

                _solution = CurrentBoard.Clone();
                _sudokuService.Solve(_solution);
            });

            Cells.Clear();
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    Cells.Add(CurrentBoard!.Cells[row, col]);
                }
            }

            // Start timer
            _stopwatch.Restart();
            _isTimerActive = true;
            StartTimer();
        }
        catch (Exception ex)
        {
            Error = $"Error starting game: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void SelectCell(SudokuCell cell)
    {
        if (cell.IsGiven || IsGameCompleted)
            return;

        // Deselect previous
        if (SelectedCell != null)
        {
            SelectedCell.IsSelected = false;
        }

        // Clear all highlights
        foreach (var c in Cells)
        {
            c.IsHighlighted = false;
        }

        // Select new cell
        SelectedCell = cell;
        cell.IsSelected = true;

        // Highlight related cells (same row, col, block)
        foreach (var c in Cells)
        {
            if (c.Row == cell.Row || c.Col == cell.Col || 
                (c.BlockRow == cell.BlockRow && c.BlockCol == cell.BlockCol))
            {
                c.IsHighlighted = true;
            }
        }
    }

    [RelayCommand]
    private void InputNumber(int number)
    {
        if (SelectedCell == null || SelectedCell.IsGiven || IsGameCompleted)
            return;

        if (IsNoteMode)
        {
            var notes = SelectedCell.Notes.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
            var numberStr = number.ToString();
            
            if (notes.Contains(numberStr))
                notes.Remove(numberStr);
            else
                notes.Add(numberStr);

            SelectedCell.Notes = string.Join(",", notes.OrderBy(n => n));
        }
        else
        {
            // Set value
            SelectedCell.Value = number;
            SelectedCell.Notes = string.Empty;

            // Check if correct
            if (_solution != null)
            {
                var correctValue = _solution.Cells[SelectedCell.Row, SelectedCell.Col].Value;
                if (number != correctValue)
                {
                    Mistakes++;
                }
            }
            // Update conflicts
            UpdateConflicts();
            // Check if completed
            if (CurrentBoard!.IsFilled() && _sudokuService.IsSolved(CurrentBoard))
            {
                CompleteGame();
            }
        }
    }

    [RelayCommand]
    private void Erase()
    {
        if (SelectedCell == null || SelectedCell.IsGiven || IsGameCompleted)
            return;

        SelectedCell.Value = 0;
        SelectedCell.Notes = string.Empty;
        UpdateConflicts();
    }

    [RelayCommand]
    private void ToggleNoteMode()
    {
        IsNoteMode = !IsNoteMode;
    }

    [RelayCommand]
    private void Hint()
    {
        if (SelectedCell == null || SelectedCell.IsGiven || IsGameCompleted || _solution == null)
            return;

        var correctValue = _solution.Cells[SelectedCell.Row, SelectedCell.Col].Value;
        SelectedCell.Value = correctValue;
        SelectedCell.IsGiven = true;
        UpdateConflicts();
        if (CurrentBoard!.IsFilled() && _sudokuService.IsSolved(CurrentBoard))
        {
            CompleteGame();
        }
    }

    [RelayCommand]
    private async Task ShowDifficultyPickerAsync()
    {
        var result = await Shell.Current.DisplayActionSheet(
            "Select Difficulty",
            "Cancel",
            null,
            "Easy",
            "Medium",
            "Hard",
            "Expert"
        );

        if (result != null && result != "Cancel")
        {
            await StartNewGameAsync(result);
        }
    }

    private void UpdateConflicts()
    {
        if (CurrentBoard == null || Cells == null)
            return;

        try
        {
            // Clear all conflicts
            foreach (var cell in Cells)
            {
                if (cell != null)
                    cell.IsConflict = false;
            }

            // Mark conflicts
            foreach (var cell in Cells)
            {
                if (cell != null && cell.Value > 0)
                {
                    var hasConflict = _sudokuService.HasConflict(CurrentBoard, cell.Row, cell.Col);
                    cell.IsConflict = hasConflict;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"UpdateConflicts error: {ex.Message}");
        }
    }

    private void CompleteGame()
    {
        _stopwatch.Stop();
        _isTimerActive = false;
        IsGameCompleted = true;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            try
            {
                await Shell.Current.DisplayAlert(
                    "Congratulations!",
                    $"You completed the {Difficulty} puzzle!\n\nTime: {ElapsedTime}\nMistakes: {Mistakes}",
                    "OK"
                );
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CompleteGame alert error: {ex.Message}");
            }
        });
    }

    private void StartTimer()
    {
        Application.Current?.Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            try
            {
                // Check if timer should continue
                if (!_isTimerActive || IsGameCompleted || !_stopwatch.IsRunning)
                {
                    return false; // Stop timer
                }

                var elapsed = _stopwatch.Elapsed;
                ElapsedTime = $"{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
                return true; // Continue timer
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Timer error: {ex.Message}");
                return false; // Stop timer on error
            }
        });
    }

    public override void Cleanup()
    {
        base.Cleanup();
        _isTimerActive = false; // Stop timer
        _stopwatch.Stop();
    }
}
