using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MadjohngConnectGame
{
    public partial class FormGameMenu : Form
    {
        int levelnumber = 1;
        int[,] panel = new int[8, 10];

        Bitmap[] bitmapTiles = new Bitmap[]
       {
            new Bitmap("tilesimages/01_cat.png"),
            new Bitmap("tilesimages/02_dog.png"),
            new Bitmap("tilesimages/03_rabbit.png"),
            new Bitmap("tilesimages/04_hamster.png"),
            new Bitmap("tilesimages/05_parrot.png"),
            new Bitmap("tilesimages/06_turtle.png"),
            new Bitmap("tilesimages/07_goldfish.png"),
            new Bitmap("tilesimages/08_mouse.png"),
            new Bitmap("tilesimages/09_piglet.png"),
            new Bitmap("tilesimages/10_chick.png")
       };

        int[,] field;
        int firstRow = -1, firstCol = -1;
        int pairsLeft = 10;
        int TimeInSeconds = 120;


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
        public FormGameMenu(int level = 1)
        {
            InitializeComponent();

                dataGridViewPanel.Rows.Add(8);
            buildPanel(panel, dataGridViewPanel);

            levelnumber = level;
            LoadLevel(levelnumber);
            CreateVisualField();
            ShowVisualField();
        }

        void LoadLevel(int level)
        {
            StreamReader fileLevels = new StreamReader($"Levels/Level{level}.txt");
            string[] temp = fileLevels.ReadLine().Split();
            int row = Convert.ToInt32(temp[0]);
            int col = Convert.ToInt32(temp[1]);
            field = new int[row, col];

            int[] fixedOrder = { 1, 5, 2, 8, 3, 10, 4, 6, 7, 9, 1, 3, 5, 2, 9, 4, 8, 7, 10, 6 };

            int idx = 0;
            for (int i = 0; i < field.GetLength(0); i++)
            {
                string line = fileLevels.ReadLine();
                for (int j = 0; j < field.GetLength(1); j++)
                {
                    if (line[j] == '1')
                        field[i, j] = fixedOrder[idx++];
                    else
                        field[i, j] = 0;
                }
            }
            fileLevels.Close();
        }

        void CreateVisualField()
        {
            dataGridViewPanel.Columns.Clear();
            dataGridViewPanel.Rows.Clear();

            int row = field.GetLength(0);
            int col = field.GetLength(1);

            for (int i = 0; i < col; i++)
            {
                DataGridViewImageColumn column = new DataGridViewImageColumn();
                column.ImageLayout = DataGridViewImageCellLayout.Stretch;
                column.DefaultCellStyle.NullValue = null;
                dataGridViewPanel.Columns.Add(column);
            }
            dataGridViewPanel.Rows.Add(row);
        }

        void ShowVisualField()
        {
            labelTimer.Text = "2:00";
            timerCounts.Start();
            for (int i = 0; i < field.GetLength(0); i++)
            {
                for (int j = 0; j < field.GetLength(1); j++)
                {
                    int x = j, y = i;
                    int tileId = field[i, j];

                    if (tileId == 0)
                        dataGridViewPanel[x, y].Value = null;
                    else
                        dataGridViewPanel[x, y].Value = bitmapTiles[tileId - 1];
                }
            }
            dataGridViewPanel.ClearSelection();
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

        private void timer1_Tick(object sender, EventArgs e)
        {
            TimeInSeconds--;

            int minutes = TimeInSeconds / 60;
            int seconds = TimeInSeconds % 60;
            labelTimer.Text = $"{minutes}:{seconds:D2}";

            if (TimeInSeconds <= 0)
            {
                timerCounts.Stop();
                FormLosePanel ThinkingToLong = new FormLosePanel();
                ThinkingToLong.Show();
                this.Close();
            }
       
        
        }

        private void buttonResetAgain_Click(object sender, EventArgs e)
        {
            timerCounts.Stop();

            firstRow = -1;
            firstCol = -1;
            pairsLeft = 10;

            TimeInSeconds = 120;
            labelTimer.Text = "2:00";

            LoadLevel(levelnumber);
            ShowVisualField();

            timerCounts.Start();
        }

        private void dataGridViewPanel_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            int row = e.RowIndex;
            int col = e.ColumnIndex;

            if (field[row, col] == 0 || !IsTileFree(row, col))
            {
                dataGridViewPanel.ClearSelection();
                return;
            }

            if (firstRow == -1)
            {
                firstRow = row;
                firstCol = col;
                dataGridViewPanel[col, row].Style.BackColor = Color.LightYellow;
                dataGridViewPanel.ClearSelection();
                return;
            }

            if (firstRow == row && firstCol == col)
            {
                dataGridViewPanel[firstCol, firstRow].Style.BackColor = Color.White;
                firstRow = -1;
                firstCol = -1;
                dataGridViewPanel.ClearSelection();
                return;
            }
            dataGridViewPanel[firstCol, firstRow].Style.BackColor = Color.White;

            if (field[firstRow, firstCol] == field[row, col])
            {
                field[firstRow, firstCol] = 0;
                field[row, col] = 0;

                dataGridViewPanel[firstCol, firstRow].Value = null;
                dataGridViewPanel[col, row].Value = null;

                pairsLeft--;
                if (pairsLeft <= 0)
                {
                    timerCounts.Stop();
                    FormWinPanel win = new FormWinPanel(levelnumber);
                    win.Show();
                    this.Close();
                    return;
                }
            }
            firstRow = -1;
            firstCol = -1;
            dataGridViewPanel.ClearSelection();
        }


        bool IsTileFree(int r, int c)
        {
            int rows = field.GetLength(0);
            int cols = field.GetLength(1);

            if (r == 0 || r == rows - 1 || c == 0 || c == cols - 1)
                return true;

            if (field[r - 1, c] == 0) return true;
            if (field[r + 1, c] == 0) return true;
            if (field[r, c - 1] == 0) return true;
            if (field[r, c + 1] == 0) return true;

            return false;
        }

        private void buttonSettingsAct_Click(object sender, EventArgs e)
        {
            FormSettingsMenu Settings = new FormSettingsMenu();
            Settings.Show();
            this.Close();
        }
    }
}
