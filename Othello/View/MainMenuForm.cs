using System;
using System.Drawing;
using System.Windows.Forms;

namespace Othello.View
{
    public partial class MainMenuForm : Form
    {
        public event EventHandler NewGameRequested;
        public event EventHandler LoadGameRequested;

        private Image backgroundImage;

        public MainMenuForm()
        {
            InitializeComponent();
            titleLabel.BackColor = Color.Transparent;
            newGameButton.BackColor = Color.Transparent;
            newGameButton.FlatStyle = FlatStyle.Flat;
            loadGameButton.BackColor = Color.Transparent;
            loadGameButton.FlatStyle = FlatStyle.Flat;
            LoadBackground();
        }

        private void LoadBackground()
        {
            try
            {
                string path = System.IO.Path.Combine(
                    System.IO.Path.GetDirectoryName(Application.ExecutablePath),
                    "background.png"
                );
                backgroundImage = Image.FromFile(path);
            }
            catch
            {
                backgroundImage = null;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (backgroundImage != null)
            {
                e.Graphics.DrawImage(backgroundImage, 0, 0, this.ClientSize.Width, this.ClientSize.Height);
            }
        }

        private void newGameButton_Click(object sender, EventArgs e)
        {
            NewGameRequested?.Invoke(this, EventArgs.Empty);
        }

        private void loadGameButton_Click(object sender, EventArgs e)
        {
            LoadGameRequested?.Invoke(this, EventArgs.Empty);
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {

        }
    }
}