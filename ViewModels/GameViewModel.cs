using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using Pacman.Factories;
using Pacman.Models.Board;
using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Food;

namespace Pacman.ViewModels;

/// <summary>
/// Manages the game board state and prepares the visual data collection for the UI.
/// </summary>
public partial class GameViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<GridItemViewModel> _boardItems;

    private const int TileSize = 16;

    public GameViewModel()
    {
        BoardItems = new ObservableCollection<GridItemViewModel>();
        InitializeBoard();
    }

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