using System.Collections.Generic;
using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Entities;
using Pacman.Models.Board.Cells.Entities.Ghosts;

namespace Pacman.Strategies.GhostsStates;

public class NormalState : IGhostState
{
    public void Update(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        ghost.DefaultStrategy.Move(ghost, logicalBoard, targetPlayer, allGhosts);
    }
}