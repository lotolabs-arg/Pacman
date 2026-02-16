using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Pacman.ViewModels;

/// <summary>
/// Represents a single visual element (grid cell) on the game board.
/// Contains position, size, and color information for rendering via XAML binding.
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

    /// <summary>
    /// Initializes a new GridItemViewModel with position, size, and color.
    /// </summary>
    /// <param name="x">Horizontal pixel coordinate.</param>
    /// <param name="y">Vertical pixel coordinate.</param>
    /// <param name="width">Width in pixels.</param>
    /// <param name="height">Height in pixels.</param>
    /// <param name="fillColor">The brush color for rendering.</param>
    public GridItemViewModel(double x, double y, double width, double height, IBrush fillColor)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        FillColor = fillColor;
    }
}