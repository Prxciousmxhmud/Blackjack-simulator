namespace Blackjack_coursework
{
    partial class BlkJMenu_Frm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BlkJMenu_Frm));
            this.playbtn = new System.Windows.Forms.Button();
            this.menu_txtB = new System.Windows.Forms.TextBox();
            this.Scoresbtn = new System.Windows.Forms.Button();
            this.Instructbtn = new System.Windows.Forms.Button();
            this.Quitbtn = new System.Windows.Forms.Button();
            this.BJpic2 = new System.Windows.Forms.PictureBox();
            this.Settingsbtn = new System.Windows.Forms.Button();
            this.BJpic = new System.Windows.Forms.PictureBox();
            this.playnamelbl = new System.Windows.Forms.Label();
            this.nametxtbx = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.BJpic2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BJpic)).BeginInit();
            this.SuspendLayout();
            // 
            // playbtn
            // 
            this.playbtn.BackColor = System.Drawing.Color.Goldenrod;
            this.playbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.playbtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.playbtn.ForeColor = System.Drawing.Color.Black;
            this.playbtn.Location = new System.Drawing.Point(523, 153);
            this.playbtn.Name = "playbtn";
            this.playbtn.Size = new System.Drawing.Size(197, 90);
            this.playbtn.TabIndex = 0;
            this.playbtn.Text = "Play";
            this.playbtn.UseVisualStyleBackColor = false;
            this.playbtn.Click += new System.EventHandler(this.playbtn_Click_1);
            this.playbtn.MouseHover += new System.EventHandler(this.playbtn_mousehover);
            // 
            // menu_txtB
            // 
            this.menu_txtB.BackColor = System.Drawing.Color.ForestGreen;
            this.menu_txtB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.menu_txtB.Font = new System.Drawing.Font("Elephant", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menu_txtB.Location = new System.Drawing.Point(580, 57);
            this.menu_txtB.Name = "menu_txtB";
            this.menu_txtB.Size = new System.Drawing.Size(463, 31);
            this.menu_txtB.TabIndex = 1;
            this.menu_txtB.Text = "Menu";
            // 
            // Scoresbtn
            // 
            this.Scoresbtn.BackColor = System.Drawing.Color.LightYellow;
            this.Scoresbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Scoresbtn.Location = new System.Drawing.Point(446, 258);
            this.Scoresbtn.Name = "Scoresbtn";
            this.Scoresbtn.Size = new System.Drawing.Size(356, 65);
            this.Scoresbtn.TabIndex = 5;
            this.Scoresbtn.Text = "Scoreboard";
            this.Scoresbtn.UseVisualStyleBackColor = false;
            this.Scoresbtn.Click += new System.EventHandler(this.Scoreboardbtn_click);
            // 
            // Instructbtn
            // 
            this.Instructbtn.BackColor = System.Drawing.Color.LightYellow;
            this.Instructbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Instructbtn.Location = new System.Drawing.Point(446, 349);
            this.Instructbtn.Name = "Instructbtn";
            this.Instructbtn.Size = new System.Drawing.Size(356, 65);
            this.Instructbtn.TabIndex = 6;
            this.Instructbtn.Text = "Instructions";
            this.Instructbtn.UseVisualStyleBackColor = false;
            this.Instructbtn.Click += new System.EventHandler(this.Instructbtn_Click);
            // 
            // Quitbtn
            // 
            this.Quitbtn.BackColor = System.Drawing.Color.LightYellow;
            this.Quitbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Quitbtn.Location = new System.Drawing.Point(446, 443);
            this.Quitbtn.Name = "Quitbtn";
            this.Quitbtn.Size = new System.Drawing.Size(356, 65);
            this.Quitbtn.TabIndex = 7;
            this.Quitbtn.Text = "Quit ";
            this.Quitbtn.UseVisualStyleBackColor = false;
            this.Quitbtn.Click += new System.EventHandler(this.Quitbtn_click);
            // 
            // BJpic2
            // 
            this.BJpic2.Image = ((System.Drawing.Image)(resources.GetObject("BJpic2.Image")));
            this.BJpic2.Location = new System.Drawing.Point(29, 33);
            this.BJpic2.Name = "BJpic2";
            this.BJpic2.Size = new System.Drawing.Size(290, 290);
            this.BJpic2.TabIndex = 8;
            this.BJpic2.TabStop = false;
            // 
            // Settingsbtn
            // 
            this.Settingsbtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Settingsbtn.BackgroundImage")));
            this.Settingsbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Settingsbtn.Enabled = false;
            this.Settingsbtn.Location = new System.Drawing.Point(1151, 9);
            this.Settingsbtn.Name = "Settingsbtn";
            this.Settingsbtn.Size = new System.Drawing.Size(81, 70);
            this.Settingsbtn.TabIndex = 4;
            this.Settingsbtn.UseVisualStyleBackColor = true;
            // 
            // BJpic
            // 
            this.BJpic.Image = ((System.Drawing.Image)(resources.GetObject("BJpic.Image")));
            this.BJpic.Location = new System.Drawing.Point(926, 258);
            this.BJpic.Name = "BJpic";
            this.BJpic.Size = new System.Drawing.Size(296, 295);
            this.BJpic.TabIndex = 3;
            this.BJpic.TabStop = false;
            // 
            // playnamelbl
            // 
            this.playnamelbl.AutoSize = true;
            this.playnamelbl.Location = new System.Drawing.Point(12, 527);
            this.playnamelbl.Name = "playnamelbl";
            this.playnamelbl.Size = new System.Drawing.Size(109, 18);
            this.playnamelbl.TabIndex = 10;
            this.playnamelbl.Text = "Player name ";
            // 
            // nametxtbx
            // 
            this.nametxtbx.Location = new System.Drawing.Point(175, 521);
            this.nametxtbx.Name = "nametxtbx";
            this.nametxtbx.Size = new System.Drawing.Size(236, 24);
            this.nametxtbx.TabIndex = 9;
            this.nametxtbx.MouseHover += new System.EventHandler(this.nametxtbx_hover);
            // 
            // BlkJMenu_Frm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.ForestGreen;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1244, 585);
            this.Controls.Add(this.playnamelbl);
            this.Controls.Add(this.nametxtbx);
            this.Controls.Add(this.BJpic2);
            this.Controls.Add(this.Quitbtn);
            this.Controls.Add(this.Instructbtn);
            this.Controls.Add(this.Scoresbtn);
            this.Controls.Add(this.Settingsbtn);
            this.Controls.Add(this.BJpic);
            this.Controls.Add(this.menu_txtB);
            this.Controls.Add(this.playbtn);
            this.Font = new System.Drawing.Font("MS Reference Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.Name = "BlkJMenu_Frm";
            this.Text = "Blackjack Menu ";
            this.TransparencyKey = System.Drawing.Color.LightGray;
            ((System.ComponentModel.ISupportInitialize)(this.BJpic2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BJpic)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button playbtn;
        private System.Windows.Forms.TextBox menu_txtB;
        private System.Windows.Forms.PictureBox BJpic;
        private System.Windows.Forms.Button Settingsbtn;
        private System.Windows.Forms.Button Scoresbtn;
        private System.Windows.Forms.Button Instructbtn;
        private System.Windows.Forms.Button Quitbtn;
        private System.Windows.Forms.PictureBox BJpic2;
        private System.Windows.Forms.Label playnamelbl;
        private System.Windows.Forms.ListBox namedropbx;
        private System.Windows.Forms.TextBox nametxtbx;
    }
}

