namespace Blackjack_coursework
{
    partial class Scoreboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Scoreboard));
            this.scoresboard = new System.Windows.Forms.DataGridView();
            this.return_to_menubtn = new System.Windows.Forms.Button();
            this.scorebdttlpctbx = new System.Windows.Forms.PictureBox();
            this.Username = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Userscore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Userwins = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AIwins = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Totalbet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Overallwinner = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.scoresboard)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.scorebdttlpctbx)).BeginInit();
            this.SuspendLayout();
            // 
            // scoresboard
            // 
            this.scoresboard.AllowUserToAddRows = false;
            this.scoresboard.AllowUserToDeleteRows = false;
            this.scoresboard.AllowUserToResizeColumns = false;
            this.scoresboard.AllowUserToResizeRows = false;
            this.scoresboard.BackgroundColor = System.Drawing.SystemColors.ControlDark;
            this.scoresboard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.scoresboard.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Username,
            this.Userscore,
            this.Userwins,
            this.AIwins,
            this.Totalbet,
            this.Overallwinner});
            this.scoresboard.GridColor = System.Drawing.Color.Goldenrod;
            this.scoresboard.ImeMode = System.Windows.Forms.ImeMode.Alpha;
            this.scoresboard.Location = new System.Drawing.Point(116, 140);
            this.scoresboard.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.scoresboard.Name = "scoresboard";
            this.scoresboard.ReadOnly = true;
            this.scoresboard.RowHeadersWidth = 62;
            this.scoresboard.Size = new System.Drawing.Size(972, 549);
            this.scoresboard.TabIndex = 0;
            // 
            // return_to_menubtn
            // 
            this.return_to_menubtn.BackColor = System.Drawing.Color.ForestGreen;
            this.return_to_menubtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.return_to_menubtn.Location = new System.Drawing.Point(1014, 6);
            this.return_to_menubtn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.return_to_menubtn.Name = "return_to_menubtn";
            this.return_to_menubtn.Size = new System.Drawing.Size(168, 51);
            this.return_to_menubtn.TabIndex = 1;
            this.return_to_menubtn.Text = "Return to Menu";
            this.return_to_menubtn.UseVisualStyleBackColor = false;
            this.return_to_menubtn.Click += new System.EventHandler(this.return_to_menubtn_Click);
            // 
            // scorebdttlpctbx
            // 
            this.scorebdttlpctbx.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("scorebdttlpctbx.BackgroundImage")));
            this.scorebdttlpctbx.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.scorebdttlpctbx.Location = new System.Drawing.Point(195, 6);
            this.scorebdttlpctbx.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.scorebdttlpctbx.Name = "scorebdttlpctbx";
            this.scorebdttlpctbx.Size = new System.Drawing.Size(786, 128);
            this.scorebdttlpctbx.TabIndex = 2;
            this.scorebdttlpctbx.TabStop = false;
            // 
            // Username
            // 
            this.Username.HeaderText = "Username";
            this.Username.MinimumWidth = 8;
            this.Username.Name = "Username";
            this.Username.ReadOnly = true;
            this.Username.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Username.Width = 150;
            // 
            // Userscore
            // 
            this.Userscore.HeaderText = "Userscore";
            this.Userscore.MinimumWidth = 8;
            this.Userscore.Name = "Userscore";
            this.Userscore.ReadOnly = true;
            this.Userscore.Width = 150;
            // 
            // Userwins
            // 
            this.Userwins.HeaderText = "Userwins";
            this.Userwins.MinimumWidth = 8;
            this.Userwins.Name = "Userwins";
            this.Userwins.ReadOnly = true;
            this.Userwins.Width = 150;
            // 
            // AIwins
            // 
            this.AIwins.HeaderText = "AIwins";
            this.AIwins.MinimumWidth = 8;
            this.AIwins.Name = "AIwins";
            this.AIwins.ReadOnly = true;
            this.AIwins.Width = 150;
            // 
            // Totalbet
            // 
            this.Totalbet.HeaderText = "Totalbet";
            this.Totalbet.MinimumWidth = 8;
            this.Totalbet.Name = "Totalbet";
            this.Totalbet.ReadOnly = true;
            this.Totalbet.Width = 150;
            // 
            // Overallwinner
            // 
            this.Overallwinner.HeaderText = "Overallwinner";
            this.Overallwinner.MinimumWidth = 8;
            this.Overallwinner.Name = "Overallwinner";
            this.Overallwinner.ReadOnly = true;
            this.Overallwinner.Width = 150;
            // 
            // Scoreboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.scorebdttlpctbx);
            this.Controls.Add(this.return_to_menubtn);
            this.Controls.Add(this.scoresboard);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Scoreboard";
            this.Text = "Scoreboard";
            ((System.ComponentModel.ISupportInitialize)(this.scoresboard)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.scorebdttlpctbx)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView scoresboard;
        private System.Windows.Forms.Button return_to_menubtn;
        private System.Windows.Forms.PictureBox scorebdttlpctbx;
        private System.Windows.Forms.DataGridViewTextBoxColumn Username;
        private System.Windows.Forms.DataGridViewTextBoxColumn Userscore;
        private System.Windows.Forms.DataGridViewTextBoxColumn Userwins;
        private System.Windows.Forms.DataGridViewTextBoxColumn AIwins;
        private System.Windows.Forms.DataGridViewTextBoxColumn Totalbet;
        private System.Windows.Forms.DataGridViewTextBoxColumn Overallwinner;
    }
}