using System;
namespace lab1
{
    public class C3
    {
        protected string name;
        private int age;
        public C3(string Name, int Age)
        {
            name = Name;
            age = Age;
        }
        public int Age //св-во дял доступа к полю age
        {
            get { return age; }
            protected set { age = value; }
        }
        public virtual void person() //вирутал тк потом переопределяем
        {
            Console.WriteLine($"Person: {name}, {age}");
        }
    }
    public interface I_Info
    {
        void PrintInfo();
    }
    public class C4 : C3, I_Info
    {
        public C4(string Name, int Age) : base(Name, Age) { }
        public override void person() //переопределили метод персон
        {
            Console.WriteLine($"{name}, {Age}");
        }
        public void PrintInfo()
        {
            Console.Write("info about person: ");
            person();
        }
        static void Main()
        {
            C4[] c4 = new C4[3];
            c4[0] = new C4("Uliana", 18);
            c4[0].PrintInfo();
            c4[1] = new C4("Lisa", 19);
            c4[1].PrintInfo();
            c4[2] = new C4("Kirill", 13);
            c4[2].PrintInfo();
        }
    }
} //вирутал чтобы сделать доступными для переопределения
  //оверрайд для самого переопределения