using System.Collections.Generic;
using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Entities;
using Pacman.Models.Board.Cells.Entities.Ghosts;

namespace Pacman.Strategies.GhostsStates;

/// <summary>
/// Represents the default behavior state of a ghost.
/// In this state, the ghost relies on its primary assigned AI strategy (e.g., tracking, ambushing) to move.
/// </summary>
public class NormalState : IGhostState
{
    /// <inheritdoc/>
    public void Update(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        ghost.DefaultStrategy.Move(ghost, logicalBoard, targetPlayer, allGhosts);
    }
}