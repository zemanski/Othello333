using Othello.Model;
using Othello.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Othello.Control
{
    internal class AppControl
    {
        private readonly GameDB db;
        private View.MainMenuForm mainMenu;

        public AppControl()
        {
            db = new GameDB("othello.db");
        }

        public void Run()
        {
            ShowMainMenu();
            Application.Run(mainMenu);
        }
        
        private void ShowMainMenu()
        {
            mainMenu = new View.MainMenuForm();
            mainMenu.NewGameRequested += (sender, e) => StartNewGame();
            mainMenu.LoadGameRequested += (sender, e) => ShowLoadDialog();
        }

        private void StartNewGame()
        {
            LaunchGame(new OGame());
        }

        private void ShowLoadDialog()
        {
            List<SavedGameInfo> saves = db.GetAllSaves();
            if (saves.Count == 0)
            {
                MessageBox.Show("No saved games found.", "Load Game", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            View.LoadGameForm loadForm = new View.LoadGameForm(saves);
            loadForm.GameSelected += (s, saveId) =>
            {
                loadForm.Close();
                OGame loaded = db.LoadGame(saveId);
                if (loaded != null)
                    LaunchGame(loaded);
            };
            loadForm.ShowDialog();
        }

        private void LaunchGame(OGame game)
        {
            View.GameForm gameForm = new View.GameForm();

            OControl controller = new OControl(game, gameForm, db);

            gameForm.LoadGame += (s, e) =>
            {
                List<SavedGameInfo> saves = db.GetAllSaves();
                if (saves.Count == 0)
                {
                    gameForm.ShowMessage("No saved games.");
                    return;
                }
                LoadGameForm loadForm = new LoadGameForm(saves);
                loadForm.GameSelected += (ls, saveID) =>
                {
                    loadForm.Close();
                    gameForm.RaiseLoadGame(saveID);
                };
                loadForm.ShowDialog();
            };

            gameForm.FormClosed += (s, e) =>
            {
                mainMenu.Show();
            };

            mainMenu.Hide();
            gameForm.Show();

            controller.Start();
        }
    }
}
