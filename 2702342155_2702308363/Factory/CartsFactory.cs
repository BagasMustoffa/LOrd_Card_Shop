using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Factory
{
    public class CartsFactory
    {
        public static Cart Create(int Id, int CardId, int UserId, int Quantity)
        {
            Cart cart = new Cart();
            cart.CartId = Id;
            cart.CardId = CardId;
            cart.UserId = UserId;
            cart.Quantity = Quantity;
            return cart;
        }

        public static Cart getterSetter(Cart cart, int Id, int CardId, int UserId, int Quantity)
        {
            cart.CartId = Id;
            cart.CardId = CardId;
            cart.UserId = UserId;
            cart.Quantity = Quantity;
            return cart;
        }

        public static Cart getCart(int Id)
        {
            Database1Entities db = new Database1Entities();
            return (from x in db.Carts where x.CartId == Id select x).FirstOrDefault();
        }
    }
}