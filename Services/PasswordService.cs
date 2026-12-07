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
            return result.Score >= 2;
        }

    }
}
