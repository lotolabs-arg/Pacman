using System.Collections.Generic;
using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Entities;
using Pacman.Models.Board.Cells.Entities.Ghosts;

namespace Pacman.Strategies;

/// <summary>
/// Defines the contract for ghost movement behaviors using the Strategy pattern.
/// Allows dynamic assignment and switching of AI pathfinding logic for ghosts at runtime.
/// </summary>
public interface IMovementStrategy
{
    /// <summary>
    /// Calculates and executes the next movement step for a ghost.
    /// </summary>
    /// <param name="ghost">The ghost entity to move.</param>
    /// <param name="logicalBoard">The current layout of the game board.</param>
    /// <param name="targetPlayer">The player entity, used as a reference point for tracking or ambushing.</param>
    /// <param name="allGhosts">A collection of all ghosts, required by complex AI calculations (e.g., Inky).</param>
    void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts);    
}