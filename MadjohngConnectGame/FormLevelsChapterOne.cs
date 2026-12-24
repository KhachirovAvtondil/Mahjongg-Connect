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
    public partial class FormLevelsChapterOne : Form
    {
        public FormLevelsChapterOne()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormLevelsChapterTwo nextlevles = new FormLevelsChapterTwo();
            nextlevles.Show();
            this.Close();  
            
        }

        private void buttonBackMainMenu_Click(object sender, EventArgs e)
        {
            FormMainMenu Backtomenu = new FormMainMenu();
            Backtomenu.Show();
            this.Close();
           
        }

        private void buttonLVL1_Click(object sender, EventArgs e)
        {
            FormGameMenu game = new FormGameMenu(1); 
            game.Show();
            this.Close();
        }

        private void buttonLVL2_Click(object sender, EventArgs e)
        {
            FormGameMenu game = new FormGameMenu(2);
            game.Show();
            this.Close();
        }
    }
}
