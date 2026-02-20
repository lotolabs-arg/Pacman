using Avalonia.Controls;
using Avalonia.Input;
using Pacman.Services;
using Pacman.ViewModels;

namespace Pacman.Views;

/// <summary>
/// Main window code-behind. Handles raw hardware keyboard input events and forwards
/// key state changes to the MainWindowViewModel for real-time processing.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindow"/> class.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Enables custom window dragging functionality when interacting with the designated drag handle.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The pointer event arguments containing positional data.</param>
    private void OnMoveWindowPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        BeginMoveDrag(e);
    }

    /// <summary>
    /// Captures hardware key down events, normalizes them, and updates the ViewModel key state.
    /// </summary>
    /// <param name="e">The keyboard event arguments.</param>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        string? keyName = KeyboardInputService.MapKeyToInputName(e.Key);
        if (keyName != null && DataContext is MainWindowViewModel viewModel)
        {
            viewModel.UpdateKeyState(keyName, isPressed: true);
        }
    }

    /// <summary>
    /// Captures hardware key up events, normalizes them, and updates the ViewModel key state.
    /// </summary>
    /// <param name="e">The keyboard event arguments.</param>
    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);

        string? keyName = KeyboardInputService.MapKeyToInputName(e.Key);
        if (keyName != null && DataContext is MainWindowViewModel viewModel)
        {
            viewModel.UpdateKeyState(keyName, isPressed: false);
        }
    }
}