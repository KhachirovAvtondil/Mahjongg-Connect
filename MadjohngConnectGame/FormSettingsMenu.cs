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
    public partial class FormSettingsMenu : Form
    {
        public FormSettingsMenu()
        {
            InitializeComponent();
        }

        private void buttonMussicSet_Click(object sender, EventArgs e)
        {
            
        }

        private void buttonVisualSoundSet_Click(object sender, EventArgs e)
        {

        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            FormMainMenu backtomainmenu = new FormMainMenu();
            backtomainmenu.Show();
            this.Close();
        }
    }
}
