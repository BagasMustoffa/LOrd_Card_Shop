using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Factory
{
    public class CardFactory
    {
        public static Card Create(int Id, string Name, int Price, string Desc, string Type, byte[] isFoil)
        {
            Card card = new Card();
            card.CardId = Id;
            card.CardName = Name;
            card.CardPrice = Price;
            card.CardDesc = Desc;
            card.CardType = Type;
            card.isFoil = isFoil;
            return card;
        }
    }
}