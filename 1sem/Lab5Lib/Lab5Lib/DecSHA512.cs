using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Lab5Lib
{
    public class DecSHA512 : Decorator
    {
        public DecSHA512(IWriter writer) : base(writer) { }
        public override string? Save(string? message)
        {
            if (string.IsNullOrEmpty(message))
                return "message is null";
            using (SHA512 sha512 = SHA512.Create())
            {
                var dataBytes = Encoding.UTF8.GetBytes(message ?? string.Empty);
                var hashBytes = sha512.ComputeHash(dataBytes);
                var hashStr = Convert.ToBase64String(hashBytes);
                return writer?.Save(message + Lab5Lib.Constant.Delimiter + hashStr);
            }
        }
    }
}
