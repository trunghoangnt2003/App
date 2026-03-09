using ContactsApp.Models;
using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class ContactListPage : ContentPage
{
    private ContactListViewModel? _viewModel;

    public ContactListPage(ContactListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _viewModel = viewModel;
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        if (BindingContext is ContactListViewModel viewModel)
        {
            if (!string.IsNullOrEmpty(viewModel.SearchQuery))
            {
                viewModel.SearchQuery = string.Empty;
            }
            _ = viewModel.InitializeAsync();
        }
    }

    private async void OnContactSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count > 0 &&
            e.CurrentSelection[0] is ContactModel contact &&
            _viewModel != null)
        {
            await _viewModel.SelectContactCommand.ExecuteAsync(contact);

            // Clear selection immediately
            ContactsCollectionView.SelectedItem = null;
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Clear selection when leaving page
        if (ContactsCollectionView != null)
        {
            ContactsCollectionView.SelectedItem = null;
        }
    }
}