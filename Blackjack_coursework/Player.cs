using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Blackjack_coursework
{
     internal class Player
    {
        private string Name;
        private float Score;
        public Player(string playername) 
        {
           Name = playername; // protypes 2/3: can store user name and use query search
                              // to try and guess who the user is based on what they enter 
                              // will become a drop down table so can allign user's name to saved information
            Score = 7000;
        }
        // getters 
        public string getName() { return Name; } // to retrieve player name 
        public float getScore() { return Score; } // to retrieve player score
        // setter 
        public void setScore(float uscore) // updates player's current score 
        {
          
          Score += uscore; 
            
        }
    }
}
