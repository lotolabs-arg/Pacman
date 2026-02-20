using System.Collections.Generic;
using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Entities;
using Pacman.Models.Board.Cells.Entities.Ghosts;

namespace Pacman.Strategies.GhostsStates;

/// <summary>
/// Defines the contract for the State pattern applied to ghost behavior.
/// Represents the distinct behavioral modes a ghost can assume (e.g., Normal, Frightened, Eaten).
/// </summary>
public interface IGhostState
{
    /// <summary>
    /// Executes the state-specific behavior and determines if a state transition is necessary.
    /// </summary>
    /// <param name="ghost">The ghost entity operating under this state.</param>
    /// <param name="logicalBoard">The current layout of the game board.</param>
    /// <param name="targetPlayer">The player entity.</param>
    /// <param name="allGhosts">A collection of all ghosts on the board.</param>
    void Update(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts);
}