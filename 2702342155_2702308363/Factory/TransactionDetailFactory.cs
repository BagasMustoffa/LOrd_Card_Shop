using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Factory
{
    public class TransactionDetailFactory
    {
        public static TransactionDetail Create(int TransactionId, int CardId, int Quantity)
        {
            TransactionDetail Transactiondetail = new TransactionDetail();
            Transactiondetail.TransactionId = TransactionId;
            Transactiondetail.CardId = CardId;
            Transactiondetail.Quantity = Quantity;
            return Transactiondetail;
        }
    }
}