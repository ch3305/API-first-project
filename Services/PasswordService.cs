using System;
using System.Collections.Generic;
using System.Text;
using Zxcvbn;

namespace Services
{
    public class PasswordService : IPasswordService
    {
        public bool IsPasswordStrong(string password)
        {
            var result = Zxcvbn.Core.EvaluatePassword(password);
            //The assignment asks to keep the password strength parameter in appsettings and read it with IConfiguration, not to compare .Score with a number in the code
            return result.Score >= 2;
        }

    }
}
