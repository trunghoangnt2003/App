using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class ReminderListPage : ContentPage
{
    private ReminderListViewModel? _viewModel;

    public ReminderListPage(ReminderListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _viewModel = viewModel;

        // Subscribe to scroll event
        _viewModel.ScrollToSelectedDateRequested += OnScrollToSelectedDateRequested;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (_viewModel != null)
        {
            // Fire and forget để trang hiển thị ngay lập tức
            _ = InitializeViewModelAsync();
        }
    }

    private async Task InitializeViewModelAsync()
    {
        if (_viewModel != null)
        {
            await _viewModel.InitializeAsync();

            // Scroll to today's date after initialization
            await ScrollToSelectedDateAsync();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        if (_viewModel != null)
        {
            _viewModel.Cleanup();
        }
    }

    private void OnDateSelected(object sender, DateChangedEventArgs e)
    {
        if (_viewModel != null)
        {
            _viewModel.JumpToDateCommand.Execute(null);
        }
    }

    private void OnScrollToSelectedDateRequested(object? sender, EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await ScrollToSelectedDateAsync();
        });
    }

    private async Task ScrollToSelectedDateAsync()
    {
        try
        {
            if (_viewModel == null || _viewModel.Dates.Count == 0)
                return;

            // Find the index of the selected date
            var selectedIndex = -1;
            for (int i = 0; i < _viewModel.Dates.Count; i++)
            {
                if (_viewModel.Dates[i].IsSelected)
                {
                    selectedIndex = i;
                    break;
                }
            }

            if (selectedIndex >= 0)
            {
                // Calculate scroll position
                // Each date item width: 70 (WidthRequest) + 12 (Spacing) = 82
                var itemWidth = 82.0;
                var scrollToX = selectedIndex * itemWidth;

                // Center the selected date in the view
                var screenWidth = DeviceDisplay.MainDisplayInfo.Width / DeviceDisplay.MainDisplayInfo.Density;
                var centerOffset = (screenWidth / 2) - (70 / 2); // 70 is the date item width
                scrollToX = Math.Max(0, scrollToX - centerOffset);

                // Small delay to ensure the layout is ready
                await Task.Delay(100);

                // Scroll to the position
                await DateScrollView.ScrollToAsync(scrollToX, 0, true);
            }
        }
        catch (Exception ex)
        {
            // Silently fail if scrolling doesn't work
            System.Diagnostics.Debug.WriteLine($"Error scrolling to selected date: {ex.Message}");
        }
    }
}
