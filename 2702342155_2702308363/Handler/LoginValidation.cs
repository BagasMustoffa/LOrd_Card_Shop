using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Handler
{
    public class LoginValidation
    {
        public static String validation(User user)
        {
            return user != null ? "True" : "False";
        }
    }
}