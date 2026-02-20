using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Pacman.ViewModels;

/// <summary>
/// Represents a single visual element (grid cell or entity) on the UI canvas.
/// Contains position, dimensions, and sprite information for rendering via XAML binding.
/// </summary>
public partial class GridItemViewModel : ObservableObject
{
    [ObservableProperty]
    private short _x;
    
    [ObservableProperty]
    private short _y;
    
    [ObservableProperty]
    private byte _width;
    
    [ObservableProperty]
    private byte _height;
    
    [ObservableProperty]
    private Bitmap? _sprite;
    
    [ObservableProperty]
    private byte _zIndex;

    /// <summary>
    /// Initializes a new instance of the <see cref="GridItemViewModel"/> class.
    /// </summary>
    /// <param name="x">The horizontal pixel coordinate on the canvas.</param>
    /// <param name="y">The vertical pixel coordinate on the canvas.</param>
    /// <param name="width">The width of the cell in pixels.</param>
    /// <param name="height">The height of the cell in pixels.</param>
    /// <param name="sprite">The image sprite to render. Can be null for invisible layout cells.</param>
    /// <param name="zIndex">The rendering layer (higher values render on top).</param>
    public GridItemViewModel(short x, short y, byte width, byte height, Bitmap? sprite, byte zIndex)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Sprite = sprite;
        ZIndex = zIndex;
    }
}