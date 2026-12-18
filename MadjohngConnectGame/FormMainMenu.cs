using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MadjohngConnectGame
{
    public partial class FormMainMenu : Form
    {
        public FormMainMenu()
        {
            InitializeComponent();
        }

        private void buttonLevels_Click(object sender, EventArgs e)
        {
            FormLevelsChapterOne Levels = new FormLevelsChapterOne();
            Levels.Show();
            this.Hide();
        }

        private void buttonSettings_Click(object sender, EventArgs e)
        {
            FormSettingsMenu cometosettings = new FormSettingsMenu();
            cometosettings.Show();
            this.Hide();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
           Application.Exit();
        }

        private void buttonNewGameOrContinue_Click(object sender, EventArgs e)
        {
            FormGameMenu startgame = new FormGameMenu();
            startgame.Show();
            this.Hide();
        }
    }
}
