using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Pacman.Services;
using Pacman.ViewModels;

namespace Pacman.Views;

/// <summary>
/// Code-behind for the settings view.
/// Manages local keyboard navigation and routes input to its ViewModel.
/// </summary>
public partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Triggers when the control is added to the visual tree.
    /// Ensures the view can receive keyboard focus to capture local inputs.
    /// </summary>
    /// <param name="e">The event arguments.</param>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        Focus();
    }

    /// <summary>
    /// Intercepts key presses natively at the view level and routes them to the ViewModel.
    /// </summary>
    /// <param name="e">The key event arguments containing hardware key data.</param>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        
        string? keyName = KeyboardInputService.MapKeyToInputName(e.Key);
        
        if (keyName != null && DataContext is SettingsViewModel viewModel)
        {
            viewModel.HandleInput(keyName);
            e.Handled = true;
        }
    }
}