using System;
using System.Collections.Generic;
using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Entities;
using Pacman.Models.Board.Cells.Entities.Ghosts;
using Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;

namespace Pacman.Strategies.GhostsStates;

/// <summary>
/// Represents the vulnerable state of a ghost, triggered when the player consumes a Super Pellet.
/// In this state, ghosts move erratically and can be eaten by the player for bonus points.
/// </summary>
public class FrightenedState : BaseAI, IGhostState
{
    private ushort _ticks = 0;
    
    /// <summary>
    /// The number of game ticks this state lasts before reverting to NormalState.
    /// </summary>
    private const ushort Duration = 50;
    private static readonly Random Rnd = new();

    /// <summary>
    /// Updates the frightened state timer and forces erratic, randomized movement.
    /// Automatically transitions the ghost back to NormalState when the duration expires.
    /// </summary>
    /// <param name="ghost">The ghost entity operating under this state.</param>
    /// <param name="logicalBoard">The current layout of the game board.</param>
    /// <param name="targetPlayer">The player entity.</param>
    /// <param name="allGhosts">A collection of all ghosts on the board.</param>
    public void Update(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        _ticks++;
        if (_ticks >= Duration)
        {
            ghost.ChangeState(new NormalState());
            return;
        }

        ExecuteMovement(ghost, logicalBoard, (byte)Rnd.Next(0, 28), (byte)Rnd.Next(0, 31));
    }

    /// <inheritdoc/>
    public override void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts) { }
}