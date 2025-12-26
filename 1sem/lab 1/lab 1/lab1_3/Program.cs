using System;
using System.Security.Cryptography;

namespace lab1
{
    public class C1
    {
        public string title;
        public string author;
        public C1(string Title, string Author)
        {
            title = Title;
            author = Author;
        }
    }
    public interface I1
    {
        string name { get; set; }
        void info() //
        {
            Console.WriteLine(name);
        }
        event EventHandler infoPrint;
        string this[int index] { get; set; } //
    }
    public class C2 : C1, I1
    {
        public string name {get; set; }
        public C2(string Title, string Author) : base(Title, Author) { }
        public void info()
        {
            Console.WriteLine($"book: {title}, author: {author}");
        }
        public event EventHandler infoPrint;
        public void TriggerEvent()
        {
            infoPrint?.Invoke(this, EventArgs.Empty);
        }
        private string[] str = new string[7];
        public string this[int index]
        {
            get => str[index];
            set => str[index] = value;
        }
        static void Main()
        {
            C2[] c2 = new C2[7];
            string[] str = new string[7];
            c2[0] = new C2("Fahreiheit 451", "Ray Bradbury");
            c2[0].info();
            c2[1] = new C2("Fahreiheit 451", "Ray Bradbury");
            c2[0].info();
            c2[2] = new C2("Fahreiheit 451", "Ray Bradbury");
            c2[0].info();
            str[1] = "Hello world";
            Console.WriteLine(c2[3]);
        }
    }
}