namespace Othello.View
{
    partial class GameForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            boardPanel = new Panel();
            blackScoreLabel = new Label();
            whiteScoreLabel = new Label();
            turnLabel = new Label();
            newGameButton = new Button();
            forfeitButton = new Button();
            saveButton = new Button();
            SuspendLayout();
            // 
            // boardPanel
            // 
            boardPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            boardPanel.BackColor = Color.DarkGreen;
            boardPanel.Location = new Point(18, 15);
            boardPanel.Margin = new Padding(3, 2, 3, 2);
            boardPanel.Name = "boardPanel";
            boardPanel.Size = new Size(400, 400);
            boardPanel.TabIndex = 0;
            // 
            // blackScoreLabel
            // 
            blackScoreLabel.AutoSize = true;
            blackScoreLabel.Font = new Font("Segoe UI", 11F);
            blackScoreLabel.Location = new Point(447, 30);
            blackScoreLabel.Name = "blackScoreLabel";
            blackScoreLabel.Size = new Size(59, 20);
            blackScoreLabel.TabIndex = 1;
            blackScoreLabel.Text = "Black: 2";
            // 
            // whiteScoreLabel
            // 
            whiteScoreLabel.AutoSize = true;
            whiteScoreLabel.Font = new Font("Segoe UI", 11F);
            whiteScoreLabel.Location = new Point(447, 56);
            whiteScoreLabel.Name = "whiteScoreLabel";
            whiteScoreLabel.Size = new Size(63, 20);
            whiteScoreLabel.TabIndex = 2;
            whiteScoreLabel.Text = "White: 2";
            // 
            // turnLabel
            // 
            turnLabel.AutoSize = true;
            turnLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            turnLabel.Location = new Point(447, 90);
            turnLabel.Name = "turnLabel";
            turnLabel.Size = new Size(86, 20);
            turnLabel.TabIndex = 3;
            turnLabel.Text = "Turn: Black";
            // 
            // newGameButton
            // 
            newGameButton.Location = new Point(447, 150);
            newGameButton.Margin = new Padding(3, 2, 3, 2);
            newGameButton.Name = "newGameButton";
            newGameButton.Size = new Size(96, 26);
            newGameButton.TabIndex = 4;
            newGameButton.Text = "New Game";
            newGameButton.Click += newGameButton_Click;
            // 
            // forfeitButton
            // 
            forfeitButton.Location = new Point(447, 184);
            forfeitButton.Margin = new Padding(3, 2, 3, 2);
            forfeitButton.Name = "forfeitButton";
            forfeitButton.Size = new Size(96, 26);
            forfeitButton.TabIndex = 5;
            forfeitButton.Text = "Forfeit";
            forfeitButton.Click += forfeitButton_Click;
            // 
            // saveButton
            // 
            saveButton.Location = new Point(447, 218);
            saveButton.Margin = new Padding(3, 2, 3, 2);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(96, 26);
            saveButton.TabIndex = 6;
            saveButton.Text = "Save Game";
            saveButton.Click += saveButton_Click;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(660, 474);
            Controls.Add(boardPanel);
            Controls.Add(blackScoreLabel);
            Controls.Add(whiteScoreLabel);
            Controls.Add(turnLabel);
            Controls.Add(newGameButton);
            Controls.Add(forfeitButton);
            Controls.Add(saveButton);
            Margin = new Padding(3, 2, 3, 2);
            Name = "GameForm";
            Text = "Othello";
            Load += GameForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel boardPanel;
        private System.Windows.Forms.Label blackScoreLabel;
        private System.Windows.Forms.Label whiteScoreLabel;
        private System.Windows.Forms.Label turnLabel;
        private System.Windows.Forms.Button newGameButton;
        private System.Windows.Forms.Button forfeitButton;
        private System.Windows.Forms.Button saveButton;
    }
}