using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blackjack_coursework
{
    internal class Hand
    {
        private readonly List<Card> DealtCards = new List<Card>();
        private int totalValue;
        // constructor creates an empty hand with a default value of 0 
        public Hand()
        {
            totalValue = 0; // hand total
        }
        public void add(Card cards) // add a card to a hard and update total
        {
            DealtCards.Add(cards);
            totalValue+= cards.getValue();
        }
        public void remove() 
        { 
            DealtCards[1] = null; 
            totalValue = DealtCards[0].getValue(); // total value is set to just the inital card value 
        } // empties second card so handtotal can be accurate
        public int getTotalValue() 
        {
            // getter to get total value and return 
            return totalValue;
        }

    }
}
