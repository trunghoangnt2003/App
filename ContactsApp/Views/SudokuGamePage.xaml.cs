using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class SudokuGamePage : ContentPage
{
    private SudokuGameViewModel? _viewModel;

    public SudokuGamePage(SudokuGameViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        try
        {
            if (_viewModel != null)
            {
                _ = _viewModel.InitializeAsync();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SudokuGamePage OnNavigatedTo error: {ex.Message}");
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        try
        {
            _viewModel?.Cleanup();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SudokuGamePage OnDisappearing error: {ex.Message}");
        }
    }
}
