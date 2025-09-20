using _2702342155_2702308363.Model;
using _2702342155_2702308363.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Handler
{
    public class TransactionHandler
    {
        public static List<TransactionHeader> GetTransactionList()
        {
            return TransactionHeaderRepository.GetTransaction();
        }
    }
}