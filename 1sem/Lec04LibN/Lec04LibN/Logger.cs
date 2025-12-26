using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lec04LibN
{
    public partial class Logger : ILogger
    {
        private static Logger? logger;
        public static ILogger create()
        {
            if (logger == null)
            {
                logger = new Logger();
            }
            return logger;
        }
        private string LogFileName;
        private int logId = 0;
        private Stack<string> namespaces;
        private Logger()
        {
            LogFileName = string.Format(@"{0}/LOG{1}.txt", Directory.GetCurrentDirectory(), DateTime.Now.ToString("yyyyMMdd-HH-mm-ss"));
            namespaces = new Stack<string>();
        }
        public void log(string message = "")
        {
            writeToLog("INFO", message);
        }
        private void writeToLog(string logType, string message = "")
        {
            logId++;
            File.AppendAllText(LogFileName, $"{formatLog(logType, message)}\n");
        }
        private string formatLog(string logType, string message = "")
        {
            return $"{logId:d6}-{DateTime.Now:dd.MM.yyyy HH:mm:ss}-{logType} {formatNamespace()}";
        }
        private string formatNamespace()
        {
            if (namespaces.Count == 0)
                return "";
            return string.Join(":", namespaces.ToArray().Reverse()) + ":";
        }
        public void start(string title)
        {
            namespaces.Push(title);
            writeToLog("START");
        }
        public void stop()
        {
            namespaces.Pop();
            writeToLog("STOP");
        }
    }
}
