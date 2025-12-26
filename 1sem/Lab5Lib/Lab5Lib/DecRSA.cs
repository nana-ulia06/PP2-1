using System.Reflection;
using System.Security.Cryptography;

namespace Lab5Lib
{
    public class DecRSA : Decorator
    {
        public DecRSA(IWriter? writer) : base(writer) { }
        public override string? Save(string? message)
        {
            string publicKeyXml;
            byte[] encryptedData;
            message = message ?? string.Empty;
            int k1 = message.IndexOf(Constant.Delimiter);

            if (k1 == -1) throw new Exception("delimiter was not found.");

            string xs = message.Substring(0, k1);
            string xsbhcs = message.Substring(k1 + 1);
            byte[] xsbhc = Convert.FromBase64String(xsbhcs);

            using RSACryptoServiceProvider rsa = new();

            publicKeyXml = rsa.ToXmlString(true);
            rsa.ImportParameters(rsa.ExportParameters(false));
            encryptedData = rsa.Encrypt(xsbhc, false);

            string result = $"{xs}{Constant.Delimiter}{Convert.ToBase64String(encryptedData)}{Constant.Delimiter}{publicKeyXml}";
            return writer?.Save(result);
        }
    }
}