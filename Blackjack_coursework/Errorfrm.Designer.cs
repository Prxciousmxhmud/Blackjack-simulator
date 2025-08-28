namespace Blackjack_coursework
{
    partial class Errorfrm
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
            this.Errortxtbx = new System.Windows.Forms.TextBox();
            this.errorbtn_close = new System.Windows.Forms.Button();
            this.errcontinuebtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Errortxtbx
            // 
            this.Errortxtbx.BackColor = System.Drawing.Color.Red;
            this.Errortxtbx.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Errortxtbx.Font = new System.Drawing.Font("Microsoft YaHei", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Errortxtbx.Location = new System.Drawing.Point(12, 103);
            this.Errortxtbx.Multiline = true;
            this.Errortxtbx.Name = "Errortxtbx";
            this.Errortxtbx.ReadOnly = true;
            this.Errortxtbx.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.Errortxtbx.Size = new System.Drawing.Size(584, 95);
            this.Errortxtbx.TabIndex = 0;
            // 
            // errorbtn_close
            // 
            this.errorbtn_close.BackColor = System.Drawing.Color.Khaki;
            this.errorbtn_close.Location = new System.Drawing.Point(57, 268);
            this.errorbtn_close.Name = "errorbtn_close";
            this.errorbtn_close.Size = new System.Drawing.Size(94, 49);
            this.errorbtn_close.TabIndex = 1;
            this.errorbtn_close.Text = "Close";
            this.errorbtn_close.UseVisualStyleBackColor = false;
            this.errorbtn_close.Click += new System.EventHandler(this.closebtn_click);
            // 
            // errcontinuebtn
            // 
            this.errcontinuebtn.BackColor = System.Drawing.Color.Khaki;
            this.errcontinuebtn.Location = new System.Drawing.Point(206, 268);
            this.errcontinuebtn.Name = "errcontinuebtn";
            this.errcontinuebtn.Size = new System.Drawing.Size(94, 49);
            this.errcontinuebtn.TabIndex = 2;
            this.errcontinuebtn.Text = "Continue";
            this.errcontinuebtn.UseVisualStyleBackColor = false;
            this.errcontinuebtn.Visible = false;
            // 
            // Errorfrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Red;
            this.ClientSize = new System.Drawing.Size(608, 352);
            this.Controls.Add(this.errcontinuebtn);
            this.Controls.Add(this.errorbtn_close);
            this.Controls.Add(this.Errortxtbx);
            this.Name = "Errorfrm";
            this.Text = "Errorfrm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox Errortxtbx;
        private System.Windows.Forms.Button errorbtn_close;
        private System.Windows.Forms.Button errcontinuebtn;
    }
}