namespace Othello.View
{
    partial class LoadGameForm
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
            savesListBox = new ListBox();
            loadButton = new Button();
            cancelButton = new Button();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            titleLabel.Location = new Point(110, 20);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(227, 30);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Select a Saved Game";
            // 
            // savesListBox
            // 
            savesListBox.Font = new Font("Segoe UI", 10F);
            savesListBox.ItemHeight = 23;
            savesListBox.Location = new Point(30, 60);
            savesListBox.Name = "savesListBox";
            savesListBox.Size = new Size(320, 188);
            savesListBox.TabIndex = 0;
            // 
            // loadButton
            // 
            loadButton.Font = new Font("Segoe UI", 10F);
            loadButton.Location = new Point(80, 280);
            loadButton.Name = "loadButton";
            loadButton.Size = new Size(100, 35);
            loadButton.TabIndex = 1;
            loadButton.Text = "Load";
            loadButton.Click += loadButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Font = new Font("Segoe UI", 10F);
            cancelButton.Location = new Point(200, 280);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(100, 35);
            cancelButton.TabIndex = 2;
            cancelButton.Text = "Cancel";
            cancelButton.Click += cancelButton_Click;
            // 
            // LoadGameForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 340);
            Controls.Add(titleLabel);
            Controls.Add(savesListBox);
            Controls.Add(loadButton);
            Controls.Add(cancelButton);
            Name = "LoadGameForm";
            Text = "Load Game";
            Load += LoadGameForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.ListBox savesListBox;
        private System.Windows.Forms.Button loadButton;
        private System.Windows.Forms.Button cancelButton;
    }
}