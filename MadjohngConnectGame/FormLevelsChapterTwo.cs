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
    public partial class FormLevelsChapterTwo : Form
    {
        public FormLevelsChapterTwo()
        {
            InitializeComponent();
        }

        private void buttonArrowLeft_Click(object sender, EventArgs e)
        {
            FormLevelsChapterOne backlevels = new FormLevelsChapterOne();
            backlevels.Show();
           this.Close();
           
        }
    }
}
