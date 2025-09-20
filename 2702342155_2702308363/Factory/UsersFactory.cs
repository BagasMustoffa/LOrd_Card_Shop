using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Factory
{
    public class UsersFactory
    {
        public static User Create(int Id, string Name, string Email, string Password, string Gender, DateTime DOB, string Role)
        {
            User user = new User();
            user.UserId = Id;
            user.UserName = Name;
            user.UserEmail = Email;
            user.UserPassword = Password;
            user.UserGender = Gender;
            user.UserDOB = DOB;
            user.UserRole = Role;
            return user;
        }
    }
}