using System;
using System.Globalization;
using System.Windows.Data;
namespace MusicStation.Desktop;
public sealed class PaginaAtivaConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => Equals(value, parameter);
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
}
