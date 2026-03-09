using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ContactsApp.ViewModels;

/// <summary>
/// BaseViewModel - Lớp cơ sở cho tất cả ViewModels
/// Cung cấp các property và method chung cho MVVM pattern
/// </summary>
public abstract class BaseViewModel : ObservableObject
{
    private bool _isLoading;
    private bool _isBusy;
    private string _error = string.Empty;


    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }


    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }


    public string Error
    {
        get => _error;
        set => SetProperty(ref _error, value);
    }

    public bool HasError => !string.IsNullOrEmpty(Error);


    public virtual Task InitializeAsync()
    {
        return Task.CompletedTask;
    }

    public virtual void Cleanup()
    {
        Error = string.Empty;
        IsLoading = false;
        IsBusy = false;
    }


    protected void ShowError(string message)
    {
        Error = message;
    }

    protected void ClearError()
    {
        Error = string.Empty;
    }
}

