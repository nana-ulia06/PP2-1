using System.Net.Http.Headers;
using System.Reflection.Metadata;
using System.IO;

namespace Lab5Lib
{
    public class FileWriter : IWriter
    {
        string filename = Constant.FileName;
        public string FileName { get { return this.filename; } }
        public FileWriter(string? filename = null)
        {
            this.filename = filename ?? Constant.FileName;
        }
        public string? Save(string? message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return "message is null";
            }
            File.WriteAllText(this.filename, message);
            return this.filename;
        }
    }
}
