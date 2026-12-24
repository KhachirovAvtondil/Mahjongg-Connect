namespace MadjohngConnectGame
{
    partial class FormLevelsChapterOne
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLevelsChapterOne));
            this.buttonLVL1 = new System.Windows.Forms.Button();
            this.buttonLVL2 = new System.Windows.Forms.Button();
            this.buttonLVL3 = new System.Windows.Forms.Button();
            this.buttonLVL4 = new System.Windows.Forms.Button();
            this.buttonLVL5 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.buttonBackMainMenu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonLVL1
            // 
            this.buttonLVL1.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.pets_btn_level_full_fill;
            resources.ApplyResources(this.buttonLVL1, "buttonLVL1");
            this.buttonLVL1.Name = "buttonLVL1";
            this.buttonLVL1.UseVisualStyleBackColor = true;
            this.buttonLVL1.Click += new System.EventHandler(this.buttonLVL1_Click);
            // 
            // buttonLVL2
            // 
            this.buttonLVL2.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.pets_btn_level_full_fill;
            resources.ApplyResources(this.buttonLVL2, "buttonLVL2");
            this.buttonLVL2.Name = "buttonLVL2";
            this.buttonLVL2.UseVisualStyleBackColor = true;
            this.buttonLVL2.Click += new System.EventHandler(this.buttonLVL2_Click);
            // 
            // buttonLVL3
            // 
            this.buttonLVL3.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.pets_btn_level_full_fill;
            resources.ApplyResources(this.buttonLVL3, "buttonLVL3");
            this.buttonLVL3.Name = "buttonLVL3";
            this.buttonLVL3.UseVisualStyleBackColor = true;
            // 
            // buttonLVL4
            // 
            this.buttonLVL4.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.pets_btn_level_full_fill;
            resources.ApplyResources(this.buttonLVL4, "buttonLVL4");
            this.buttonLVL4.Name = "buttonLVL4";
            this.buttonLVL4.UseVisualStyleBackColor = true;
            // 
            // buttonLVL5
            // 
            this.buttonLVL5.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.pets_btn_level_full_fill;
            resources.ApplyResources(this.buttonLVL5, "buttonLVL5");
            this.buttonLVL5.Name = "buttonLVL5";
            this.buttonLVL5.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Image = global::MadjohngConnectGame.Properties.Resources.pets_chapter_banner;
            this.label1.Name = "label1";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_arrow_right;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonBackMainMenu
            // 
            this.buttonBackMainMenu.BackColor = System.Drawing.Color.Transparent;
            this.buttonBackMainMenu.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.wood_btn_back_curved;
            resources.ApplyResources(this.buttonBackMainMenu, "buttonBackMainMenu");
            this.buttonBackMainMenu.Name = "buttonBackMainMenu";
            this.buttonBackMainMenu.UseVisualStyleBackColor = false;
            this.buttonBackMainMenu.Click += new System.EventHandler(this.buttonBackMainMenu_Click);
            // 
            // FormLevelsChapterOne
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.chapter_cozy_pets_bg;
            this.Controls.Add(this.buttonBackMainMenu);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonLVL5);
            this.Controls.Add(this.buttonLVL4);
            this.Controls.Add(this.buttonLVL3);
            this.Controls.Add(this.buttonLVL2);
            this.Controls.Add(this.buttonLVL1);
            this.DoubleBuffered = true;
            this.Name = "FormLevelsChapterOne";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonLVL1;
        private System.Windows.Forms.Button buttonLVL2;
        private System.Windows.Forms.Button buttonLVL3;
        private System.Windows.Forms.Button buttonLVL4;
        private System.Windows.Forms.Button buttonLVL5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button buttonBackMainMenu;
    }
}