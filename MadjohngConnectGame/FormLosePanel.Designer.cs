namespace MadjohngConnectGame
{
    partial class FormLosePanel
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
            this.buttonBacknLVLS = new System.Windows.Forms.Button();
            this.buttonBacknHome = new System.Windows.Forms.Button();
            this.buttonTryAgain = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonBacknLVLS
            // 
            this.buttonBacknLVLS.BackColor = System.Drawing.Color.Transparent;
            this.buttonBacknLVLS.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_back_curved;
            this.buttonBacknLVLS.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonBacknLVLS.Location = new System.Drawing.Point(28, 153);
            this.buttonBacknLVLS.Name = "buttonBacknLVLS";
            this.buttonBacknLVLS.Size = new System.Drawing.Size(36, 33);
            this.buttonBacknLVLS.TabIndex = 0;
            this.buttonBacknLVLS.UseVisualStyleBackColor = false;
            this.buttonBacknLVLS.Click += new System.EventHandler(this.buttonBacknLVLS_Click);
            // 
            // buttonBacknHome
            // 
            this.buttonBacknHome.BackColor = System.Drawing.Color.Transparent;
            this.buttonBacknHome.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_home;
            this.buttonBacknHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonBacknHome.Location = new System.Drawing.Point(70, 153);
            this.buttonBacknHome.Name = "buttonBacknHome";
            this.buttonBacknHome.Size = new System.Drawing.Size(36, 33);
            this.buttonBacknHome.TabIndex = 0;
            this.buttonBacknHome.UseVisualStyleBackColor = false;
            this.buttonBacknHome.Click += new System.EventHandler(this.buttonBacknHome_Click);
            // 
            // buttonTryAgain
            // 
            this.buttonTryAgain.BackColor = System.Drawing.Color.Transparent;
            this.buttonTryAgain.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_end_panel;
            this.buttonTryAgain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonTryAgain.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonTryAgain.Location = new System.Drawing.Point(206, 153);
            this.buttonTryAgain.Name = "buttonTryAgain";
            this.buttonTryAgain.Size = new System.Drawing.Size(136, 32);
            this.buttonTryAgain.TabIndex = 1;
            this.buttonTryAgain.Text = "Повторить";
            this.buttonTryAgain.UseVisualStyleBackColor = false;
            this.buttonTryAgain.Click += new System.EventHandler(this.buttonTryAgain_Click);
            // 
            // FormLosePanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.panel_defeat_bg;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(364, 201);
            this.Controls.Add(this.buttonTryAgain);
            this.Controls.Add(this.buttonBacknHome);
            this.Controls.Add(this.buttonBacknLVLS);
            this.DoubleBuffered = true;
            this.Name = "FormLosePanel";
            this.Text = "ПОРАЖЕНИЕ";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonBacknLVLS;
        private System.Windows.Forms.Button buttonBacknHome;
        private System.Windows.Forms.Button buttonTryAgain;
    }
}