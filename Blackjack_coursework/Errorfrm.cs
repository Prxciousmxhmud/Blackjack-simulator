using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Blackjack_coursework
{
    public partial class Errorfrm : Form
    {
           public Errorfrm(string check)
        {
            InitializeComponent();
            // based on error output corresponding text 
            if (check == "no username")
            {
                noname();
            }
            else if (check == "Quit")
            {
                quit();
            }
            else if (check == "cannot bet that amount")
            {
                notenoughfunds();
            }
            else if (check == "GAME END")
            {
                endofrounds();
            }
            else if (check == "Scoreboard not found")
            {
                scoreboarderror();
            }
            else if (check == "Out of cards") 
            {
                outofcards();
            }
            else if (check =="Must stick")
            {
                muststick();
            }
        }
        private void closebtn_click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void noname()
        {
            Errortxtbx.Text = "With no username, none of your scores can be saved";
        }
        public void notenoughfunds()
        {
            Errortxtbx.Text = "Not enough funds";
        }
        public void endofrounds()
        {
            Errortxtbx.Text = "GAME OVER";
        }
        public void quit()
        {
            Errortxtbx.Text = "By quitting prematurely, your scores, won't be saved";
        }
        // for if the file code is not found 
        private void scoreboarderror()
        {
            Errortxtbx.Text = "Sorry the scoreboard isn't opening try reloading the solution";
        }
        private void outofcards()
        {
            Errortxtbx.Text = "Can't deal more cards, deck is empty";
        }
        public void muststick() // user can't deal anymore cards, limited cards for stick
        {
            Errortxtbx.Text = "Out of card spaces, you must stick";
        }
    }
}
