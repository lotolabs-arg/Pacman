using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Entities;
using Pacman.Models.Board.Cells.Entities.Ghosts;
using Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;
using Pacman.Models.Board.Cells.Food;

namespace Pacman.Factories;

/// <summary>
/// Implements the Factory Method pattern to instantiate the game board based on a text layout.
/// </summary>
public static class BoardFactory
{
    /// <summary>
    /// Parses a string array and generates a 2D grid of strongly-typed Cell objects.
    /// Unrecognized characters are defaulted to Empty cells.
    /// </summary>
    /// <param name="mapLayout">An array of strings where each character represents a specific cell type.</param>
    /// <returns>A populated 2D array of Cell objects representing the initial game state.</returns>
    public static Cell[,] CreateBoard(string[] mapLayout)
    {
        byte rows = (byte) mapLayout.Length;
        byte cols = (byte) mapLayout[0].Length;
        Cell[,] board = new Cell[rows, cols];

        for (byte y = 0; y < rows; y++)
        {
            for (byte x = 0; x < cols; x++)
            {
                char character = x < mapLayout[y].Length ? mapLayout[y][x] : ' ';
                
                board[y, x] = character switch
                {
                    '#' => new Wall(x, y),
                    '.' => new Pellet(x, y),
                    'O' => new SuperPellet(x, y),
                    '-' => new GhostGate(x, y),
                    'P' => new Player(x, y),
                    
                    ' ' => new Empty(x, y),
                    
                    'B' => new Ghost(x, y, "Blinky", new BlinkyMovementAI()),
                    'K' => new Ghost(x, y, "Pinky", new PinkyMovementAI()),
                    'I' => new Ghost(x, y, "Inky", new InkyMovementAI()),
                    'C' => new Ghost(x, y, "Clyde", new ClydeMovementAI()),                    
                    _ => new Empty(x, y)
                };
            }
        }

        return board;
    }
}