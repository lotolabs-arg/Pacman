using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using Pacman.Factories;
using Pacman.Models.Board;
using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Food;

namespace Pacman.ViewModels;

/// <summary>
/// Manages the game board state and prepares visual data for rendering.
/// Parses the game map layout and creates observable GridItemViewModel objects
/// that represent each cell on the board.
/// </summary>
public partial class GameViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<GridItemViewModel> _boardItems;

    private const int TileSize = 16;

    /// <summary>
    /// Initializes the GameViewModel and sets up the game board.
    /// </summary>
    public GameViewModel()
    {
        BoardItems = new ObservableCollection<GridItemViewModel>();
        InitializeBoard();
    }

    /// <summary>
    /// Parses the game map layout using BoardFactory and populates BoardItems.
    /// Each cell type (Wall, Pellet, Empty, etc.) is converted to a GridItemViewModel
    /// with appropriate color and positioning.
    /// Private because it's only called during initialization.
    /// </summary>
    private void InitializeBoard()
    {
        Cell[,] board = BoardFactory.CreateBoard(GameMap.Layout);
        int rows = board.GetLength(0);
        int cols = board.GetLength(1);

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                Cell cell = board[y, x];
                IBrush color = GetColorForCell(cell);
                
                GridItemViewModel item = new GridItemViewModel(
                    x * TileSize,
                    y * TileSize,
                    TileSize,
                    TileSize,
                    color
                );
                
                BoardItems.Add(item);
            }
        }
    }

    /// <summary>
    /// Determines the visual color for each cell type.
    /// Used to render the static board layout.
    /// Private because it's only called from InitializeBoard.
    /// </summary>
    /// <param name="cell">The cell model to get the color for.</param>
    /// <returns>An IBrush color matching the cell type.</returns>
    private IBrush GetColorForCell(Cell cell)
    {
        return cell switch
        {
            Wall => Brushes.Blue,
            Pellet => Brushes.White,
            SuperPellet => Brushes.Yellow,
            GhostGate => Brushes.HotPink,
            Empty => Brushes.Black,
            _ => Brushes.Black
        };
    }
}