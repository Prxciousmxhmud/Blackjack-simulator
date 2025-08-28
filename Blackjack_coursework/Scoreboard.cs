using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Blackjack_coursework
{
    public partial class Scoreboard : Form
    {
        private BindingSource scoretable = new BindingSource();
        string file = Directory.GetCurrentDirectory() + @"\userscore.csv";

        public Scoreboard()
        {
            InitializeComponent();
            try
            {
                scoretable.DataSource = file;
                add();
                sort();
            }
            catch
            {
                string error = "Scoreboard not found";
                Errorfrm newError = new Errorfrm(error); // loads a new form informing user they can't access the form   
                newError.ShowDialog();
            }
        }
        private void return_to_menubtn_Click(object sender, EventArgs e)
        {
            BlkJMenu_Frm menu = new BlkJMenu_Frm();
            this.Hide();
            menu.ShowDialog();
            this.Close();
        }
        private void add()
        { 
            foreach(var item in File.ReadLines(file).Skip(1)) // reads each record in the file, save the headers 
            {
                scoresboard.Rows.Add(item.Split(','));
            }
        }
        private void sort()
        {
            scoresboard.Sort(Userscore, ListSortDirection.Descending);
                scoresboard.Rows[0].DefaultCellStyle.BackColor = Color.Goldenrod;  
        }
    }
}
