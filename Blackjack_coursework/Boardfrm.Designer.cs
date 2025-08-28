using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Blackjack_coursework
{
     partial class Boardfrm 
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Boardfrm));
            this.deallbl = new System.Windows.Forms.Label();
            this.Hitlbl = new System.Windows.Forms.Label();
            this.sticklbl = new System.Windows.Forms.Label();
            this.AIcardlbl = new System.Windows.Forms.Label();
            this.Ucardlbl = new System.Windows.Forms.Label();
            this.runbet_lbl = new System.Windows.Forms.Label();
            this.total_lbl = new System.Windows.Forms.Label();
            this.betlbl = new System.Windows.Forms.Label();
            this.AIhandttllbl = new System.Windows.Forms.TextBox();
            this.Uhandttllbl = new System.Windows.Forms.TextBox();
            this.chipbtn10 = new System.Windows.Forms.Button();
            this.chipbtn50 = new System.Windows.Forms.Button();
            this.chipbtn100 = new System.Windows.Forms.Button();
            this.chipbtn500 = new System.Windows.Forms.Button();
            this.chipbtn5 = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.stickbtn = new System.Windows.Forms.Button();
            this.hitbtn = new System.Windows.Forms.Button();
            this.dealbtn = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cardpctbx1 = new System.Windows.Forms.PictureBox();
            this.Cardpctbx2 = new System.Windows.Forms.PictureBox();
            this.Cardpctbx3 = new System.Windows.Forms.PictureBox();
            this.Cardpctbx4 = new System.Windows.Forms.PictureBox();
            this.Cardpctbx5 = new System.Windows.Forms.PictureBox();
            this.winnerlbl = new System.Windows.Forms.Label();
            this.uwinnerlbl = new System.Windows.Forms.Label();
            this.AIwinnerlbl = new System.Windows.Forms.Label();
            this.AIcardpicbx1 = new System.Windows.Forms.PictureBox();
            this.AIcardpicbx2 = new System.Windows.Forms.PictureBox();
            this.AIcardpicbx3 = new System.Windows.Forms.PictureBox();
            this.Cardpctbx6 = new System.Windows.Forms.PictureBox();
            this.newrndbtn = new System.Windows.Forms.Button();
            this.quitlbl = new System.Windows.Forms.Label();
            this.Double_btn = new System.Windows.Forms.Button();
            this.split_btn = new System.Windows.Forms.Button();
            this.doublelbl = new System.Windows.Forms.Label();
            this.Splitlbl = new System.Windows.Forms.Label();
            this.Cardpicbx7 = new System.Windows.Forms.PictureBox();
            this.Cardpicbx8 = new System.Windows.Forms.PictureBox();
            this.uhand2txtbx = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.splituwinlbl = new System.Windows.Forms.Label();
            this.Gameroverbtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cardpctbx1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cardpctbx2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cardpctbx3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cardpctbx4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cardpctbx5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AIcardpicbx1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AIcardpicbx2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AIcardpicbx3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cardpctbx6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cardpicbx7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cardpicbx8)).BeginInit();
            this.SuspendLayout();
            // 
            // deallbl
            // 
            this.deallbl.AutoSize = true;
            this.deallbl.BackColor = System.Drawing.Color.Transparent;
            this.deallbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deallbl.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.deallbl.Location = new System.Drawing.Point(573, 900);
            this.deallbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.deallbl.Name = "deallbl";
            this.deallbl.Size = new System.Drawing.Size(74, 29);
            this.deallbl.TabIndex = 9;
            this.deallbl.Text = "DEAL";
            // 
            // Hitlbl
            // 
            this.Hitlbl.AutoSize = true;
            this.Hitlbl.BackColor = System.Drawing.Color.Transparent;
            this.Hitlbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Hitlbl.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.Hitlbl.Location = new System.Drawing.Point(794, 900);
            this.Hitlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Hitlbl.Name = "Hitlbl";
            this.Hitlbl.Size = new System.Drawing.Size(52, 29);
            this.Hitlbl.TabIndex = 10;
            this.Hitlbl.Text = "HIT";
            // 
            // sticklbl
            // 
            this.sticklbl.AutoSize = true;
            this.sticklbl.BackColor = System.Drawing.Color.Transparent;
            this.sticklbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sticklbl.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.sticklbl.Location = new System.Drawing.Point(1032, 900);
            this.sticklbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.sticklbl.Name = "sticklbl";
            this.sticklbl.Size = new System.Drawing.Size(84, 29);
            this.sticklbl.TabIndex = 11;
            this.sticklbl.Text = "STICK";
            // 
            // AIcardlbl
            // 
            this.AIcardlbl.AutoSize = true;
            this.AIcardlbl.BackColor = System.Drawing.Color.Transparent;
            this.AIcardlbl.Font = new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AIcardlbl.ForeColor = System.Drawing.SystemColors.Control;
            this.AIcardlbl.Location = new System.Drawing.Point(2, 206);
            this.AIcardlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.AIcardlbl.Name = "AIcardlbl";
            this.AIcardlbl.Size = new System.Drawing.Size(274, 47);
            this.AIcardlbl.TabIndex = 12;
            this.AIcardlbl.Text = "AI card space ";
            // 
            // Ucardlbl
            // 
            this.Ucardlbl.AutoSize = true;
            this.Ucardlbl.BackColor = System.Drawing.Color.Transparent;
            this.Ucardlbl.Font = new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ucardlbl.ForeColor = System.Drawing.SystemColors.Control;
            this.Ucardlbl.Location = new System.Drawing.Point(2, 583);
            this.Ucardlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Ucardlbl.Name = "Ucardlbl";
            this.Ucardlbl.Size = new System.Drawing.Size(317, 47);
            this.Ucardlbl.TabIndex = 13;
            this.Ucardlbl.Text = "User card space ";
            // 
            // runbet_lbl
            // 
            this.runbet_lbl.AutoSize = true;
            this.runbet_lbl.BackColor = System.Drawing.Color.Transparent;
            this.runbet_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.runbet_lbl.Location = new System.Drawing.Point(906, 14);
            this.runbet_lbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.runbet_lbl.Name = "runbet_lbl";
            this.runbet_lbl.Size = new System.Drawing.Size(213, 37);
            this.runbet_lbl.TabIndex = 20;
            this.runbet_lbl.Text = "Running Bet:";
            // 
            // total_lbl
            // 
            this.total_lbl.AutoSize = true;
            this.total_lbl.BackColor = System.Drawing.Color.Transparent;
            this.total_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.total_lbl.Location = new System.Drawing.Point(3, 20);
            this.total_lbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.total_lbl.Name = "total_lbl";
            this.total_lbl.Size = new System.Drawing.Size(114, 37);
            this.total_lbl.TabIndex = 21;
            this.total_lbl.Text = "Total: ";
            // 
            // betlbl
            // 
            this.betlbl.AutoSize = true;
            this.betlbl.BackColor = System.Drawing.Color.Transparent;
            this.betlbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.betlbl.Location = new System.Drawing.Point(918, 72);
            this.betlbl.Name = "betlbl";
            this.betlbl.Size = new System.Drawing.Size(77, 37);
            this.betlbl.TabIndex = 22;
            this.betlbl.Text = "Bet:";
            // 
            // AIhandttllbl
            // 
            this.AIhandttllbl.Enabled = false;
            this.AIhandttllbl.Location = new System.Drawing.Point(10, 315);
            this.AIhandttllbl.Name = "AIhandttllbl";
            this.AIhandttllbl.Size = new System.Drawing.Size(62, 26);
            this.AIhandttllbl.TabIndex = 23;
            // 
            // Uhandttllbl
            // 
            this.Uhandttllbl.Enabled = false;
            this.Uhandttllbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.Uhandttllbl.Location = new System.Drawing.Point(10, 749);
            this.Uhandttllbl.Name = "Uhandttllbl";
            this.Uhandttllbl.Size = new System.Drawing.Size(62, 26);
            this.Uhandttllbl.TabIndex = 24;
            // 
            // chipbtn10
            // 
            this.chipbtn10.BackColor = System.Drawing.Color.Transparent;
            this.chipbtn10.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("chipbtn10.BackgroundImage")));
            this.chipbtn10.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.chipbtn10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chipbtn10.Location = new System.Drawing.Point(1630, 398);
            this.chipbtn10.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chipbtn10.Name = "chipbtn10";
            this.chipbtn10.Size = new System.Drawing.Size(117, 118);
            this.chipbtn10.TabIndex = 19;
            this.chipbtn10.UseVisualStyleBackColor = false;
            this.chipbtn10.Click += new System.EventHandler(this.chipbtn10_click);
            // 
            // chipbtn50
            // 
            this.chipbtn50.BackColor = System.Drawing.Color.Transparent;
            this.chipbtn50.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("chipbtn50.BackgroundImage")));
            this.chipbtn50.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.chipbtn50.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chipbtn50.Location = new System.Drawing.Point(1630, 526);
            this.chipbtn50.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chipbtn50.Name = "chipbtn50";
            this.chipbtn50.Size = new System.Drawing.Size(117, 118);
            this.chipbtn50.TabIndex = 18;
            this.chipbtn50.UseVisualStyleBackColor = false;
            this.chipbtn50.Click += new System.EventHandler(this.chipbtn50_click);
            // 
            // chipbtn100
            // 
            this.chipbtn100.BackColor = System.Drawing.Color.Transparent;
            this.chipbtn100.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("chipbtn100.BackgroundImage")));
            this.chipbtn100.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.chipbtn100.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chipbtn100.Location = new System.Drawing.Point(1630, 654);
            this.chipbtn100.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chipbtn100.Name = "chipbtn100";
            this.chipbtn100.Size = new System.Drawing.Size(117, 118);
            this.chipbtn100.TabIndex = 17;
            this.chipbtn100.UseVisualStyleBackColor = false;
            this.chipbtn100.Click += new System.EventHandler(this.chipbtn100_click);
            // 
            // chipbtn500
            // 
            this.chipbtn500.BackColor = System.Drawing.Color.Transparent;
            this.chipbtn500.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("chipbtn500.BackgroundImage")));
            this.chipbtn500.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.chipbtn500.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chipbtn500.Location = new System.Drawing.Point(1630, 782);
            this.chipbtn500.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chipbtn500.Name = "chipbtn500";
            this.chipbtn500.Size = new System.Drawing.Size(117, 118);
            this.chipbtn500.TabIndex = 16;
            this.chipbtn500.UseVisualStyleBackColor = false;
            this.chipbtn500.Click += new System.EventHandler(this.chipbtn500_click);
            // 
            // chipbtn5
            // 
            this.chipbtn5.BackColor = System.Drawing.Color.Transparent;
            this.chipbtn5.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("chipbtn5.BackgroundImage")));
            this.chipbtn5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.chipbtn5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chipbtn5.Location = new System.Drawing.Point(1630, 271);
            this.chipbtn5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chipbtn5.Name = "chipbtn5";
            this.chipbtn5.Size = new System.Drawing.Size(117, 118);
            this.chipbtn5.TabIndex = 15;
            this.chipbtn5.UseVisualStyleBackColor = false;
            this.chipbtn5.Click += new System.EventHandler(this.chipbtn5_click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.BackgroundImage")));
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(312, 49);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(472, 149);
            this.pictureBox2.TabIndex = 14;
            this.pictureBox2.TabStop = false;
            // 
            // stickbtn
            // 
            this.stickbtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("stickbtn.BackgroundImage")));
            this.stickbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.stickbtn.Location = new System.Drawing.Point(942, 900);
            this.stickbtn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.stickbtn.Name = "stickbtn";
            this.stickbtn.Size = new System.Drawing.Size(98, 97);
            this.stickbtn.TabIndex = 8;
            this.stickbtn.UseVisualStyleBackColor = true;
            this.stickbtn.Click += new System.EventHandler(this.stickbtn_click);
            // 
            // hitbtn
            // 
            this.hitbtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("hitbtn.BackgroundImage")));
            this.hitbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.hitbtn.Location = new System.Drawing.Point(836, 900);
            this.hitbtn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.hitbtn.Name = "hitbtn";
            this.hitbtn.Size = new System.Drawing.Size(98, 97);
            this.hitbtn.TabIndex = 7;
            this.hitbtn.UseVisualStyleBackColor = true;
            this.hitbtn.Click += new System.EventHandler(this.hitbtn_click);
            // 
            // dealbtn
            // 
            this.dealbtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("dealbtn.BackgroundImage")));
            this.dealbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.dealbtn.Location = new System.Drawing.Point(632, 900);
            this.dealbtn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dealbtn.Name = "dealbtn";
            this.dealbtn.Size = new System.Drawing.Size(98, 97);
            this.dealbtn.TabIndex = 5;
            this.dealbtn.UseVisualStyleBackColor = true;
            this.dealbtn.Click += new System.EventHandler(this.dealbtn_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(664, 352);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(717, 292);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // cardpctbx1
            // 
            this.cardpctbx1.BackColor = System.Drawing.Color.Transparent;
            this.cardpctbx1.Location = new System.Drawing.Point(69, 675);
            this.cardpctbx1.Name = "cardpctbx1";
            this.cardpctbx1.Size = new System.Drawing.Size(152, 222);
            this.cardpctbx1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.cardpctbx1.TabIndex = 29;
            this.cardpctbx1.TabStop = false;
            // 
            // Cardpctbx2
            // 
            this.Cardpctbx2.BackColor = System.Drawing.Color.Transparent;
            this.Cardpctbx2.Location = new System.Drawing.Point(231, 675);
            this.Cardpctbx2.Name = "Cardpctbx2";
            this.Cardpctbx2.Size = new System.Drawing.Size(152, 222);
            this.Cardpctbx2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Cardpctbx2.TabIndex = 30;
            this.Cardpctbx2.TabStop = false;
            // 
            // Cardpctbx3
            // 
            this.Cardpctbx3.BackColor = System.Drawing.Color.Transparent;
            this.Cardpctbx3.Location = new System.Drawing.Point(393, 675);
            this.Cardpctbx3.Name = "Cardpctbx3";
            this.Cardpctbx3.Size = new System.Drawing.Size(152, 222);
            this.Cardpctbx3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Cardpctbx3.TabIndex = 31;
            this.Cardpctbx3.TabStop = false;
            // 
            // Cardpctbx4
            // 
            this.Cardpctbx4.BackColor = System.Drawing.Color.Transparent;
            this.Cardpctbx4.Location = new System.Drawing.Point(550, 675);
            this.Cardpctbx4.Name = "Cardpctbx4";
            this.Cardpctbx4.Size = new System.Drawing.Size(152, 222);
            this.Cardpctbx4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Cardpctbx4.TabIndex = 32;
            this.Cardpctbx4.TabStop = false;
            // 
            // Cardpctbx5
            // 
            this.Cardpctbx5.BackColor = System.Drawing.Color.Transparent;
            this.Cardpctbx5.Location = new System.Drawing.Point(708, 675);
            this.Cardpctbx5.Name = "Cardpctbx5";
            this.Cardpctbx5.Size = new System.Drawing.Size(152, 222);
            this.Cardpctbx5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Cardpctbx5.TabIndex = 33;
            this.Cardpctbx5.TabStop = false;
            // 
            // winnerlbl
            // 
            this.winnerlbl.AutoSize = true;
            this.winnerlbl.BackColor = System.Drawing.Color.Transparent;
            this.winnerlbl.Location = new System.Drawing.Point(326, 605);
            this.winnerlbl.Name = "winnerlbl";
            this.winnerlbl.Size = new System.Drawing.Size(0, 20);
            this.winnerlbl.TabIndex = 34;
            // 
            // uwinnerlbl
            // 
            this.uwinnerlbl.AutoSize = true;
            this.uwinnerlbl.BackColor = System.Drawing.Color.Transparent;
            this.uwinnerlbl.Font = new System.Drawing.Font("Perpetua Titling MT", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uwinnerlbl.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.uwinnerlbl.Location = new System.Drawing.Point(324, 594);
            this.uwinnerlbl.Name = "uwinnerlbl";
            this.uwinnerlbl.Size = new System.Drawing.Size(33, 34);
            this.uwinnerlbl.TabIndex = 35;
            this.uwinnerlbl.Text = "l";
            // 
            // AIwinnerlbl
            // 
            this.AIwinnerlbl.AutoSize = true;
            this.AIwinnerlbl.BackColor = System.Drawing.Color.Transparent;
            this.AIwinnerlbl.Font = new System.Drawing.Font("Perpetua Titling MT", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AIwinnerlbl.Location = new System.Drawing.Point(260, 220);
            this.AIwinnerlbl.Name = "AIwinnerlbl";
            this.AIwinnerlbl.Size = new System.Drawing.Size(32, 33);
            this.AIwinnerlbl.TabIndex = 36;
            this.AIwinnerlbl.Text = "l";
            // 
            // AIcardpicbx1
            // 
            this.AIcardpicbx1.BackColor = System.Drawing.Color.Transparent;
            this.AIcardpicbx1.Location = new System.Drawing.Point(78, 275);
            this.AIcardpicbx1.Name = "AIcardpicbx1";
            this.AIcardpicbx1.Size = new System.Drawing.Size(152, 222);
            this.AIcardpicbx1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.AIcardpicbx1.TabIndex = 37;
            this.AIcardpicbx1.TabStop = false;
            // 
            // AIcardpicbx2
            // 
            this.AIcardpicbx2.BackColor = System.Drawing.Color.Transparent;
            this.AIcardpicbx2.Location = new System.Drawing.Point(236, 275);
            this.AIcardpicbx2.Name = "AIcardpicbx2";
            this.AIcardpicbx2.Size = new System.Drawing.Size(152, 222);
            this.AIcardpicbx2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.AIcardpicbx2.TabIndex = 38;
            this.AIcardpicbx2.TabStop = false;
            // 
            // AIcardpicbx3
            // 
            this.AIcardpicbx3.BackColor = System.Drawing.Color.Transparent;
            this.AIcardpicbx3.Location = new System.Drawing.Point(392, 275);
            this.AIcardpicbx3.Name = "AIcardpicbx3";
            this.AIcardpicbx3.Size = new System.Drawing.Size(152, 222);
            this.AIcardpicbx3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.AIcardpicbx3.TabIndex = 39;
            this.AIcardpicbx3.TabStop = false;
            this.AIcardpicbx3.Visible = false;
            // 
            // Cardpctbx6
            // 
            this.Cardpctbx6.BackColor = System.Drawing.Color.Transparent;
            this.Cardpctbx6.Location = new System.Drawing.Point(866, 675);
            this.Cardpctbx6.Name = "Cardpctbx6";
            this.Cardpctbx6.Size = new System.Drawing.Size(152, 222);
            this.Cardpctbx6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Cardpctbx6.TabIndex = 40;
            this.Cardpctbx6.TabStop = false;
            // 
            // newrndbtn
            // 
            this.newrndbtn.BackColor = System.Drawing.Color.Gold;
            this.newrndbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.newrndbtn.Font = new System.Drawing.Font("Monotype Corsiva", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newrndbtn.Location = new System.Drawing.Point(1172, 412);
            this.newrndbtn.Margin = new System.Windows.Forms.Padding(0);
            this.newrndbtn.Name = "newrndbtn";
            this.newrndbtn.Size = new System.Drawing.Size(138, 35);
            this.newrndbtn.TabIndex = 41;
            this.newrndbtn.Text = "PLAY";
            this.newrndbtn.UseVisualStyleBackColor = false;
            this.newrndbtn.Visible = false;
            this.newrndbtn.Click += new System.EventHandler(this.newrndbtn_Click);
            // 
            // quitlbl
            // 
            this.quitlbl.AutoSize = true;
            this.quitlbl.BackColor = System.Drawing.Color.Transparent;
            this.quitlbl.Font = new System.Drawing.Font("Microsoft YaHei", 10F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quitlbl.Location = new System.Drawing.Point(1766, 17);
            this.quitlbl.Name = "quitlbl";
            this.quitlbl.Size = new System.Drawing.Size(58, 27);
            this.quitlbl.TabIndex = 42;
            this.quitlbl.Text = "Quit ";
            this.quitlbl.Click += new System.EventHandler(this.quit_click);
            // 
            // Double_btn
            // 
            this.Double_btn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Double_btn.BackgroundImage")));
            this.Double_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Double_btn.Location = new System.Drawing.Point(1826, 468);
            this.Double_btn.Name = "Double_btn";
            this.Double_btn.Size = new System.Drawing.Size(112, 105);
            this.Double_btn.TabIndex = 44;
            this.Double_btn.UseVisualStyleBackColor = true;
            this.Double_btn.Visible = false;
            this.Double_btn.Click += new System.EventHandler(this.Double_btn_Click);
            // 
            // split_btn
            // 
            this.split_btn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("split_btn.BackgroundImage")));
            this.split_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.split_btn.Location = new System.Drawing.Point(1826, 595);
            this.split_btn.Name = "split_btn";
            this.split_btn.Size = new System.Drawing.Size(112, 105);
            this.split_btn.TabIndex = 45;
            this.split_btn.UseVisualStyleBackColor = true;
            this.split_btn.Visible = false;
            this.split_btn.Click += new System.EventHandler(this.split_btn_Click);
            // 
            // doublelbl
            // 
            this.doublelbl.AutoSize = true;
            this.doublelbl.BackColor = System.Drawing.Color.Transparent;
            this.doublelbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.doublelbl.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.doublelbl.Location = new System.Drawing.Point(1756, 440);
            this.doublelbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.doublelbl.Name = "doublelbl";
            this.doublelbl.Size = new System.Drawing.Size(111, 29);
            this.doublelbl.TabIndex = 46;
            this.doublelbl.Text = "DOUBLE";
            this.doublelbl.Visible = false;
            // 
            // Splitlbl
            // 
            this.Splitlbl.AutoSize = true;
            this.Splitlbl.BackColor = System.Drawing.Color.Transparent;
            this.Splitlbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Splitlbl.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.Splitlbl.Location = new System.Drawing.Point(1756, 575);
            this.Splitlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Splitlbl.Name = "Splitlbl";
            this.Splitlbl.Size = new System.Drawing.Size(80, 29);
            this.Splitlbl.TabIndex = 47;
            this.Splitlbl.Text = "SPLIT";
            this.Splitlbl.Visible = false;
            // 
            // Cardpicbx7
            // 
            this.Cardpicbx7.BackColor = System.Drawing.Color.Transparent;
            this.Cardpicbx7.Location = new System.Drawing.Point(1028, 675);
            this.Cardpicbx7.Name = "Cardpicbx7";
            this.Cardpicbx7.Size = new System.Drawing.Size(152, 222);
            this.Cardpicbx7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Cardpicbx7.TabIndex = 48;
            this.Cardpicbx7.TabStop = false;
            // 
            // Cardpicbx8
            // 
            this.Cardpicbx8.BackColor = System.Drawing.Color.Transparent;
            this.Cardpicbx8.Location = new System.Drawing.Point(1185, 675);
            this.Cardpicbx8.Name = "Cardpicbx8";
            this.Cardpicbx8.Size = new System.Drawing.Size(152, 222);
            this.Cardpicbx8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Cardpicbx8.TabIndex = 49;
            this.Cardpicbx8.TabStop = false;
            // 
            // uhand2txtbx
            // 
            this.uhand2txtbx.Enabled = false;
            this.uhand2txtbx.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.uhand2txtbx.Location = new System.Drawing.Point(819, 749);
            this.uhand2txtbx.Name = "uhand2txtbx";
            this.uhand2txtbx.Size = new System.Drawing.Size(62, 26);
            this.uhand2txtbx.TabIndex = 50;
            this.uhand2txtbx.Visible = false;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 0;
            // 
            // splituwinlbl
            // 
            this.splituwinlbl.AutoSize = true;
            this.splituwinlbl.BackColor = System.Drawing.Color.Transparent;
            this.splituwinlbl.Font = new System.Drawing.Font("Perpetua Titling MT", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.splituwinlbl.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.splituwinlbl.Location = new System.Drawing.Point(1400, 605);
            this.splituwinlbl.Name = "splituwinlbl";
            this.splituwinlbl.Size = new System.Drawing.Size(33, 34);
            this.splituwinlbl.TabIndex = 51;
            this.splituwinlbl.Text = "l";
            // 
            // Gameroverbtn
            // 
            this.Gameroverbtn.BackColor = System.Drawing.Color.DarkSlateGray;
            this.Gameroverbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gameroverbtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Gameroverbtn.Location = new System.Drawing.Point(890, 517);
            this.Gameroverbtn.Name = "Gameroverbtn";
            this.Gameroverbtn.Size = new System.Drawing.Size(281, 56);
            this.Gameroverbtn.TabIndex = 52;
            this.Gameroverbtn.Text = "GAME OVER";
            this.Gameroverbtn.UseVisualStyleBackColor = false;
            this.Gameroverbtn.Visible = false;
            this.Gameroverbtn.Click += new System.EventHandler(this.Gameroverbtn_Click);
            // 
            // Boardfrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.BackgroundImage = global::Blackjack_coursework.Properties.Resources.Blackjack_table;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1924, 1049);
            this.Controls.Add(this.splituwinlbl);
            this.Controls.Add(this.uhand2txtbx);
            this.Controls.Add(this.Cardpicbx8);
            this.Controls.Add(this.Cardpicbx7);
            this.Controls.Add(this.Splitlbl);
            this.Controls.Add(this.doublelbl);
            this.Controls.Add(this.split_btn);
            this.Controls.Add(this.Double_btn);
            this.Controls.Add(this.Gameroverbtn);
            this.Controls.Add(this.quitlbl);
            this.Controls.Add(this.newrndbtn);
            this.Controls.Add(this.Cardpctbx6);
            this.Controls.Add(this.AIcardpicbx3);
            this.Controls.Add(this.AIcardpicbx2);
            this.Controls.Add(this.AIcardpicbx1);
            this.Controls.Add(this.AIwinnerlbl);
            this.Controls.Add(this.uwinnerlbl);
            this.Controls.Add(this.winnerlbl);
            this.Controls.Add(this.Cardpctbx5);
            this.Controls.Add(this.Cardpctbx4);
            this.Controls.Add(this.Cardpctbx3);
            this.Controls.Add(this.Cardpctbx2);
            this.Controls.Add(this.cardpctbx1);
            this.Controls.Add(this.Uhandttllbl);
            this.Controls.Add(this.AIhandttllbl);
            this.Controls.Add(this.betlbl);
            this.Controls.Add(this.total_lbl);
            this.Controls.Add(this.runbet_lbl);
            this.Controls.Add(this.chipbtn10);
            this.Controls.Add(this.chipbtn50);
            this.Controls.Add(this.chipbtn100);
            this.Controls.Add(this.chipbtn500);
            this.Controls.Add(this.chipbtn5);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.Ucardlbl);
            this.Controls.Add(this.AIcardlbl);
            this.Controls.Add(this.sticklbl);
            this.Controls.Add(this.Hitlbl);
            this.Controls.Add(this.deallbl);
            this.Controls.Add(this.stickbtn);
            this.Controls.Add(this.hitbtn);
            this.Controls.Add(this.dealbtn);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Boardfrm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Board";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Boardfrm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cardpctbx1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cardpctbx2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cardpctbx3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cardpctbx4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cardpctbx5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AIcardpicbx1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AIcardpicbx2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AIcardpicbx3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cardpctbx6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cardpicbx7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cardpicbx8)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button dealbtn;
        private System.Windows.Forms.Button hitbtn;
        private System.Windows.Forms.Button stickbtn;
        private System.Windows.Forms.Label deallbl;
        private System.Windows.Forms.Label Hitlbl;
        private System.Windows.Forms.Label sticklbl;
        private System.Windows.Forms.Label AIcardlbl;
        private System.Windows.Forms.Label Ucardlbl;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button chipbtn5;
        private System.Windows.Forms.Button chipbtn500;
        private System.Windows.Forms.Button chipbtn100;
        private System.Windows.Forms.Button chipbtn50;
        private System.Windows.Forms.Button chipbtn10;
        private System.Windows.Forms.Label runbet_lbl;
        private System.Windows.Forms.Label total_lbl;
        private Label betlbl;
        private TextBox AIhandttllbl;
        private TextBox Uhandttllbl;
        private PictureBox cardpctbx1;
        private PictureBox Cardpctbx2;
        private PictureBox Cardpctbx3;
        private PictureBox Cardpctbx4;
        private PictureBox Cardpctbx5;
        private Label winnerlbl;
        private Label uwinnerlbl;
        private Label AIwinnerlbl;
        private PictureBox AIcardpicbx1;
        private PictureBox AIcardpicbx2;
        private PictureBox AIcardpicbx3;
        private PictureBox Cardpctbx6;
        private Button newrndbtn;
        private Label quitlbl;
        private Button Double_btn;
        private Button split_btn;
        private Label doublelbl;
        private Label Splitlbl;
        private PictureBox Cardpicbx7;
        private PictureBox Cardpicbx8;
        private TextBox uhand2txtbx;
        private Label label1;
        private Label splituwinlbl;
        private Button Gameroverbtn;
    }
}