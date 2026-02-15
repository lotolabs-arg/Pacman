using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Pacman.ViewModels;

/// <summary>
/// Represents a visual element on the game grid to be rendered by the UI.
/// </summary>
public partial class GridItemViewModel : ObservableObject
{
    [ObservableProperty]
    private double _x;

    [ObservableProperty]
    private double _y;

    [ObservableProperty]
    private double _width;

    [ObservableProperty]
    private double _height;

    [ObservableProperty]
    private IBrush _fillColor;

    public GridItemViewModel(double x, double y, double width, double height, IBrush fillColor)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        FillColor = fillColor;
    }
}