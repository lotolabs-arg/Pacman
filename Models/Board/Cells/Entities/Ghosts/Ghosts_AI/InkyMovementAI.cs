using System.Collections.Generic;
using System.Linq;
using Pacman.Models.Enums;

namespace Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;

/// <summary>
/// Implements cooperative ambush AI. 
/// Inky calculates his target tile by using Blinky's current position and projecting a vector past the player's current location.
/// </summary>
public class InkyMovementAI : BaseAI
{
    /// <inheritdoc/>
    public override void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        if (CheckHouse(ghost, logicalBoard))
        {
            return;
        } 
        
        Ghost? blinky = allGhosts.FirstOrDefault(g => g.Name == "Blinky");

        if (blinky == null) return;

        byte pivotX = targetPlayer.X;
        byte pivotY = targetPlayer.Y;
        
        switch (targetPlayer.CurrentDirection)
        {
            case Direction.Up: 
                pivotY -= 2; 
                break;
            case Direction.Down: 
                pivotY += 2; 
                break;
            case Direction.Left:
                pivotX -= 2; 
                break;
            case Direction.Right: 
                pivotX += 2;
                break;
        }

        byte vectorX = (byte)(pivotX - blinky.X);
        byte vectorY = (byte)(pivotY - blinky.Y);

        byte targetX = (byte)(blinky.X + (vectorX * 2));
        byte targetY = (byte)(blinky.Y + (vectorY * 2));

        ExecuteMovement(ghost, logicalBoard, targetX, targetY);
    }
}