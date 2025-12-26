using System;
namespace lab1
{
    interface I1
    {
        string name { get; set; }
        void info()
        {
            Console.WriteLine(name);
        }
        delegate void infoPrint(string message);
        event infoPrint Notify;
        string this[int index] { get; set; }
        static void Main()
        {
            Console.WriteLine("hello world !");
        }
    }
}