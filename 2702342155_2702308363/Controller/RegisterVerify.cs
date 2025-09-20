using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Controller
{
    public class RegisterVerify
    {
        public static bool ValidationUsername(String Username)
        {
            bool parameter = true;

            if (Username.Length >= 5 && Username.Length <= 30)
            {

                if (Username.All(char.IsLetter))
                {
                    return true;
                }
                else if (!Username.All(char.IsLetter))
                {
                    for (int i = 0; i < Username.Length; i++)
                    {
                        if (Username[i].Equals(" ")) parameter = true;
                        else if (Username.Any(char.IsDigit))
                        {
                            parameter = false;
                            break;
                        }
                        else if (Username.Any(char.IsSymbol))
                        {
                            parameter = false;
                            break;
                        }
                        else if (Username.Any(char.IsNumber))
                        {
                            parameter = false;
                            break;
                        }
                    }

                    if (parameter) return true;
                }

            }
            return false;
        }

        public static bool ValidationEmail(String Email)
        {
            if (Email.Contains("@"))
            {
                return true;
            }
            return false;
        }

        public static bool ValidationPassword(String Password)
        {
            if (Password.Length >= 8)
            {
                if (Password.Any(char.IsLetter) && Password.Any(char.IsDigit))
                {
                    return true;
                }
            }
            return false;
        }
    }
}