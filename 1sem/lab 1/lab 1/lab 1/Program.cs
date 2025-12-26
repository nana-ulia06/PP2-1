using System;
using System.Security.Cryptography;

namespace lab1
{
    public class C1
    {
        private const int priv = 15;
        public const int pub = 16;
        protected const int prot = 17;
        private int m = 35; 
        public int n 
        {
            get { return m; }
            set { m = value; }
        }
        public int x = 20;
        public int y
        {
            get { return x; }
            set { x = value; }
        }
        protected int r = 40;
        public int s
        {
            get { return r; }
            set { r = value; }
        }

        public string title;
        public string author;
        public C1()
        {
            title = "unknown";
            author = "unknown";
        }
        public C1(string Title, string Author)
        {
            title = Title;
            author = Author;
        }
        public C1(C1 other)
        {
            title = other.title;
            author = other.author;
        }
        private void Title()
        {
            Console.WriteLine(title);
        }
        public void Print()
        {
            Console.WriteLine($"book: {title}, author: {author}");
        }
        protected void Author()
        {
            Console.WriteLine(author);
        }
        private void PrivMeth()
        {
            Console.WriteLine("private method is called");
        }
        public void PubMeth()
        {
            Console.WriteLine("public method is called");
        }
        protected void ProtMeth()
        {
            Console.WriteLine("protected method is called");
        }
        public void callMethods()
        {
            PrivMeth();
            PubMeth();
            ProtMeth();
        }
        static void Main()
        {
            C1[] c1 = new C1[3];
            c1[0] = new C1();
            c1[0].Print();
            c1[1] = new C1("Fahreiheit 451", "Ray Bradbury");
            c1[1].Print();
            c1[2] = new C1();
            c1[2].Print();

            c1[1].Title();
            c1[1].Author();
            c1[1].callMethods();
        }
    }
}