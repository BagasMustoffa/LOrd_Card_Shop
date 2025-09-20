using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.View.Customer
{
    public class CardView
    {
        public int CardId { get; set; }
        public string CardName { get; set; }
        public double CardPrice { get; set; }
        public string CardDesc { get; set; }
        public string CardType { get; set; }
        public string isFoil { get; set; }
    }
}