using Othello.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Othello.Control
{       
    public class CellClickedEA : EventArgs
    {
        public int Row { get; }
        public int Col { get; }
        public CellClickedEA(int row, int col) { Row = row; Col = col; }
    }

    public class LoadGameEA : EventArgs
    {
        public string GameID { get; }
        public LoadGameEA(string saveID) { GameID = saveID; }
    }

    internal interface IGameView
    {
        event EventHandler<CellClickedEA> CellClicked;
        event EventHandler<LoadGameEA> LoadGame;
        event EventHandler NewGame;
        event EventHandler Forfeit;
        event EventHandler SaveGame;

        void UpdateBoard(CellState[,] boardState);
        void HighlightValidMoves(List<int> posMoves);   // indexed: row*8+col
        void UpdateScores(int blackScore, int whiteScore);
        void SetCurrentTurn(CellState currentPly);
        void ShowPassNotification(CellState passedPly);
        void ShowGameOver(CellState winner, int blackScore, int whiteScore);
        void ShowSavedGames(List<SavedGameInfo> savedGames);
        void ShowMessage(string message);
    }
}
