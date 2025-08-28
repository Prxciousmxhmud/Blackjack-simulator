using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Blackjack_coursework
{
    internal class Game
    {
        // blackjacks = 3 ptns; wins = 2 pnts; draw = 1 ptn; loss = 0; 
        private int AIwins; // opportunity to allow for different difficulties of the AI system 
        private int Uwins;
        private string winner;
        // overall winner; 
        public Game()
        {
            Deck game = new Deck(); // creates a new deck of cards 
            game.shuffle();// shuffles cards 
            AIwins = 0; Uwins = 0;
            winner = string.Empty;
        }
        // setters 
        public void setAIwin(int AIwin) { AIwins += AIwin; }
        public void setUwin(int Uwin) { Uwins += Uwin; }
        public string overallwinner()
        {
            // whichever has more wins, is the overall winner 
            if (Uwins > AIwins) { winner = "User"; } 
            else if (Uwins == AIwins) { winner = "DRAW"; }                                   // possible to implement an additional round to finalise a winner. best of 3 
            // if wins are the same, there is no winnner and result is a draw
            else { winner = "Dealer"; }
            return winner;
        }
        // at the end of each game/ prototype 3: add each info on round, have to increase number of spaces in row array to accomodate rounds  
        public void Writetoscore(bool usercheck, bool Quitcheck, string username, string Filename, float userscore, int runningbet) // to write to the scoreboard 
        {
            if (usercheck == true && Quitcheck == false) 
                // won't store scores if user doesn't enter a username; not add stats to scoreboard if user quits game 
            {
                TextWriter scorecvs = new StreamWriter(Filename, true);
                scorecvs.WriteLine($"{username},{userscore},{Uwins},{AIwins},{runningbet},{overallwinner()}");
                //  add time 
                // Linked tree for alphabetical order????
                scorecvs.Close();
            }
        }
    }
}
