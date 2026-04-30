using Othello.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Othello.Control
{
    public enum TurnState
    {
        Normal,
        MustPass,
        GameOver
    }

    public class TurnResult
    {
        public TurnState State { get; set; }
        public CellState passedPly { get; set; }
        public List<int> ValidMoves { get; set; }
    }

    internal class TurnManager
    {
        private readonly OGame game;

        public TurnManager(OGame Game)
        {
            game = Game;
        }

        public TurnResult TurnEval()
        {
            if (game.IsGameOver()) return new TurnResult { State = TurnState.GameOver };
            List<int> validMoves = game.Board.GetMoves(game.CurrentPlayer);
            if (validMoves.Count > 0) return new TurnResult { State = TurnState.Normal, ValidMoves = validMoves };
            return new TurnResult { State = TurnState.GameOver };
        }
    }
}
