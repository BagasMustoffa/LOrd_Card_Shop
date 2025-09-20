using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Repository
{
    public class DatabaseSingleton
    {
        static Database1Entities db = null;

        private DatabaseSingleton()
        {

        }

        public static Database1Entities GetInstance()
        {
            if (db == null)
            {
                db = new Database1Entities();
            }

            return db;
        }
    }
}