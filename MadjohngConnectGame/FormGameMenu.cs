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
    public partial class FormGameMenu : Form
    {
        int[,] panel = new int[8, 10];

        Bitmap[] bitmapTiles = new Bitmap[]
       {
            new Bitmap("images/01_cat.png"),
            new Bitmap("images/02_dog.png"),
            new Bitmap("images/03_rabbit.png"),
            new Bitmap("images/04_hamster.png"),
            new Bitmap("images/05_parrot.png"),
            new Bitmap("images/06_turtle.png"),
            new Bitmap("images/07_goldfish.png"),
            new Bitmap("images/08_mouse.png"),
            new Bitmap("images/09_piglet.png"),
            new Bitmap("images/10_chick.png")
       };

        int[,] field;
        int firstRow = -1, firstCol = -1;
        int pairsLeft = 10;


        void buildPanel(int[,] m, DataGridView grid)
        {
            for (int row = 0; row < m.GetLength(0); row++)
            {
                for (int col = 0; col < m.GetLength(1); col++)
                {
                    // Обращение к конкретной клетке сетки:
                    grid.Rows[row].Cells[col].Value = null;
                }
            }
        }
        public FormGameMenu()
        {
            InitializeComponent();
            dataGridViewPanel.Rows.Add(8);
            buildPanel(panel, dataGridViewPanel);

            LoadLevel(1);
            CreateVisualField();
            ShowVisualField();
        }

        private void FormGameMenu_Load(object sender, EventArgs e)
        {

        }

        private void buttonBackToLevels_Click(object sender, EventArgs e)
        {
            FormLevelsChapterOne LVLcheck = new FormLevelsChapterOne();
            LVLcheck.Show();
            this.Close();
        }

        private void buttonBackHome_Click(object sender, EventArgs e)
        {
            FormMainMenu Home = new FormMainMenu();
            Home.Show();
            this.Close();
        }

        private void buttonSettingsAct_Click(object sender, EventArgs e)
        {
            FormSettingsMenu Settings = new FormSettingsMenu();
            Settings.Show();
            this.Close();
        }
    }
}
