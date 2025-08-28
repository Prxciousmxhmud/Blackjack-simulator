using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Blackjack_coursework
{
    public partial class BlkJMenu_Frm : Form
    {
         private bool userentered = false;
        string username;
        string error;
       bool unameerrorcheck = false;
        string FileName = Directory.GetCurrentDirectory() + @"\userscore.csv";

        public BlkJMenu_Frm()
        {
            InitializeComponent();
            nametxtbx.Text = "enter name"; 
        }
        private void playbtn_Click_1(object sender, EventArgs e)
        {
            // checks if username has been entered 
            if (userentered == false)
            {
                username = "user1"; // if not sets username to default 
            }         
            else
            {
                username = nametxtbx.Text;
            }    
            // opens board form 
            Boardfrm newboard = new Boardfrm(username, userentered);
            this.Hide();
            newboard.ShowDialog();
            this.Close();
        }
        // empty's name text box so user can enter their name
        private void nametxtbx_hover(object sender, EventArgs e)
        {
           nametxtbx.Text = string.Empty;
       }
        // displays error message if username not entered
        private void playbtn_mousehover(object sender, EventArgs e) // create flowchart 
        {
            // checks if error message has already been output            
                if (nametxtbx.Text == string.Empty || nametxtbx.Text == "enter name") // checks if username has been entered
                {
                    userentered = false;
                    if (unameerrorcheck == false)    // checks if error message has already been output 
                    {
                        error = "no username";
                        Errorfrm newError = new Errorfrm(error);
                        newError.ShowDialog();
                        unameerrorcheck = true;// sets error message check to true
                    } 
                }
                else
                {
                    userentered = true; // after the error message has been checked, if user puts name after, doesn't consider it; needs to allow for fixx to error
                }
        }
        private void Quitbtn_click(object sender, EventArgs e)
        {
            this.Close(); // allows the user to easily exit the system 
        }
        private void Scoreboardbtn_click(object sender, EventArgs e)
        {
            createscorebaord();        // reads from scoreboard file
            Scoreboard scores = new Scoreboard();
            scores.ShowDialog();
        }
        public void createscorebaord() // opens the csv file  
        {
            try // error handling 
            {
                TextReader scorefile = new StreamReader(FileName); // to read from file 
                string line;
                string[] row = new string[5]; 
                while ((line = scorefile.ReadLine()) != null)
                {
                    row = line.Split(','); // splits the line by the comma so it can be stored in spreadsheet daatabase 
                }
                scorefile.Close();
            }
            catch // if the file fails to open, catch sequence occurs
            {
                string error = "Scoreboard not found";
                Errorfrm newError = new Errorfrm(error); // loads a new form informing user they can't access the form   
                newError.ShowDialog();
            }
        }
        public string getfilename()
        { // getter returns file name: path plus file name 
            return FileName;
        }
        private void Instructbtn_Click(object sender, EventArgs e) // opens instructions form when instructions button is clicked. 
        {
            Instructions instruct = new Instructions();
            this.Hide();
            instruct.ShowDialog();
            this.Close();
        }
    }
}
