using Othello.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Othello.Control
{
    internal class OControl
    {
        private OGame game;
        private readonly IGameView view;
        private readonly GameDB database;

        private MoveHandler moveHandler;
        private TurnManager turnManager;

        public OControl(OGame Game, IGameView View, GameDB Database)
        {
            game = Game;
            view = View;
            database = Database;

            moveHandler = new MoveHandler(game);
            turnManager = new TurnManager(game);

            view.CellClicked += OnCellClicked;
            view.NewGame += OnNewGame;
            view.Forfeit += OnForfeit;
            view.SaveGame += OnSaveGame;
            view.LoadGame += OnLoadGame;
        }

        public void Start()
        {
            Refresh();
        }

        private void OnCellClicked(object sender, CellClickedEA e)
        {
            bool applied = moveHandler.TryApplyMove(e.Row, e.Col);
            if (!applied) return;

            view.UpdateBoard(GetBoardStateArray());
            view.UpdateScores(game.GetBlackScore(), game.GetWhiteScore());

            TurnResult result = turnManager.TurnEval();

             switch (result.State)
            {
                case TurnState.Normal:
                    view.SetCurrentTurn(game.CurrentPlayer);
                    view.HighlightValidMoves(result.ValidMoves);
                    break;
                case TurnState.MustPass:
                    view.ShowPassNotification(result.passedPly);
                    view.SetCurrentTurn(game.CurrentPlayer);
                    view.HighlightValidMoves(result.ValidMoves);
                    break;
                case TurnState.GameOver:
                    CellState winner = game.GetWinner();
                    view.ShowGameOver(winner, game.GetBlackScore(), game.GetWhiteScore());
                    break;
            }
        }

        private void OnNewGame(object sender, EventArgs e)
        {
            game.ResetGame();
            moveHandler = new MoveHandler(game);
            turnManager = new TurnManager(game);
            Refresh();
        }

        private void OnForfeit(object sender, EventArgs e)
        {
            CellState winner = game.CurrentPlayer == CellState.Black ? CellState.White : CellState.Black;
            view.ShowGameOver(winner, game.GetBlackScore(), game.GetWhiteScore());
        }

        private void OnSaveGame(object sender, EventArgs e)
        {
            string saveName = $"Game {DateTime.Now:yyyy-MM-dd HH:mm}";
            string id = database.SaveGame(game, saveName);
            view.ShowMessage($"Game saved successfully (Save #{id}).");
        }

        private void OnLoadGame(object sender, LoadGameEA e)
        {
            OGame loaded = database.LoadGame(e.GameID);
            if (loaded == null)
            {
                view.ShowMessage($"No saved game found with ID {e.GameID}.");
                return;
            }

            game = loaded;
            moveHandler = new MoveHandler(game);
            turnManager = new TurnManager(game);
            Refresh();
            view.ShowMessage("Game loaded successfully.");
        }

        private void Refresh()
        {
            view.UpdateBoard(GetBoardStateArray());
            view.UpdateScores(game.GetBlackScore(), game.GetWhiteScore());
            view.SetCurrentTurn(game.CurrentPlayer);
            view.HighlightValidMoves(game.Board.GetMoves(game.CurrentPlayer));
        }

        private CellState[,] GetBoardStateArray()
        {
            CellState[,] state = new CellState[8, 8];
            for (int i =0; i < 8; ++i)
            {
                for (int j=0;j<8;++j)
                {
                    state[i,j]=game.Board.GetCellState(i,j);
                }
            }
            return state;
        }

        public List<SavedGameInfo> GetSavedGames()
        {
            return database.GetAllSaves();
        }

        public void DeleteSave(int saveID)
        {
            database.DeleteSave(saveID);
        }
    }
}
