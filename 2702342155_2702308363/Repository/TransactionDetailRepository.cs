using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Repository
{
    public class TransactionDetailRepository
    {
        Database1Entities db = DatabaseSingleton.GetInstance();

        public TransactionHeader findById(int id)
        {
            return (from x in db.TransactionHeaders where x.TransactionId == id select x).FirstOrDefault();
        }
    }
}