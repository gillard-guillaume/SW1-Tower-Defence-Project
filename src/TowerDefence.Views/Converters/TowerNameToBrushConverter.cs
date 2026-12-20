using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace TowerDefence.Views.Converters;

// Gives each tower kind its colour, so the player can tell them apart
public class TowerNameToBrushConverter : IValueConverter
{
    public object? Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture
    ) =>
        value switch
        {
            "archer" => Brushes.SaddleBrown,
            "grenadier" => Brushes.DarkRed,
            "ice-wizard" => Brushes.DeepSkyBlue,
            // A tower added to towers.json without a colour yet still shows
            _ => Brushes.Gray,
        };

    public object? ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture
    ) => throw new NotSupportedException();
}
