using Othello.Control;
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
    public partial class LoadGameForm : Form
    {
        public event EventHandler<string> GameSelected;

        private readonly List<SavedGameInfo> saves;

        public LoadGameForm(List<SavedGameInfo> Saves)
        {
            InitializeComponent();
            saves = Saves;
            PopulateList();
        }

        private void PopulateList()
        {
            savesListBox.Items.Clear();
            foreach (var save in saves)
            {
                savesListBox.Items.Add(save.SaveName);
            }
        }

        private void loadButton_Click(object sender, EventArgs e)
        {
            int index = savesListBox.SelectedIndex;
            if (index < 0)
            {
                MessageBox.Show("Please select a saved game.", "Load Game", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string saveId = saves[index].SaveID;
            GameSelected?.Invoke(this, saveId);
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadGameForm_Load(object sender, EventArgs e)
        {

        }
    }
}
