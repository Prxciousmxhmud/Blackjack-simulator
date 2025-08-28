namespace Blackjack_coursework
{
    partial class Instructions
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Instructions));
            this.instructions_title = new System.Windows.Forms.PictureBox();
            this.retun_to_menu = new System.Windows.Forms.Button();
            this.instructlbl = new System.Windows.Forms.Label();
            this.eventslbl = new System.Windows.Forms.Label();
            this.tipslbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.instructions_title)).BeginInit();
            this.SuspendLayout();
            // 
            // instructions_title
            // 
            this.instructions_title.Image = ((System.Drawing.Image)(resources.GetObject("instructions_title.Image")));
            this.instructions_title.Location = new System.Drawing.Point(279, 12);
            this.instructions_title.Name = "instructions_title";
            this.instructions_title.Size = new System.Drawing.Size(247, 64);
            this.instructions_title.TabIndex = 0;
            this.instructions_title.TabStop = false;
            // 
            // retun_to_menu
            // 
            this.retun_to_menu.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.retun_to_menu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.retun_to_menu.Location = new System.Drawing.Point(675, 573);
            this.retun_to_menu.Name = "retun_to_menu";
            this.retun_to_menu.Size = new System.Drawing.Size(117, 54);
            this.retun_to_menu.TabIndex = 1;
            this.retun_to_menu.Text = "Return to menu";
            this.retun_to_menu.UseVisualStyleBackColor = false;
            this.retun_to_menu.Click += new System.EventHandler(this.retun_to_menu_Click);
            // 
            // instructlbl
            // 
            this.instructlbl.AutoSize = true;
            this.instructlbl.BackColor = System.Drawing.Color.Transparent;
            this.instructlbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.instructlbl.Location = new System.Drawing.Point(28, 93);
            this.instructlbl.Name = "instructlbl";
            this.instructlbl.Size = new System.Drawing.Size(170, 25);
            this.instructlbl.TabIndex = 3;
            this.instructlbl.Text = "HOW TO PLAY";
            // 
            // eventslbl
            // 
            this.eventslbl.AutoSize = true;
            this.eventslbl.BackColor = System.Drawing.Color.Transparent;
            this.eventslbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eventslbl.ForeColor = System.Drawing.Color.DarkOrange;
            this.eventslbl.Location = new System.Drawing.Point(12, 448);
            this.eventslbl.Name = "eventslbl";
            this.eventslbl.Size = new System.Drawing.Size(169, 25);
            this.eventslbl.TabIndex = 4;
            this.eventslbl.Text = "Special Events";
            // 
            // tipslbl
            // 
            this.tipslbl.AutoSize = true;
            this.tipslbl.BackColor = System.Drawing.Color.Transparent;
            this.tipslbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tipslbl.ForeColor = System.Drawing.Color.DarkOrange;
            this.tipslbl.Location = new System.Drawing.Point(593, 93);
            this.tipslbl.Name = "tipslbl";
            this.tipslbl.Size = new System.Drawing.Size(57, 25);
            this.tipslbl.TabIndex = 5;
            this.tipslbl.Text = "Tips";
            // 
            // Instructions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.ForestGreen;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 631);
            this.Controls.Add(this.tipslbl);
            this.Controls.Add(this.eventslbl);
            this.Controls.Add(this.instructlbl);
            this.Controls.Add(this.retun_to_menu);
            this.Controls.Add(this.instructions_title);
            this.ForeColor = System.Drawing.Color.DarkOrange;
            this.Name = "Instructions";
            this.Text = "Instructions";
            ((System.ComponentModel.ISupportInitialize)(this.instructions_title)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox instructions_title;
        private System.Windows.Forms.Button retun_to_menu;
        private System.Windows.Forms.Label instructlbl;
        private System.Windows.Forms.Label eventslbl;
        private System.Windows.Forms.Label tipslbl;
    }
}