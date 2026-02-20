using Avalonia.Controls;

namespace Pacman.Views;

/// <summary>
/// Code-behind for the on-screen keyboard feedback view.
/// Displays mini keyboard buttons reflecting real-time key press states.
/// </summary>
public partial class KeyboardVisualsView : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KeyboardVisualsView"/> class.
    /// </summary>
    public KeyboardVisualsView()
    {
        InitializeComponent();
    }
}