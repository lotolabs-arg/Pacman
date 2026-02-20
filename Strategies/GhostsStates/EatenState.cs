using System;
using System.Collections.Generic;
using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Entities;
using Pacman.Models.Board.Cells.Entities.Ghosts;
using Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;

namespace Pacman.Strategies.GhostsStates;

/// <summary>
/// Represents the state of a ghost immediately after being eaten by the player.
/// The ghost (reduced to eyes) must return to the center spawn house before reverting to normal behavior.
/// </summary>
public class EatenState : BaseAI, IGhostState
{
    /// <summary>
    /// Forces the ghost to navigate directly back to the spawn house.
    /// Once the ghost reaches the spawn area, it transitions back to the NormalState.
    /// </summary>
    /// <param name="ghost">The ghost entity operating under this state.</param>
    /// <param name="logicalBoard">The current layout of the game board.</param>
    /// <param name="targetPlayer">The player entity.</param>
    /// <param name="allGhosts">A collection of all ghosts on the board.</param>
    public void Update(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        byte homeX = 14; 
        byte homeY = 14;

        if (Math.Abs(ghost.X - homeX) <= 1 && Math.Abs(ghost.Y - homeY) <= 1)
        {
            ghost.ChangeState(new NormalState());
            return;
        }

        ExecuteMovement(ghost, logicalBoard, homeX, homeY);
    }

    /// <inheritdoc/>
    public override void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts) { }
}