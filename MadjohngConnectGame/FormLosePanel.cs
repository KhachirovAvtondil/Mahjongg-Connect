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
    public partial class FormLosePanel : Form
    {
        public FormLosePanel()
        {
            InitializeComponent();
        }

        private void buttonTryAgain_Click(object sender, EventArgs e)
        {
            FormGameMenu Attempt = new FormGameMenu();
            Attempt.ShowDialog();
            this.Close();
        }
    }
}
