using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckLoginTalyzenkov1
{
    public class LoginChecker
    {
        public static bool ValidateLogin(string login)
        {

            if (login.Length < 4 || login.Length > 15)
                return false;


            string specialSymbols = "~!@#$%^&*(){}[]'|:;/";
            if (login.Any(c => specialSymbols.Contains(c)))
                return false;

            return true;
        }
        public static class PasswordChecker
        {
            public static bool ValidatePassword(string password)
            {
                if (string.IsNullOrEmpty(password) || password.Length < 8 || password.Length > 30)
                    return false;

                if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                    return false;

                if (!password.Any(char.IsUpper))
                    return false;

                if (!password.Any(char.IsLower))
                    return false;

                return true;
            }
        }
    }
}
