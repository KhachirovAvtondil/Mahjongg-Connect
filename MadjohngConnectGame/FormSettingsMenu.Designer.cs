namespace MadjohngConnectGame
{
    partial class FormSettingsMenu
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
            this.buttonMussicSet = new System.Windows.Forms.Button();
            this.buttonVisualSoundSet = new System.Windows.Forms.Button();
            this.buttonRessetProgress = new System.Windows.Forms.Button();
            this.buttonBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonMussicSet
            // 
            this.buttonMussicSet.BackColor = System.Drawing.Color.Transparent;
            this.buttonMussicSet.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_music_note;
            this.buttonMussicSet.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonMussicSet.Location = new System.Drawing.Point(41, 71);
            this.buttonMussicSet.Name = "buttonMussicSet";
            this.buttonMussicSet.Size = new System.Drawing.Size(39, 37);
            this.buttonMussicSet.TabIndex = 0;
            this.buttonMussicSet.UseVisualStyleBackColor = false;
            this.buttonMussicSet.Click += new System.EventHandler(this.buttonMussicSet_Click);
            // 
            // buttonVisualSoundSet
            // 
            this.buttonVisualSoundSet.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_sound_speaker;
            this.buttonVisualSoundSet.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonVisualSoundSet.Location = new System.Drawing.Point(41, 114);
            this.buttonVisualSoundSet.Name = "buttonVisualSoundSet";
            this.buttonVisualSoundSet.Size = new System.Drawing.Size(39, 37);
            this.buttonVisualSoundSet.TabIndex = 0;
            this.buttonVisualSoundSet.UseVisualStyleBackColor = true;
            this.buttonVisualSoundSet.Click += new System.EventHandler(this.buttonVisualSoundSet_Click);
            // 
            // buttonRessetProgress
            // 
            this.buttonRessetProgress.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_reset_progress;
            this.buttonRessetProgress.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonRessetProgress.Font = new System.Drawing.Font("Segoe Script", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonRessetProgress.ForeColor = System.Drawing.Color.White;
            this.buttonRessetProgress.Location = new System.Drawing.Point(56, 157);
            this.buttonRessetProgress.Name = "buttonRessetProgress";
            this.buttonRessetProgress.Size = new System.Drawing.Size(277, 55);
            this.buttonRessetProgress.TabIndex = 0;
            this.buttonRessetProgress.Text = "RESET";
            this.buttonRessetProgress.UseVisualStyleBackColor = true;
            // 
            // buttonBack
            // 
            this.buttonBack.BackColor = System.Drawing.Color.Transparent;
            this.buttonBack.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_back_curved;
            this.buttonBack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonBack.Location = new System.Drawing.Point(41, 301);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(38, 35);
            this.buttonBack.TabIndex = 1;
            this.buttonBack.UseVisualStyleBackColor = false;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // FormSettingsMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.settings_panel_bg;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(384, 361);
            this.Controls.Add(this.buttonBack);
            this.Controls.Add(this.buttonRessetProgress);
            this.Controls.Add(this.buttonVisualSoundSet);
            this.Controls.Add(this.buttonMussicSet);
            this.DoubleBuffered = true;
            this.Name = "FormSettingsMenu";
            this.Text = "FormSettingsMenu";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonMussicSet;
        private System.Windows.Forms.Button buttonVisualSoundSet;
        private System.Windows.Forms.Button buttonRessetProgress;
        private System.Windows.Forms.Button buttonBack;
    }
}