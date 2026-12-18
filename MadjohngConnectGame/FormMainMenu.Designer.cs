namespace MadjohngConnectGame
{
    partial class FormMainMenu
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonLevels = new System.Windows.Forms.Button();
            this.buttonSettings = new System.Windows.Forms.Button();
            this.buttonNewGameOrContinue = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonLevels
            // 
            this.buttonLevels.BackColor = System.Drawing.Color.Transparent;
            this.buttonLevels.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.stone_btn_full_fill;
            this.buttonLevels.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonLevels.Font = new System.Drawing.Font("Segoe Print", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonLevels.Location = new System.Drawing.Point(284, 212);
            this.buttonLevels.Name = "buttonLevels";
            this.buttonLevels.Size = new System.Drawing.Size(224, 74);
            this.buttonLevels.TabIndex = 0;
            this.buttonLevels.Text = "УРОВНИ";
            this.buttonLevels.UseVisualStyleBackColor = false;
            this.buttonLevels.Click += new System.EventHandler(this.buttonLevels_Click);
            // 
            // buttonSettings
            // 
            this.buttonSettings.BackColor = System.Drawing.Color.Transparent;
            this.buttonSettings.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.stone_btn_full_fill;
            this.buttonSettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonSettings.Font = new System.Drawing.Font("Segoe Print", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonSettings.Location = new System.Drawing.Point(284, 292);
            this.buttonSettings.Name = "buttonSettings";
            this.buttonSettings.Size = new System.Drawing.Size(224, 74);
            this.buttonSettings.TabIndex = 0;
            this.buttonSettings.Text = "НАСТРОЙКИ";
            this.buttonSettings.UseVisualStyleBackColor = false;
            this.buttonSettings.Click += new System.EventHandler(this.buttonSettings_Click);
            // 
            // buttonNewGameOrContinue
            // 
            this.buttonNewGameOrContinue.BackColor = System.Drawing.Color.Transparent;
            this.buttonNewGameOrContinue.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.stone_btn_full_fill;
            this.buttonNewGameOrContinue.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonNewGameOrContinue.Font = new System.Drawing.Font("Segoe Print", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonNewGameOrContinue.Location = new System.Drawing.Point(284, 132);
            this.buttonNewGameOrContinue.Name = "buttonNewGameOrContinue";
            this.buttonNewGameOrContinue.Size = new System.Drawing.Size(224, 74);
            this.buttonNewGameOrContinue.TabIndex = 0;
            this.buttonNewGameOrContinue.Text = "НОВАЯ ИГРА";
            this.buttonNewGameOrContinue.UseVisualStyleBackColor = false;
            this.buttonNewGameOrContinue.Click += new System.EventHandler(this.buttonNewGameOrContinue_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.BackColor = System.Drawing.Color.Transparent;
            this.buttonExit.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.stone_btn_full_fill;
            this.buttonExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonExit.Font = new System.Drawing.Font("Segoe Print", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonExit.Location = new System.Drawing.Point(276, 388);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(231, 72);
            this.buttonExit.TabIndex = 1;
            this.buttonExit.Text = "ВЫХОД";
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // FormMainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MadjohngConnectGame.Properties.Resources.main_menu_tree_hollow;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.buttonSettings);
            this.Controls.Add(this.buttonNewGameOrContinue);
            this.Controls.Add(this.buttonLevels);
            this.DoubleBuffered = true;
            this.Name = "FormMainMenu";
            this.Text = "ГЛАВНОЕ МЕНЮ";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonLevels;
        private System.Windows.Forms.Button buttonSettings;
        private System.Windows.Forms.Button buttonNewGameOrContinue;
        private System.Windows.Forms.Button buttonExit;
    }
}

