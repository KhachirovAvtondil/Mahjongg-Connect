namespace MadjohngConnectGame
{
    partial class FormWinPanel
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
            this.buttonBackLevelsAgn = new System.Windows.Forms.Button();
            this.buttonContinuePlay = new System.Windows.Forms.Button();
            this.buttonHomeAgn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonBackLevelsAgn
            // 
            this.buttonBackLevelsAgn.BackColor = System.Drawing.Color.Transparent;
            this.buttonBackLevelsAgn.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_back_curved;
            this.buttonBackLevelsAgn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonBackLevelsAgn.Location = new System.Drawing.Point(25, 147);
            this.buttonBackLevelsAgn.Name = "buttonBackLevelsAgn";
            this.buttonBackLevelsAgn.Size = new System.Drawing.Size(41, 37);
            this.buttonBackLevelsAgn.TabIndex = 0;
            this.buttonBackLevelsAgn.UseVisualStyleBackColor = false;
            this.buttonBackLevelsAgn.Click += new System.EventHandler(this.buttonBackLevelsAgn_Click);
            // 
            // buttonContinuePlay
            // 
            this.buttonContinuePlay.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_end_panel;
            this.buttonContinuePlay.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonContinuePlay.Location = new System.Drawing.Point(212, 151);
            this.buttonContinuePlay.Name = "buttonContinuePlay";
            this.buttonContinuePlay.Size = new System.Drawing.Size(130, 33);
            this.buttonContinuePlay.TabIndex = 1;
            this.buttonContinuePlay.Text = "Следующий уровень";
            this.buttonContinuePlay.UseVisualStyleBackColor = true;
            this.buttonContinuePlay.Click += new System.EventHandler(this.buttonContinuePlay_Click);
            // 
            // buttonHomeAgn
            // 
            this.buttonHomeAgn.BackColor = System.Drawing.Color.Transparent;
            this.buttonHomeAgn.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_home;
            this.buttonHomeAgn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonHomeAgn.Location = new System.Drawing.Point(72, 147);
            this.buttonHomeAgn.Name = "buttonHomeAgn";
            this.buttonHomeAgn.Size = new System.Drawing.Size(41, 37);
            this.buttonHomeAgn.TabIndex = 2;
            this.buttonHomeAgn.UseVisualStyleBackColor = false;
            this.buttonHomeAgn.Click += new System.EventHandler(this.buttonHomeAgn_Click);
            // 
            // FormWinPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.panel_victory_bg;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(364, 201);
            this.Controls.Add(this.buttonHomeAgn);
            this.Controls.Add(this.buttonContinuePlay);
            this.Controls.Add(this.buttonBackLevelsAgn);
            this.DoubleBuffered = true;
            this.Name = "FormWinPanel";
            this.Text = "ПОБЕДА";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonBackLevelsAgn;
        private System.Windows.Forms.Button buttonContinuePlay;
        private System.Windows.Forms.Button buttonHomeAgn;
    }
}