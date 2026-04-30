using Othello.Control;
using Othello.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Othello.View
{
    public partial class GameForm : Form, IGameView
    {
        // Events the Controller listens to
        public event EventHandler<CellClickedEA> CellClicked;
        public event EventHandler NewGame;
        public event EventHandler Forfeit;
        public event EventHandler SaveGame;
        public event EventHandler<LoadGameEA> LoadGame;

        // Board drawing constants
        private const int CellSize = 50;
        private const int BoardSize = 8;

        // Current board state (set by Controller)
        private CellState[,] boardState = new CellState[8, 8];
        private List<int> validMoves = new List<int>();

        public GameForm()
        {
            InitializeComponent();

            // Set up the board panel for custom drawing
            boardPanel.Paint += BoardPanel_Paint;
            boardPanel.MouseClick += BoardPanel_MouseClick;
        }

        // -------------------------------------------------------
        // IGameView interface implementations
        // -------------------------------------------------------

        public void UpdateBoard(CellState[,] state)
        {
            boardState = state;
            boardPanel.Invalidate(); // triggers repaint
        }

        public void HighlightValidMoves(List<int> posMoves)
        {
            validMoves = posMoves;
            boardPanel.Invalidate();
        }

        public void UpdateScores(int blackScore, int whiteScore)
        {
            blackScoreLabel.Text = $"Black: {blackScore}";
            whiteScoreLabel.Text = $"White: {whiteScore}";
        }

        public void SetCurrentTurn(CellState currentPly)
        {
            turnLabel.Text = $"Turn: {currentPly}";
        }

        public void ShowPassNotification(CellState passedPly)
        {
            MessageBox.Show($"{passedPly} has no valid moves — turn passed!", "Pass", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void ShowGameOver(CellState winner, int blackScore, int whiteScore)
        {
            string msg = winner == CellState.Empty
                ? $"It's a draw! Black: {blackScore}  White: {whiteScore}"
                : $"{winner} wins!\n\nBlack: {blackScore}  White: {whiteScore}";

            MessageBox.Show(msg, "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void ShowSavedGames(List<SavedGameInfo> savedGames)
        {
            // Handled via LoadGameForm — nothing needed here
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message, "Othello", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void RaiseLoadGame(string saveId)
        {
            LoadGame?.Invoke(this, new LoadGameEA(saveId));
        }

        // -------------------------------------------------------
        // Board Drawing
        // -------------------------------------------------------

        private void BoardPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    int x = col * CellSize;
                    int y = row * CellSize;

                    // Draw cell background
                    g.FillRectangle(Brushes.DarkGreen, x, y, CellSize, CellSize);
                    g.DrawRectangle(Pens.Black, x, y, CellSize, CellSize);

                    // Draw piece if present
                    CellState state = boardState[row, col];
                    if (state == CellState.Black)
                    {
                        DrawPiece(g, x, y, Color.Black);
                    }
                    else if (state == CellState.White)
                    {
                        DrawPiece(g, x, y, Color.White);
                    }

                    // Highlight valid moves with a small dot
                    int index = row * 8 + col;
                    if (validMoves.Contains(index))
                    {
                        int dotSize = 12;
                        int offset = (CellSize - dotSize) / 2;
                        g.FillEllipse(Brushes.Yellow, x + offset, y + offset, dotSize, dotSize);
                    }
                }
            }
        }

        private void DrawPiece(Graphics g, int x, int y, Color color)
        {
            int margin = 5;
            using (Brush brush = new SolidBrush(color))
            {
                g.FillEllipse(brush, x + margin, y + margin, CellSize - margin * 2, CellSize - margin * 2);
            }
            g.DrawEllipse(Pens.Gray, x + margin, y + margin, CellSize - margin * 2, CellSize - margin * 2);
        }

        // -------------------------------------------------------
        // Mouse Click → CellClicked event
        // -------------------------------------------------------

        private void BoardPanel_MouseClick(object sender, MouseEventArgs e)
        {
            int col = e.X / CellSize;
            int row = e.Y / CellSize;

            if (row >= 0 && row < BoardSize && col >= 0 && col < BoardSize)
            {
                CellClicked?.Invoke(this, new CellClickedEA(row, col));
            }
        }

        // -------------------------------------------------------
        // Button click handlers (wired up in Designer)
        // -------------------------------------------------------

        private void newGameButton_Click(object sender, EventArgs e)
        {
            NewGame?.Invoke(this, EventArgs.Empty);
        }

        private void forfeitButton_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to forfeit?", "Forfeit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
                Forfeit?.Invoke(this, EventArgs.Empty);
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            SaveGame?.Invoke(this, EventArgs.Empty);
        }

        private void GameForm_Load(object sender, EventArgs e)
        {

        }
    }
}
