using Avalonia.Data.Converters;
using AvaloniaKurs.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace AvaloniaKurs.Converters
{
    public class ViewModelToViewConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value switch
            {
                HomePageViewModel => new HomePageView { DataContext = value },
                SettingsPageViewModel => new SettingsPageView { DataContext = value },
                AboutPageViewModel => new AboutPageView { DataContext = value },
                _ => null
            };
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
