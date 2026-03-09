using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class ReminderEditPage : ContentPage
{
    public ReminderEditPage(ReminderEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
