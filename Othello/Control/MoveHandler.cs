using Othello.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Othello.Control
{
    internal class MoveHandler
    {
        private readonly OGame game;

        public MoveHandler(OGame Game)
        {
            game = Game;
        }

        public bool TryApplyMove(int row, int col)
        {
            return game.PlayMove(row, col);
        }
    }
}
