using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace AvaloniaKurs.ViewModels
{
    public partial class HomePageViewModel:ViewModelBase
    {
        [ObservableProperty]
        public string welcomeMessage = "Добро пожаловать в Avalonia!";
    }
}
