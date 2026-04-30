namespace Othello.View
{
    partial class MainMenuForm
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
            titleLabel = new Label();
            newGameButton = new Button();
            loadGameButton = new Button();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            titleLabel.Location = new Point(100, 60);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(195, 54);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "OTHELLO";
            // 
            // newGameButton
            // 
            newGameButton.Font = new Font("Segoe UI", 12F);
            newGameButton.Location = new Point(130, 160);
            newGameButton.Name = "newGameButton";
            newGameButton.Size = new Size(150, 45);
            newGameButton.TabIndex = 1;
            newGameButton.Text = "New Game";
            newGameButton.Click += newGameButton_Click;
            // 
            // loadGameButton
            // 
            loadGameButton.Font = new Font("Segoe UI", 12F);
            loadGameButton.Location = new Point(130, 220);
            loadGameButton.Name = "loadGameButton";
            loadGameButton.Size = new Size(150, 45);
            loadGameButton.TabIndex = 2;
            loadGameButton.Text = "Load Game";
            loadGameButton.Click += loadGameButton_Click;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 350);
            Controls.Add(titleLabel);
            Controls.Add(newGameButton);
            Controls.Add(loadGameButton);
            Name = "MainMenuForm";
            Text = "Othello - Main Menu";
            Load += MainMenuForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Button newGameButton;
        private System.Windows.Forms.Button loadGameButton;
    }
}