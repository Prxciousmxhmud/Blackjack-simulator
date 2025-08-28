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
    public partial class Instructions : Form
    {
        public Instructions()
        {
            InitializeComponent();
        }

        private void retun_to_menu_Click(object sender, EventArgs e)
        {
            BlkJMenu_Frm menuFrm = new BlkJMenu_Frm();
            this.Hide();
            menuFrm.ShowDialog();
            this.Close();
        }
    }
}
