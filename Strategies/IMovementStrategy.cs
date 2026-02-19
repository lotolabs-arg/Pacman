using System.Collections.Generic;
using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Entities;
using Pacman.Models.Board.Cells.Entities.Ghosts;

namespace Pacman.Strategies;

/// <summary>
/// Defines the contract for ghost movement behaviors using the Strategy pattern.
/// Allows dynamic assignment and switching of AI logic for ghosts at runtime.
/// </summary>
public interface IMovementStrategy
{
    void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts);    
}