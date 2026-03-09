using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class ContactEditPage : ContentPage
{
    public ContactEditPage(ContactEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ContactEditViewModel viewModel)
        {
            _ = LoadDataAsync(viewModel);
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        
        if (BindingContext is ContactEditViewModel viewModel)
        {
            viewModel.Cleanup();
        }
    }
    
    private async Task LoadDataAsync(ContactEditViewModel viewModel)
    {
        try
        {
            await viewModel.InitializeAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading edit page: {ex.Message}");
        }
    }
}

