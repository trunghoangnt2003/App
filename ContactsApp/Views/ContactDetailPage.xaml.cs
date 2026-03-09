using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class ContactDetailPage : ContentPage
{
    public ContactDetailPage(ContactDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ContactDetailViewModel viewModel)
        {
            _ = LoadDataAsync(viewModel);
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        
        if (BindingContext is ContactDetailViewModel viewModel)
        {
            viewModel.Cleanup();
        }
    }
    
    private async Task LoadDataAsync(ContactDetailViewModel viewModel)
    {
        try
        {
            await viewModel.InitializeAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading contact detail: {ex.Message}");
        }
    }
}

