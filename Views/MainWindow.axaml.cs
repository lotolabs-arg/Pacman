using Avalonia.Controls;
using Avalonia.Input;
using Pacman.Services;
using Pacman.ViewModels;

namespace Pacman.Views;

/// <summary>
/// Main window code-behind. Handles raw keyboard input events and forwards
/// key state changes to the MainWindowViewModel for real-time display updates.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Handles window drag by the drag handle in bottom-right corner.
    /// </summary>
    private void OnMoveWindowPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        this.BeginMoveDrag(e);
    }

    /// <summary>
    /// Captures keyboard key down events and updates ViewModel key state.
    /// Called whenever any key is pressed.
    /// </summary>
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
    /// Captures keyboard key up events and updates ViewModel key state.
    /// Called whenever any key is released.
    /// </summary>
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