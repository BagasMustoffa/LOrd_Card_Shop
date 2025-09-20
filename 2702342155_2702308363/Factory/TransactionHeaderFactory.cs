using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Factory
{
    public class TransactionHeaderFactory
    {
        public static TransactionHeader Create(int Id, DateTime Date, int CustomerId, string Status)
        {
            TransactionHeader Transactionheader = new TransactionHeader();
            Transactionheader.TransactionId = Id;
            Transactionheader.TransactionDate = Date;
            Transactionheader.CustomerId = CustomerId;
            Transactionheader.Status = Status;
            return Transactionheader;
        }
    }
}