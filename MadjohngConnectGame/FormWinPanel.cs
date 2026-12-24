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
    public partial class FormWinPanel : Form
    {
        int nextlevel = 2;
        public FormWinPanel(int passedlevel = 1)
        {
            InitializeComponent();
            nextlevel = passedlevel + 1;


        }

        private void buttonHomeAgn_Click(object sender, EventArgs e)
        {
            FormMainMenu FromLoseToMainMenu = new FormMainMenu();
            FromLoseToMainMenu.Show();
            this.Close();
        }

        private void buttonBackLevelsAgn_Click(object sender, EventArgs e)
        {
            FormLevelsChapterOne FromLoseToLevels = new FormLevelsChapterOne();
            FromLoseToLevels.Show();
            this.Close();
        }

        private void buttonContinuePlay_Click(object sender, EventArgs e)
        {
            if (nextlevel <= 10)
            {
                FormGameMenu game = new FormGameMenu(nextlevel);
                game.Show();
            }
            else
            {
                FormLevelsChapterOne levelsMenu = new FormLevelsChapterOne();
                levelsMenu.Show();
            }
            this.Close();
        }
    }
}
