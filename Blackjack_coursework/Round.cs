using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Blackjack_coursework
{
    internal class Round
    {
        // attributes
        private Deck deck = new Deck();
        private int Bet;
        private int Runningbet;
        // betting total; next card = 1 (clear card spaces); (clear total and winner labels);  
        public Round()
        {
            deck.shuffle();
 Bet = 0 ;
        }
        // getters 
        public int getBet() {  return Bet; }
        public int getRunningbet() {  return Runningbet; }
        // setters 
        public void setBet(int bet) { Bet += bet; }
        public void setrunningbet (int runningbet) { Runningbet += runningbet; }
        public string checkwinner(Hand User, Hand AI) // takes the user and AI hand as parameters 
        {
            if(User.getTotalValue() > AI.getTotalValue()) // checks which hand has the greater value 
            {
                return "User"; // returns the winner 
            }
            else if (User.getTotalValue() < AI.getTotalValue()) { return "AI"; }
            else { return "draw"; } // is the hands have the same value, neither win or lose (draw) 
        }
        public string blackjackcheck(int uhandttl, int AIhandttl)
        {
if (uhandttl == 21) { return "User"; }
else if (AIhandttl == 21) { return "AI"; }
else { return null; }
        }

    }
}
