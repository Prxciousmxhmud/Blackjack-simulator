using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blackjack_coursework
{
    internal class Card
    {
        // card attributes 
        private int Value;
        private string Suit;
        private string Rank;
        // constructor that assigns input info to attributes 
        public Card(int val, string suitname, string rank)
        {
            Value = val;
            Suit = suitname;
            Rank = rank;
        }
        // getters 
        public int getValue() // returns the value of the card 
        {
            return Value;
        }
        public string getSuit() // Returns value of suit 
        {
            return Suit;
        }
        public string getRank() // returns the value of the rank 
        {
            return Rank;
        }
    }
}
