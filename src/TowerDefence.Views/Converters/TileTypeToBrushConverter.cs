using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using TowerDefence.Models.Map;

namespace TowerDefence.Views.Converters;

// Turns a tile type into the brush that fills it, so colours stay in the view
public class TileTypeToBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value switch
        {
            TileType.Buildable => Brushes.ForestGreen,
            TileType.Path => Brushes.SandyBrown,
            TileType.Spawn => Brushes.IndianRed,
            TileType.HomeBase => Brushes.SteelBlue,
            // Magenta shows at once a tile type that has no colour yet
            _ => Brushes.Magenta,
        };

    // Only used for input controls: a tile colour never goes back to the view model
    public object? ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture
    ) => throw new NotSupportedException();
}