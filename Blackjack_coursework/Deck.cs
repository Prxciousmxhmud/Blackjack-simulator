using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blackjack_coursework
{
    internal class Deck 
    {
        // Deck attributes 
        // record to store card and card details 
        private Card[] PlayCards = new Card[52];
        private int Lastcard = 0;
        private bool CardtoDeal;
        public Deck() 
        {
            // declaring card attributes 
            string[] suits = { "Clubs", "Diamonds", "Spades", "Hearts" };
            string[] ranks = {"Ace","2", "3","4", "5", "6", "7","8","9","10","Jack","Queen","King"};
            int[] value = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 10, 10, 10 };
            // 13 cards for each suit 
            int count = 0;
            for (int i = 0; i< 4;i++)
            {
                for (int j = 0; j < 13; j++)
                {
                    // declaring a new card object and adding it to the 'deck'
                    PlayCards[count] = new Card(value[j],suits[i], ranks[j]);
                    count ++;
                }
            }
            Lastcard = PlayCards.Length - 1;
            CardtoDeal = true;
        }
        // method to shuffle cards 
        public void shuffle()
        {
            Random r = new Random();
            int rand = 0;
            // will temporarily store a card
            Card temp;
            for (int i = PlayCards.Length - 1; i >= 0; i--)
            {
                rand = r.Next(0, 52);
                // swaps card with random card from deck 
                temp = PlayCards[i]; // temporarily store card from location i
                PlayCards[i] = PlayCards[rand]; // card in location i is relaced with card from random place in deck 
                PlayCards[rand] = temp; // current card is stored in random location 
            }
        }
        // method to deal a card 
        public Card DealCard()
        {
            Card Dealtcard;
            // check contents of deck 
            if (Lastcard >= 0) // checks if deck is empty 
            {
                // removes card and updates counter variable 
                Dealtcard = PlayCards[Lastcard];
                Lastcard--;
            }
            else
            {
                CardtoDeal = false;
                Dealtcard = new Card(0, "null", "null"); // error message to show there are no more cards & game should end 
            }    
            return Dealtcard;
        }
        // getters 
        public bool getcardtodeal()
        { return CardtoDeal; } // returns if there is still card in the deck

        public Image displaycard(Card dealtcard) // displays the image equivalent of the card based on card attributes 
        {
            if (dealtcard.getSuit()== "Clubs")
            {
                if (dealtcard.getValue() == 1)
                {
                    return Properties.Resources.Ace_of_clubs;
                }
                else if (dealtcard.getValue() == 2)
                {
                    return Properties.Resources._2_of_clubs;
                }
                else if (dealtcard.getValue() == 3)
                {
                    return Properties.Resources._3_of_clubs;
                }
                else if (dealtcard.getValue() == 4)
                {
                    return Properties.Resources._4_of_clubs;
                }
                else if (dealtcard.getValue() == 5)
                {
                    return Properties.Resources._5_of_clubs;
                }
                else if (dealtcard.getValue() == 6)
                {
                    return Properties.Resources._6_of_clubs;
                }
                else if (dealtcard.getValue() == 7)
                {
                    return Properties.Resources._7_of_clubs;
                }
                else if (dealtcard.getValue() == 8)
                {
                    return Properties.Resources._8_of_clubs;
                }
                else if (dealtcard.getValue() == 9)
                {
                    return Properties.Resources._9_of_clubs;
                }
                else if (dealtcard.getRank() == "10")
                {
                    return Properties.Resources._10_of_clubs;
                }
                else if (dealtcard.getRank() == "Jack")
                {
                    return Properties.Resources.jack_of_clubs;
                }
                else if (dealtcard.getRank() == "Queen")
                {
                    return Properties.Resources.Queen_of_clubs;
                }
                else if (dealtcard.getRank() == "King")
                {
                    return Properties.Resources.King_of_clubs;
                }
            }
            else if (dealtcard.getSuit() == "Spades")
            {
                if (dealtcard.getValue() == 1)
                {
                    return Properties.Resources.Ace_of_spades;
                }
                else if (dealtcard.getValue() == 2)
                {
                    return Properties.Resources._2_of_spades;
                }
                else if (dealtcard.getValue() == 3)
                {
                    return Properties.Resources._3_of_spades;
                }
                else if (dealtcard.getValue() == 4)
                {
                    return Properties.Resources._4_of_spades;
                }
                else if (dealtcard.getValue() == 5)
                {
                    return Properties.Resources._5_of_spades;
                }
                else if (dealtcard.getValue() == 6)
                {
                    return Properties.Resources._6_of_spades;
                }
                else if (dealtcard.getValue() == 7)
                {
                    return Properties.Resources._7_of_spades;
                }
                else if (dealtcard.getValue() == 8)
                {
                    return Properties.Resources._8_of_spades;
                }
                else if (dealtcard.getValue() == 9)
                {
                    return Properties.Resources._9_of_spades;
                }
                else if (dealtcard.getRank() == "10")
                {
                    return Properties.Resources._10_of_spades;
                }
                else if (dealtcard.getRank() == "Jack")
                {
                    return Properties.Resources.jack_of_spades;
                }
                else if (dealtcard.getRank() == "Queen")
                {
                    return Properties.Resources.queen_of_spades;
                }
                else if (dealtcard.getRank() == "King")
                {
                    return Properties.Resources.king_of_spades;
                }
            }
            else if (dealtcard.getSuit() == "Hearts")
            {
                if (dealtcard.getValue() == 1)
                {
                    return Properties.Resources.Ace_of_hearts;
                }
                else if (dealtcard.getValue() == 2)
                {
                    return Properties.Resources._2_of_hearts;
                }
                else if (dealtcard.getValue() == 3)
                {
                    return Properties.Resources._3_of_hearts;
                }
                else if (dealtcard.getValue() == 4)
                {
                    return Properties.Resources._4_of_hearts;
                }
                else if (dealtcard.getValue() == 5)
                {
                    return Properties.Resources._5_of_hearts;
                }
                else if (dealtcard.getValue() == 6)
                {
                    return Properties.Resources._6_of_hearts;
                }
                else if (dealtcard.getValue() == 7)
                {
                    return Properties.Resources._7_of_hearts;
                }
                else if (dealtcard.getValue() == 8)
                {
                    return Properties.Resources._8_of_hearts;
                }
                else if (dealtcard.getValue() == 9)
                {
                    return Properties.Resources._9_of_hearts;
                }
                else if (dealtcard.getRank() == "10")
                {
                    return Properties.Resources._10_of_hearts;
                }
                else if (dealtcard.getRank() == "Jack")
                {
                    return Properties.Resources.Jack_of_hearts;
                }
                else if (dealtcard.getRank() == "Queen")
                {
                    return Properties.Resources.Queen_of_hearts;
                }
                else if (dealtcard.getRank() == "King")
                {
                    return Properties.Resources.King_of_hearts;
                }
            }
            else if (dealtcard.getSuit() == "Diamonds")
            {
                if (dealtcard.getValue() == 1)
                {
                    return Properties.Resources.Ace_of_diamonds;
                }
                else if (dealtcard.getValue() == 2)
                {
                    return Properties.Resources._2_of_diamonds;
                }
                else if (dealtcard.getValue() == 3)
                {
                    return Properties.Resources._3_of_diamonds;
                }
                else if (dealtcard.getValue() == 4)
                {
                    return Properties.Resources._4_of_diamonds;
                }
                else if (dealtcard.getValue() == 5)
                {
                    return Properties.Resources._5_of_diamonds;
                }
                else if (dealtcard.getValue() == 6)
                {
                    return Properties.Resources._6_of_diamonds;
                }
                else if (dealtcard.getValue() == 7)
                {
                    return Properties.Resources._7_of_diamonds;
                }
                else if (dealtcard.getValue() == 8)
                {
                    return Properties.Resources._8_of_diamonds;
                }
                else if (dealtcard.getValue() == 9)
                {
                    return Properties.Resources._9_of_diamonds;
                }
                else if (dealtcard.getRank() == "10")
                {
                    return Properties.Resources._10_of_diamonds;
                }
                else if (dealtcard.getRank() == "Jack")
                {
                    return Properties.Resources.Jack_of_diamonds;
                }
                else if (dealtcard.getRank() == "Queen")
                {
                    return Properties.Resources.queen_of_diamonds;
                }
                else if (dealtcard.getRank() == "King")
                {
                    return Properties.Resources.King_of_diamonds;
                }
            }
          return Properties.Resources.blank_card;
        }

    }
}
