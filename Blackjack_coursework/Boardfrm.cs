using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Blackjack_coursework
{
    public partial class Boardfrm : Form
    {
        Player user;
        string Uname;
        Round newround = new Round();
        Game game0 = new Game();
        Deck deck = new Deck();
        Hand uhand = new Hand();
        Hand hand2 = new Hand(); // hand for when user splits 
        Hand AIhand = new Hand();
        Dealer AI = new Dealer();
        Card currentcard; // the current card being dealt 
        Card AIcurrentcard; // AI card that was just dealt 
        int nextcard = 1;// stores the next card space to be displayed 
        int chipvalue = 0; // holds the value of a chip 
        int round = 7; // no of rounds user plays 
        bool split; // checks if user has decided to split
        Card lastcard; Card firstcard; // hold the inital deal if user decides to split
        int AInextcard = 1;
        int runbet = 0;// allows for winnings/losses to carry on across rounds. 
        bool quitcheck = false; // checks if the quit warning has been shown
        bool Userentered;
        int splitcount = 1; // stick button should move to the else condition when stick is clicked a second time when split is in action 
        public Boardfrm(string username, bool userentered)
        {
            InitializeComponent();
            deck.shuffle();
            user = new Player(username);
            Userentered = userentered;
            // inital appearance, what shows on the board form 
            updatettls();
            Ucardlbl.Text = username + "'s card space";
            betlbl.Text = "Bet: 0";
            Uhandttllbl.Text = "0";
            AIhandttllbl.Text = "0";
            uwinnerlbl.Text = string.Empty; AIwinnerlbl.Text = string.Empty;splituwinlbl.Text = string.Empty; // winner labels are empty
            // decisions are based on bets and so user cannot have access to them yet 
            hitbtn.Visible = false; Hitlbl.Visible = false;
            stickbtn.Visible = false; sticklbl.Visible = false;
            dealbtn.Enabled = false; // can't deal until bets have been made 
            Uname = username;
        }
        private void dealbtn_Click(object sender, EventArgs e)
        {
            dealbtn.Enabled = false; // can't click to deal again 
            chipbtn5.Enabled = false; chipbtn10.Enabled = false; chipbtn50.Enabled = false; chipbtn100.Enabled = false; chipbtn500.Enabled = false; // can't make bets again 
            hitbtn.Visible = true; Hitlbl.Visible = true; // can see hit 
            stickbtn.Visible = true; sticklbl.Visible = true;// can see stick 
            hitbtn.Enabled = true; stickbtn.Enabled = true;// can use the buttons 
            showcard();
            showcard();
            AIshowcard();
            // deals AI card
            AIcardpicbx2.Image = Properties.Resources.blank_card;// doesn't show the user AI's second card as seen in the Envavo system
        Showdblbtn();
        }
        //public Card GetAIlastcard()
        //{
        //    return lastcard;
        //}
        public void Canplay() // once bet has been made, user can deal 
        {
            dealbtn.Enabled = true;
        }
        // once betting chip has been clicked, amount is deducted from total and amount is added to bet total
        // create procedure that takes the chip value and performs the actions in subroutines to remove redundant code 
        private void chipbtn5_click(object sender, EventArgs e)
        {
            chipvalue = 5;
            bet(chipvalue);
        }
        private void chipbtn10_click(object sender, EventArgs e)
        {
            chipvalue = 10;
            bet(chipvalue);
        }
        private void chipbtn50_click(object sender, EventArgs e)
        {
            chipvalue = 50;
            bet(chipvalue);
        }
        private void chipbtn100_click(object sender, EventArgs e)
        {
            chipvalue = 100;
            bet(chipvalue);
        }
        private void chipbtn500_click(object sender, EventArgs e)
        {
            chipvalue = 500;
            bet(chipvalue);
        }
        public bool Checkbet()
        {
            if (chipvalue > user.getScore())
            {
                // user cannot bet greater than their score  
                Errorfrm newerror = new Errorfrm("cannot bet that amount");
                newerror.ShowDialog();
                return false;
            }
            return true;
        }
        private void hitbtn_click(object sender, EventArgs e)
        {
            if (nextcard == 9 && split == false)// user is limited to 8 cards and so cannot deal more cards.
            {
                hitbtn.Enabled = false;
                Errorfrm newerror = new Errorfrm("cannot deal more cards");
                newerror.ShowDialog();
            }
            else if (deck.getcardtodeal() == false) // checks if card to deal is the last card
            {
                Errorfrm newerror = new Errorfrm("Out of cards");
                newerror.ShowDialog();
                gameOver(); // ends game 
            }
            else if  (split == true && nextcard >= 5)
            {
                if (nextcard == 5)
                {
                    Errorfrm error = new Errorfrm("Must stick"); // user can't deal more cards, as rest of cards are used for second hand 
                    error.ShowDialog();
                    hitbtn.Enabled = false;
                }
                else if(nextcard == 9)
                {
                    nextcard = 5; // card box five is at the end of second hand.
                    splitshowcard();// shows card 
                    Checkblackjackwinner();// checks for win
                    hitbtn.Enabled = false; // can't hit any more cards 
                    nextcard = 9;
                    split = false; // user can't split again 
                }
                else
                {
                    splitshowcard();
                    Checkblackjackwinner();
                }
            }
            else
            { showcard();
                // constant check 
                Checkblackjackwinner();
            }
        }
        private void stickbtn_click(object sender, EventArgs e)
        {
            Checkblackjackwinner(); // checks blackjack and bust 
            if (split == true && splitcount < 2)
            {
                // allow second hand to be play
                nextcard = 7;
                splitcount++;
            }
            else
            {
                AIcardpicbx3.Visible = true; // Can see cards boxes; made inviisble as they obstruct parts of the screen 
                hitbtn.Enabled = false; stickbtn.Enabled = false;
                // AI second card is dealt
                AIshowcard();
                dealAIcard(); // AI decision
                              // checks the winner 
            }
            if (newrndbtn.Visible == false) // checks if hand has been found as blackjack/bust
            {
                if (newround.checkwinner(handcheck(), AIhand) == "User")
                {
                    userwinner();
                }
                else if (newround.checkwinner(handcheck(), AIhand) == "AI")
                {
                    AIwinner();
                }
                else if (newround.checkwinner(handcheck(), AIhand) == "draw")
                {
                    draw();
                }
            }
            endround();
        }
        private Hand handcheck()
        {
            if (split == true && splitcount == 2)
            {
                return hand2;// if user has split and has chosen to stick 2x 
            }
            else
            {
                return uhand;
            }
        }
        private Label returnlbl()
        {
            if (handcheck() == hand2)
            {
                return splituwinlbl;
            }
            else
            {
                return uwinnerlbl;
            }    
        }
        public void userwinner()
        {
            returnlbl().Text = "Winner";
            game0.setUwin(2);
            user.setScore(2 * newround.getBet());// matches the user bet if they just win 
            updatettls();// change is updated on user screen 
            showruningbet();
            endround();
        }
        public void AIwinner()
        {
            AIwinnerlbl.Text = "Winner";
            game0.setAIwin(2);// AI gets 2 points for winning 
            showruningbet();
            endround() ;
        }
        public void draw()
        {
            AIwinnerlbl.Text = "draw"; game0.setAIwin(1);
            returnlbl().Text = "draw"; game0.setUwin(1);
            // both AI and user get 1 point for winning 
            user.setScore(newround.getBet());// User gains their bet back
            showruningbet();
            endround();
        }
        public PictureBox usercardtodisplay()
        {
            // checks what card is next and chooses that picture box so card can be displayed in the next pic bx
            if (nextcard == 1)
            {
                return cardpctbx1;
            }
            else if (nextcard == 2)
            {
                return Cardpctbx2;
            }
            else if (nextcard == 3)
            { return Cardpctbx3; }
            else if (nextcard == 4)
            { return Cardpctbx4; }
            else if (nextcard == 5 && !(split == true)) // to make sure 
            {
                return Cardpctbx5;
            }
            else if (nextcard == 6)
            {
                return Cardpctbx6;
            }
            else if(nextcard == 7)
            {
                return Cardpicbx7;
            }
            else
            {
                return Cardpicbx8; // last card avaialble to the user 
            }                 
            // else should be null value 
        }
        public void showcard()
        {          
            currentcard = deck.DealCard(); // deals a new card 
            usercardtodisplay().Image = deck.displaycard(currentcard); // displays the image based on the value of that card 
            uhand.add(currentcard); // adds the card to hand 
            Uhandttllbl.Text = Convert.ToString(uhand.getTotalValue()); // shows hand total
            if (nextcard < 3)
            { // stores the first 2 cards, so can be used to split if needed.
                if (nextcard == 1)
                {
                    firstcard = currentcard;
                }
                else
                {
                    lastcard = currentcard;
                    Showdblbtn();
                    showsplitbtn();
                }
            } 
            nextcard++; // iterates to the next card, so next card shown is in the next picture box 
        }        
        public void splitshowcard() // values are deferred to second hand label and hand total. 
        {
            currentcard = deck.DealCard(); // deals a new card 
            usercardtodisplay().Image = deck.displaycard(currentcard); // displays the image based on the value of that card 
            hand2.add(currentcard); // adds the card to hand 
            uhand2txtbx.Text = Convert.ToString(hand2.getTotalValue()); // shows hand total in second hand bx
            nextcard++;                                                            
        }
        // same as showcard; only for AI
        public void AIshowcard()
        {
            AIcurrentcard = deck.DealCard();
            AIcardspace().Image = deck.displaycard(AIcurrentcard);
            AIhand.add(AIcurrentcard);
            AIhandttllbl.Text = Convert.ToString(AIhand.getTotalValue());
            AInextcard++;
        }
        public Button btn(int chipvalue)
        // returns button of coreesponding value to chipvalue 
        {
            if (chipvalue == 5)
            {
                return chipbtn5;
            }
            else if (chipvalue == 10)
            {
                return chipbtn10;
            }
            else if (chipvalue == 50)
            {
                return chipbtn50;
            }
            else if (chipvalue == 100)
            {
                return chipbtn100;
            }
            else
            {
                return chipbtn500;
            }
        }
        public void bet(int chipvalue)
        {
            if (Checkbet() == false) // bet is more than funds 
            {
                btn(chipvalue).Enabled = false; // disables btn 
                if (user.getScore() < 5) { gameOver(); } // checks if user has the minimum funds needed to bet 
            }
            else
            {
                user.setScore(-chipvalue); // takes away the total of the bet from the user total
                newround.setBet(chipvalue); // calculates how much they have in total of the game (loss and winnings)  
                updatebetlbls();
                updatettls();// shows how much they've made/ lost each game
                Canplay(); // enables the deal btn
            }
        }
        // procedure to show running bet 
        public void showruningbet()
        {
            runbet = newround.getBet(); // store bet total 
            newround.setrunningbet(runbet); // set running bet to bet from last round. 
            runbet_lbl.Visible = true; // show the running bet label 
            runbet_lbl.Text = "Running Bet: " + newround.getRunningbet();
        }
        // procedure to start a new round 
        public void new_round()
        {
            // round is set to 7; user plays 7 rounds in one game 
            if (round > 0 && user.getScore() > 5)
            {
                runbet = newround.getRunningbet(); // store bet total from last round
                round--;
                newround = new Round();                
                newround.setrunningbet(runbet); // set running bet to bet from last round. 
                reset();
            }
            else
            {
                gameOver();
            }
        }
        // User picks when to end the game, so solution doesn't go straight to the menu form when game ends 
        // user can see who the overal winner is 
        // button gameend 
        public void gameOver()
        {
            // if rounds end; user is told the game have finished and told the winner
            string error = "GAME END";
            Errorfrm newError = new Errorfrm(error);
            newError.ShowDialog();
            newround.setrunningbet(newround.getBet());
            runbet_lbl.Visible=true;    
            runbet_lbl.Text = "Running Bet " + newround.getRunningbet();
            if (game0.overallwinner() == "User")
            {
                uwinnerlbl.Text = "YOU'VE WON THIS GAME";
            }
            else if (game0.overallwinner() == "DRAW")
            {
                uwinnerlbl.Text = "DRAW!";
                AIwinnerlbl.Text = "DRAW!";
            }
            else { AIwinnerlbl.Text = "DEALER WINS"; }
            if (Userentered == true)
            {
                BlkJMenu_Frm blj = new BlkJMenu_Frm();
                game0.Writetoscore(Userentered,quitcheck,Uname, blj.getfilename(), user.getScore(), newround.getRunningbet());
                // writes user stats to scoreboard 
            }
            Gameroverbtn.Visible = true; // allows the user to exit the board in their own time. 
        }
        public void reset()
        {
            // resets cards and labels so user can play a new round 
            nextcard = 1;
            AInextcard = 1;
            while (nextcard < 9)
            {
                usercardtodisplay().Image = null;
nextcard++;
            }
            Cardpctbx5.Location = new Point(708, 675); // returns cardpicturebox 5 to original location if user splits. 
            uhand2txtbx.Visible = false; // can't see second hand total 
            AIcardpicbx1.Image = null; AIcardpicbx2.Image = null; AIcardpicbx3.Image = null; // empty AI card spaces 
           AIcardpicbx3.Visible = false; // so boxes don't obstruct objects of screen 
            nextcard = 1;
            betlbl.Text = "Bet: 0"; runbet_lbl.Visible = false; // running bet shown at the end of each round. 
            Uhandttllbl.Text = "0";
            AIhandttllbl.Text = "0";
            uwinnerlbl.Text = string.Empty; AIwinnerlbl.Text = string.Empty; splituwinlbl.Text = string.Empty;
            chipbtn5.Enabled = true; chipbtn10.Enabled = true; chipbtn50.Enabled = true; chipbtn100.Enabled = true; chipbtn500.Enabled = true;
            split = false; // reset split checks
            splitcount = 0;
            Showdblbtn(); showsplitbtn();// extra buttons are made invisible to user 
            uhand = new Hand(); AIhand = new Hand(); // reset hand so user and AI start back at 0 
        }
        private void newrndbtn_Click(object sender, EventArgs e)
        {
            new_round(); // user plays another round 
            newrndbtn.Visible = false;
        }
        public void updatettls()
        // updates totals after each bet, and round
        {
            total_lbl.Text = "Total: " + user.getScore();
        }
        public void Checkblackjackwinner()
        {  
            // same check for when split is true 
            if (newround.blackjackcheck(handcheck().getTotalValue(), AIhand.getTotalValue()) == "User")
            {
                if (split == true && handcheck() == uhand) // immediately starts second hand
                {
                    nextcard = 6;
                }
                else
                {
                    endround(); // user can't stick 
                }
                returnlbl().Text = "BLACKJACK";
                game0.setUwin(3);// winning by blackjack is 3 points 
                dealAIcard();
                user.setScore((float)(newround.getBet() * 2.5)); // increases user bet by 50% and adds it to their score 
                updatettls();
                showruningbet();
            }
            else if (newround.blackjackcheck(handcheck().getTotalValue(), AIhand.getTotalValue()) == "AI")
            {
                AIwinnerlbl.Text = "BLACKJACK";
                game0.setAIwin(3);
                user.setScore((float)(newround.getBet() * - 0.5));// takes 50% off the user bet and takes it away their score 
                updatettls();
                showruningbet();
            }
            if (handcheck().getTotalValue() > 21) // user is bust 
            {
                returnlbl().Text = "BUST";
                AIshowcard(); // deals AI nextcard
                if( AIhand.getTotalValue() < 21)
                {
                    AIwinner();
                }
                else
                {
                    AIwinnerlbl.Text = "BUST";
                }
                endround();
            }
            else if (AIhand.getTotalValue() > 21) // AI is bust 
            {
                AIwinnerlbl.Text = "BUST";
                userwinner();
            }
        }
        private void endround()
        {
            if (split == false || splitcount == 2)
            {
                newrndbtn.Visible = true;
                hitbtn.Enabled = false; stickbtn.Enabled = false; // can't deal more cards 
            }
        }
        private void quit_click(object sender, EventArgs e)
        {
            if (quitcheck == true || Userentered == false) // checks if error form has been shown before or user decided not to store username
            {
                backtomenu();
            }
            else
            {
                string error = "Quit";
                Errorfrm newError = new Errorfrm(error); // loads a new error 
                newError.ShowDialog();
                quitcheck = true;
            }
            // game procedure to not add info to scoreboard 
        }
        public void backtomenu()
        {
            BlkJMenu_Frm menu = new BlkJMenu_Frm();
            this.Hide();
            menu.ShowDialog();
            this.Close();
            // closes board form and opens menu form 
        }
        public PictureBox AIcardspace()
        {
            if (AInextcard == 1)
            {
                return AIcardpicbx1;
            }
            else if (AInextcard == 2)
            { return AIcardpicbx2;}
            else
            {  return AIcardpicbx3; }
        }
        public void dealAIcard()
        {
            if (AI.dealcard(AIhand) == true) 
            { AIshowcard(); }
        }
        private void Boardfrm_FormClosing(object sender, FormClosingEventArgs e)
        {
            backtomenu(); // if user exits the form, are sent back to the menu 
        }
        public void updatebetlbls()
        {
            betlbl.Text = "Bet: " + newround.getBet(); // changes made show on screen 
        }
        private void Double_btn_Click(object sender, EventArgs e) // after hand exceeds 11, user shoul dno longer be able to see button 
        {
            int bet = newround.getBet(); // should only be able to double with the first deal 
            newround.setBet(bet);
            updatebetlbls();
            Double_btn.Enabled = false; // when used, cannot be used again. 
            user.setScore(-bet);
            updatettls(); // chnages are written to screen 
        }
        public void Showdblbtn()
        {
            if (uhand.getTotalValue() >= 9 && uhand.getTotalValue() <= 11) // if hand total is between 9 and 11 
            {
                Double_btn.Visible = true; Double_btn.Enabled=true;
                doublelbl.Visible = true; // user can see and use double button 
            }
            else
            {
                Double_btn.Visible = false; Double_btn.Enabled=false;
                doublelbl.Visible = false;
            }
        }
        public void showsplitbtn()
        {
            if (lastcard.getValue() == firstcard.getValue())
            {
                Splitlbl.Visible = true; split_btn.Enabled = true;
                split_btn.Visible = true;
            }
            else
            {
                split_btn.Visible = false; split_btn.Enabled = false;
                Splitlbl.Visible = false;
            }
        }
        private void split_btn_Click(object sender, EventArgs e)
        {
            split = true; // user can only hit on first 4 card spaces 
            split_btn.Enabled = false; // button can only be used once in a round 
            Cardpctbx5.Location = new Point(1343, 675);
            uhand2txtbx.Visible = true; // hand text box is visible
            bet(newround.getBet()); // doubles bet 
            hand2.add(lastcard);
            nextcard = 2; // when user chooses to hit, continues from second card 
            Cardpctbx2.Image = null; // empties second box image so another card can be dealt 
            uhand.remove(); Uhandttllbl.Text = Convert.ToString(uhand.getTotalValue());// need to remove previous card from card list 
            Cardpctbx6.Image = deck.displaycard(lastcard); // second card makes up new hand 
            uhand2txtbx.Text = Convert.ToString(hand2.getTotalValue());
            // seperate sequence of play, hand 2 
        }

        private void Gameroverbtn_Click(object sender, EventArgs e)
        {
            backtomenu();
        }

    }
}
// second hand labels need to be checked 
// option to go back on bets??? 
// instructions & settings - seperate forms 
// music? 
// procedure to check if split is true or not , then alternate the check of initial hand and second hand - instead of writing another procedure that does the same thing