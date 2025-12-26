using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Lab5Lib
{
    public class DecMD5 : Decorator
    {
        public DecMD5(IWriter writer) : base(writer) { }
        public override string? Save(string? message)
        {
            if (string.IsNullOrEmpty(message))
                return "message is null";
            using (MD5 md5 = MD5.Create())
            {
                var dataBytes = Encoding.UTF8.GetBytes(message ?? string.Empty);
                var hashBytes = md5.ComputeHash(dataBytes);
                string hashStr = Convert.ToBase64String(hashBytes);
                return writer?.Save(message + Lab5Lib.Constant.Delimiter + hashStr);
            }
        }
    }
}
