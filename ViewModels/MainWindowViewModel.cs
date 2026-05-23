using AvaloniaKurs.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaKurs.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly NavigationService _navigationService;
    [ObservableProperty]
    private object? currentPage;
    public MainWindowViewModel()
    {
        _navigationService = new NavigationService(this);
        _navigationService.RegisterPage("Home", new HomePageViewModel());
        _navigationService.RegisterPage("Settings", new SettingsPageViewModel());
        _navigationService.RegisterPage("About", new AboutPageViewModel());

        // Переходим на главную страницу
        _navigationService.NavigateTo("Home");
    }
    [RelayCommand]
    public void Navigate(string pageKey)
    {
        _navigationService.NavigateTo(pageKey);
    }
}
