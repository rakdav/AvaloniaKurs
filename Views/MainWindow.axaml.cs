using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using AvaloniaKurs.ViewModels;
using ReactiveUI;

namespace AvaloniaKurs.Views;

public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    public MainWindow()
    {
        InitializeComponent();
        if (DataContext is MainWindowViewModel viewModel)
        {
            // Создаем команду для навигации
            var navigateCommand = ReactiveCommand.Create<string>(viewModel.Navigate);

            // Ищем кнопки и привязываем команду
            var buttons = this.FindControl<StackPanel>("TopMenu")?.Children;
            if (buttons != null)
            {
                foreach (var child in buttons)
                {
                    if (child is Button button)
                    {
                        button.Command = navigateCommand;
                        button.CommandParameter = button.Content?.ToString() == "Главная" ? "Home"
                                               : button.Content?.ToString() == "Настройки" ? "Settings"
                                               : "About";
                    }
                }
            }
        }
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}