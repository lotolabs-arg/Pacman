using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.Interactivity;
using Pacman.Models.Enums;
using Pacman.Services;
using Pacman.ViewModels;

namespace Pacman.Views;

/// <summary>
/// Code-behind for the MenuView UserControl.
/// Handles visual animations (pulse effect and text blinking) that are
/// difficult or inefficient to implement purely in XAML.
/// </summary>
public partial class MenuView : UserControl
{
    private readonly DispatcherTimer _heartbeatTimer;
    private readonly DispatcherTimer _textAnimationTimer;

    private bool _isPulseState;
    private bool _isTextToggled;

    /// <summary>
    /// Initializes the MenuView and sets up animation timers.
    /// Timers are started in OnLoaded after the view is rendered.
    /// </summary>
    public MenuView()
    {
        InitializeComponent();

        _heartbeatTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(400)
        };
        _heartbeatTimer.Tick += OnHeartbeatTick;

        _textAnimationTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _textAnimationTimer.Tick += OnTextAnimationTick;
    }

    /// <summary>
    /// Called when the MenuView is loaded and rendered.
    /// Starts the animation timers and gives focus to the view for keyboard input.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        this.Focusable = true;
        this.Focus();

        _heartbeatTimer.Start();
        _textAnimationTimer.Start();
    }

    /// <summary>
    /// Called when the MenuView is unloaded (e.g., when switching to GameView).
    /// Stops animation timers to prevent resource leaks and timer callbacks.
    /// </summary>
    protected override void OnUnloaded(RoutedEventArgs e)
    {
        base.OnUnloaded(e);
        _heartbeatTimer.Stop();
        _textAnimationTimer.Stop();
    }

    /// <summary>
    /// Handles keyboard input for menu navigation.
    /// Forwards key events to MenuViewModel and updates visual state.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        string? keyName = KeyboardInputService.MapKeyToInputName(e.Key);
        if (keyName != null && DataContext is MenuViewModel viewModel)
        {
            viewModel.HandleMenuNavigation(keyName);
            UpdateVisualClasses();
        }
    }

    /// <summary>
    /// Handles the visual pulse of the START button (color and scale).
    /// Called by _heartbeatTimer every 400ms.
    /// Only pulses when the START button is selected.
    /// Color always changes regardless of selection.
    /// </summary>
    private void OnHeartbeatTick(object? sender, EventArgs e)
    {
        Button? startBtn = this.FindControl<Button>("StartBtn");

        if (startBtn is null)
            return;

        _isPulseState = !_isPulseState;

        IBrush pulseColor = _isPulseState ? Brushes.Red : Brushes.Yellow;
        startBtn.Foreground = pulseColor;
        startBtn.BorderBrush = pulseColor;

        if (DataContext is MenuViewModel viewModel && viewModel.SelectedMenuIndex == MenuIndex.Start)
        {
            // Solo agrandarse/achicarse si está seleccionado
            if (_isPulseState)
            {
                startBtn.RenderTransform = new ScaleTransform(1.05, 1.05);
            }
            else
            {
                startBtn.RenderTransform = new ScaleTransform(1.0, 1.0);
            }
        }
        else
        {
            // Si no está seleccionado, siempre tamaño normal
            startBtn.RenderTransform = new ScaleTransform(1.0, 1.0);
        }
    }

    private void OnTextAnimationTick(object? sender, EventArgs e)
    {
        if (DataContext is MenuViewModel viewModel)
        {
            _isTextToggled = !_isTextToggled;
            viewModel.StartButtonText = _isTextToggled ? "START GAME" : "INSERT COIN";
        }
    }

    /// <summary>
    /// Synchronizes the visual state (highlighting) of buttons based on current menu selection.
    /// Applies the "Selected" class to the active menu item.
    /// </summary>
    private void UpdateVisualClasses()
    {
        Button? startBtn = this.FindControl<Button>("StartBtn");
        Button? settingsBtn = this.FindControl<Button>("SettingsBtn");
        Button? exitBtn = this.FindControl<Button>("ExitBtn");

        if (startBtn is null || settingsBtn is null || exitBtn is null || DataContext is not MenuViewModel viewModel)
            return;

        startBtn.Classes.Remove("Selected");
        settingsBtn.Classes.Remove("Selected");
        exitBtn.Classes.Remove("Selected");

        switch (viewModel.SelectedMenuIndex)
        {
            case MenuIndex.Start:
                startBtn.Classes.Add("Selected");
                break;

            case MenuIndex.Settings:
                settingsBtn.Classes.Add("Selected");
                break;

            case MenuIndex.Exit:
                exitBtn.Classes.Add("Selected");
                break;
        }
    }
}