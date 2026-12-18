using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MadjohngConnectGame
{
    public partial class FormLosePanel : Form
    {
        
        public FormLosePanel()
        {
            InitializeComponent();
          
        }

        private void buttonTryAgain_Click(object sender, EventArgs e)
        {
            FormGameMenu RestartGame = new FormGameMenu();
            RestartGame.Show();
            this.Close();
        }

        private void buttonBacknLVLS_Click(object sender, EventArgs e)
        {
            FormLevelsChapterOne FromLoseToLevels = new FormLevelsChapterOne();
            FromLoseToLevels.Show();
            this.Close();
        }

        private void buttonBacknHome_Click(object sender, EventArgs e)
        {
            FormMainMenu FromLoseToMainMenu = new FormMainMenu();
            FromLoseToMainMenu.Show();
            this.Close();
        }
    }
}
