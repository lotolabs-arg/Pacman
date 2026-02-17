using Avalonia.Media.Imaging;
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
    private Bitmap? _sprite;
    
    [ObservableProperty]
    private int _zIndex;

    /// <summary>
    /// Initializes a new instance of the <see cref="GridItemViewModel"/> class.
    /// Sets the position, dimensions, and visual sprite for a board cell.
    /// </summary>
    /// <param name="x">The horizontal pixel coordinate on the canvas.</param>
    /// <param name="y">The vertical pixel coordinate on the canvas.</param>
    /// <param name="width">The width of the cell in pixels.</param>
    /// <param name="height">The height of the cell in pixels.</param>
    /// <param name="sprite">The image sprite to render. Can be null for invisible cells (e.g., empty spaces or walls drawn on the background map).</param>
    /// <param name="zIndex">The rendering layer.</param>
    public GridItemViewModel(double x, double y, double width, double height, Bitmap? sprite, int zIndex)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Sprite = sprite;
        ZIndex = zIndex;
    }
}