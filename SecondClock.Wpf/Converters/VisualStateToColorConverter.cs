using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using SecondClock.Core.Models;

namespace SecondClock.Wpf.Converters;

public class VisualStateToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is VisualState state)
        {
            return state switch
            {
                VisualState.Normal => new SolidColorBrush(Colors.LightGreen),
                VisualState.Approaching => new SolidColorBrush(Colors.Orange),
                VisualState.OnTarget => new SolidColorBrush(Colors.Red),
                _ => new SolidColorBrush(Colors.White)
            };
        }
        return new SolidColorBrush(Colors.White);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
