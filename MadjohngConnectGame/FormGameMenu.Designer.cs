namespace MadjohngConnectGame
{
    partial class FormGameMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridViewPanel = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonBackToLevels = new System.Windows.Forms.Button();
            this.buttonBackHome = new System.Windows.Forms.Button();
            this.buttonSettingsAct = new System.Windows.Forms.Button();
            this.labelLVLCount = new System.Windows.Forms.Label();
            this.labelTimer = new System.Windows.Forms.Label();
            this.buttonResetAgain = new System.Windows.Forms.Button();
            this.buttonRandomize = new System.Windows.Forms.Button();
            this.timerCounts = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPanel)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewPanel
            // 
            this.dataGridViewPanel.AllowUserToAddRows = false;
            this.dataGridViewPanel.AllowUserToDeleteRows = false;
            this.dataGridViewPanel.AllowUserToResizeColumns = false;
            this.dataGridViewPanel.AllowUserToResizeRows = false;
            this.dataGridViewPanel.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPanel.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPanel.ColumnHeadersVisible = false;
            this.dataGridViewPanel.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7,
            this.Column8,
            this.Column9,
            this.Column10});
            this.dataGridViewPanel.Location = new System.Drawing.Point(25, 91);
            this.dataGridViewPanel.MultiSelect = false;
            this.dataGridViewPanel.Name = "dataGridViewPanel";
            this.dataGridViewPanel.ReadOnly = true;
            this.dataGridViewPanel.RowHeadersVisible = false;
            this.dataGridViewPanel.RowHeadersWidth = 40;
            this.dataGridViewPanel.RowTemplate.Height = 50;
            this.dataGridViewPanel.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dataGridViewPanel.Size = new System.Drawing.Size(735, 400);
            this.dataGridViewPanel.TabIndex = 0;
            this.dataGridViewPanel.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewPanel_CellClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Column1";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Column2";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Column3";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Column4";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Column5";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Column6";
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "Column7";
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "Column8";
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            // 
            // Column9
            // 
            this.Column9.HeaderText = "Column9";
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            // 
            // Column10
            // 
            this.Column10.HeaderText = "Column10";
            this.Column10.Name = "Column10";
            this.Column10.ReadOnly = true;
            // 
            // buttonBackToLevels
            // 
            this.buttonBackToLevels.BackColor = System.Drawing.Color.Transparent;
            this.buttonBackToLevels.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_back_curved;
            this.buttonBackToLevels.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonBackToLevels.Location = new System.Drawing.Point(12, 12);
            this.buttonBackToLevels.Name = "buttonBackToLevels";
            this.buttonBackToLevels.Size = new System.Drawing.Size(44, 38);
            this.buttonBackToLevels.TabIndex = 1;
            this.buttonBackToLevels.UseVisualStyleBackColor = false;
            this.buttonBackToLevels.Click += new System.EventHandler(this.buttonBackToLevels_Click);
            // 
            // buttonBackHome
            // 
            this.buttonBackHome.BackColor = System.Drawing.Color.Transparent;
            this.buttonBackHome.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_home;
            this.buttonBackHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonBackHome.Location = new System.Drawing.Point(62, 12);
            this.buttonBackHome.Name = "buttonBackHome";
            this.buttonBackHome.Size = new System.Drawing.Size(39, 38);
            this.buttonBackHome.TabIndex = 2;
            this.buttonBackHome.UseVisualStyleBackColor = false;
            this.buttonBackHome.Click += new System.EventHandler(this.buttonBackHome_Click);
            // 
            // buttonSettingsAct
            // 
            this.buttonSettingsAct.BackColor = System.Drawing.Color.Transparent;
            this.buttonSettingsAct.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_settings_gear;
            this.buttonSettingsAct.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonSettingsAct.Location = new System.Drawing.Point(107, 12);
            this.buttonSettingsAct.Name = "buttonSettingsAct";
            this.buttonSettingsAct.Size = new System.Drawing.Size(36, 38);
            this.buttonSettingsAct.TabIndex = 3;
            this.buttonSettingsAct.UseVisualStyleBackColor = false;
            this.buttonSettingsAct.Click += new System.EventHandler(this.buttonSettingsAct_Click);
            // 
            // labelLVLCount
            // 
            this.labelLVLCount.AutoSize = true;
            this.labelLVLCount.BackColor = System.Drawing.Color.Transparent;
            this.labelLVLCount.Font = new System.Drawing.Font("Segoe Print", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelLVLCount.Location = new System.Drawing.Point(310, 9);
            this.labelLVLCount.Name = "labelLVLCount";
            this.labelLVLCount.Size = new System.Drawing.Size(144, 33);
            this.labelLVLCount.TabIndex = 4;
            this.labelLVLCount.Text = "УРОВЕНЬ: 1";
            // 
            // labelTimer
            // 
            this.labelTimer.AutoSize = true;
            this.labelTimer.BackColor = System.Drawing.Color.Transparent;
            this.labelTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTimer.Location = new System.Drawing.Point(332, 42);
            this.labelTimer.Name = "labelTimer";
            this.labelTimer.Size = new System.Drawing.Size(80, 37);
            this.labelTimer.TabIndex = 5;
            this.labelTimer.Text = "0:00";
            // 
            // buttonResetAgain
            // 
            this.buttonResetAgain.BackColor = System.Drawing.Color.Transparent;
            this.buttonResetAgain.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_end_panel;
            this.buttonResetAgain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonResetAgain.Font = new System.Drawing.Font("Segoe Print", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonResetAgain.Location = new System.Drawing.Point(12, 513);
            this.buttonResetAgain.Name = "buttonResetAgain";
            this.buttonResetAgain.Size = new System.Drawing.Size(127, 36);
            this.buttonResetAgain.TabIndex = 6;
            this.buttonResetAgain.Text = "Начать сначала";
            this.buttonResetAgain.UseVisualStyleBackColor = false;
            this.buttonResetAgain.Click += new System.EventHandler(this.buttonResetAgain_Click);
            // 
            // buttonRandomize
            // 
            this.buttonRandomize.BackColor = System.Drawing.Color.Transparent;
            this.buttonRandomize.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_end_panel;
            this.buttonRandomize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonRandomize.Font = new System.Drawing.Font("Segoe Print", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonRandomize.Location = new System.Drawing.Point(614, 513);
            this.buttonRandomize.Name = "buttonRandomize";
            this.buttonRandomize.Size = new System.Drawing.Size(136, 35);
            this.buttonRandomize.TabIndex = 7;
            this.buttonRandomize.Text = "Перемешать";
            this.buttonRandomize.UseVisualStyleBackColor = false;
            // 
            // timerCounts
            // 
            this.timerCounts.Interval = 1000;
            this.timerCounts.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // FormGameMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.soft_paws_wallpaper_bg;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.buttonRandomize);
            this.Controls.Add(this.buttonResetAgain);
            this.Controls.Add(this.labelTimer);
            this.Controls.Add(this.labelLVLCount);
            this.Controls.Add(this.buttonSettingsAct);
            this.Controls.Add(this.buttonBackHome);
            this.Controls.Add(this.buttonBackToLevels);
            this.Controls.Add(this.dataGridViewPanel);
            this.DoubleBuffered = true;
            this.Name = "FormGameMenu";
            this.Text = "ИГРА";
            this.Load += new System.EventHandler(this.FormGameMenu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPanel)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewPanel;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.Button buttonBackToLevels;
        private System.Windows.Forms.Button buttonBackHome;
        private System.Windows.Forms.Button buttonSettingsAct;
        private System.Windows.Forms.Label labelLVLCount;
        private System.Windows.Forms.Label labelTimer;
        private System.Windows.Forms.Button buttonResetAgain;
        private System.Windows.Forms.Button buttonRandomize;
        private System.Windows.Forms.Timer timerCounts;
    }
}