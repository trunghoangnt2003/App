using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class UtilitiesPage : ContentPage
{
    public UtilitiesPage(UtilitiesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
