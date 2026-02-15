using CommunityToolkit.Mvvm.ComponentModel;

namespace Pacman.Models.Board.Cells.Food;

/// <summary>
/// Represents the base class for all consumable items on the board.
/// </summary>
public abstract partial class Food : Cell
{
    [ObservableProperty]
    private bool _eaten;

    public Food(int x, int y) : base(x, y, true, true)
    {
        Eaten = false;
    }
}