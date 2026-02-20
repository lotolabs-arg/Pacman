using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Pacman.Models.Board.Cells.Food;

/// <summary>
/// Represents a consumable item on the board. 
/// Inherits from <see cref="Cell"/> to exist on the grid as a walkable entity.
/// </summary>
public abstract partial class Food : Cell
{
    /// <summary>
    /// Tracks whether this food item has already been consumed by the player.
    /// </summary>
    [ObservableProperty]
    private bool _eaten;

    private ushort _points;
    
    /// <summary>
    /// Event triggered when the item is consumed, broadcasting the point value to listeners (e.g., GameContext).
    /// </summary>
    public event Action<ushort>? OnConsumed;

    private ushort Points
    {
        get => _points;
        set => _points = value;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Food"/> class.
    /// Food is walkable by both the player and ghosts by default.
    /// </summary>
    /// <param name="x">The X coordinate on the grid.</param>
    /// <param name="y">The Y coordinate on the grid.</param>
    /// <param name="points">The score value of this food item.</param>
    protected Food(byte x, byte y, ushort points) : base(x, y, true, true)
    {
        Eaten = false;
        Points = points;
    }
    
    /// <summary>
    /// Marks the food as eaten and triggers the <see cref="OnConsumed"/> event.
    /// Ensures the food can only be consumed once.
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