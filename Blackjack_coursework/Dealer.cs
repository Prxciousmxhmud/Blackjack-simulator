using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blackjack_coursework
{
    internal class Dealer
    {
        private bool Deal;
        private bool Stick;
        public Dealer() 
        { 
           Deal  = true;
            Stick = false;
        }

        public bool dealcard(Hand AI)
        {
            if (AI.getTotalValue() < 12) 
            { return true; }
            else
            {
                return false;   
            }
        }
    }
}
