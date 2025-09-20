using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Repository
{
    public class IdRepository
    {
        private static Database1Entities db = DatabaseSingleton.GetInstance();
        public static int getId(String username, String password)
        {
            return (from User in db.Users where User.UserName.Equals(username) && User.UserPassword.Equals(password) select User.UserId).FirstOrDefault();
        }
    }
}