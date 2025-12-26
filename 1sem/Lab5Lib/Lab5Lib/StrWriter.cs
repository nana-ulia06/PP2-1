using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Lab5Lib
{
    public class StrWriter : IWriter
    {
        private StringBuilder sb = new StringBuilder();
        public string? Save(string? message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return "message is null";
            }
            sb.Append(message);
            return message.ToString();
        }
    }
}
