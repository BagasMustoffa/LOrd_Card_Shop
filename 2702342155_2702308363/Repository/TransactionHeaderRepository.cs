using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Repository
{
    public class TransactionHeaderRepository
    {
        Database1Entities db = DatabaseSingleton.GetInstance();
        public List<TransactionHeader> getTransactionAdmin()
        {
            return (from x in db.TransactionHeaders select x).ToList();
        }

        public List<TransactionHeader> getTransactionCustomer(int id)
        {
            return (from x in db.TransactionHeaders where x.CustomerId == id select x).ToList();
        }

        public static List<TransactionHeader> GetTransaction()
        {
            Database1Entities db = new Database1Entities();
            return db.TransactionHeaders.ToList();
        }

        public List<TransactionHeader> getUnhandledOrder()
        {
            return (from x in db.TransactionHeaders where x.Status.Equals("Belum Diurus") select x).ToList();
        }

        public List<TransactionHeader> getHandledOrder()
        {
            return (from x in db.TransactionHeaders where x.Status.Equals("Sudah Diurus") select x).ToList();
        }
    }
}