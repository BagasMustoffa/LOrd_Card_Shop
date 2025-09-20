using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _2702342155_2702308363.Handler
{
    public class CardValidation
    {
        public static bool ValidationUsername(String Username)
        {
            bool parameter = true;

            if (Username.Length >= 5 && Username.Length <= 50)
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
    }
}