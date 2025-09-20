using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Handler
{
    public class RoleValidation
    {
        public static String validation(String role)
        {
            return role == "Admin" ? "True" : "False";
        }
    }
}