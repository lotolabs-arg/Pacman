using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Pacman.Models.Board.Cells.Food;

/// <summary>
/// Represents the base class for all consumable items on the board.
/// </summary>
public abstract partial class Food : Cell
{
    [ObservableProperty]
    private bool _eaten;

    private int _points;
    
    public event Action<int>? OnConsumed;

    public int Points
    {
        get => _points;
        private set => _points = value;
    }

    public Food(int x, int y, int points) : base(x, y, true, true)
    {
        Eaten = false;
        Points = points;
    }
    
    /// <summary>
    /// Change the status and trigger the notification to observers.
    /// </summary>
    public void Consume()
    {
        if (!Eaten)
        {
            Eaten = true;
            OnConsumed?.Invoke(Points);
        }
    }
}