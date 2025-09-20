using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Controller
{
    public class LoginVerify
    {
        public static String checkUsername(String username, String password)
        {
            String response = "True";
            if (username.Equals("") || password.Equals("")) response = "False";
            return response;
        }
    }
}