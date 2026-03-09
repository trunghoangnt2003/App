using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class WeatherPage : ContentPage
{
    public WeatherPage(WeatherViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is WeatherViewModel viewModel)
        {
            _ = viewModel.InitializeAsync();
        }
    }
}
