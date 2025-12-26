namespace Lec03LibN
{
    static public partial class Lec03LibN
    {
        static public IFactory getL1()
        {
            return new Level1();
        }
        static public IFactory getL2(float a)
        {
            return new Level2(a);
        }
        static public IFactory getL3(float a, float b)
        {
            return new Level3(a, b);
        }
    }
    public class Level1 : IFactory
    {
        public IBonus getA(float cost1hour)
        {
            return new Type1A(cost1hour);
        }
        public IBonus getB(float cost1hour, float x)
        {
            return new Type1B(cost1hour, x);
        }
        public IBonus getC(float cost1hour, float x, float y)
        {
            return new Type1C(cost1hour, x, y);
        }
    }
    public class Level2 : IFactory
    {
        public float a { get; set; }
        public Level2(float a)
        {
            this.a = a;
        }
        public IBonus getA(float cost1hour)
        {
            return new Type2A(cost1hour, a);
        }
        public IBonus getB(float cost1hour, float x)
        {
            return new Type2B(cost1hour, x, a);
        }
        public IBonus getC(float cost1hour, float x, float y)
        {
            return new Type2C(cost1hour, x, y, a);
        }
    }
    public class Level3 : IFactory
    {
        public float a { get; set; }
        public float b { get; set; }
        public Level3(float a, float b)
        {
            this.a = a;
            this.b = b;
        }
        public IBonus getA(float cost1hour)
        {
            return new Type3A(cost1hour, a, b);
        }
        public IBonus getB(float cost1hour, float x)
        {
            return new Type3B(cost1hour, x, a, b);
        }
        public IBonus getC(float cost1hour, float x, float y)
        {
            return new Type3C(cost1hour, x, y, a, b);
        }
    }
    public class Type1A : IBonus
    {
        public float cost1hour { get; set; }
        public Type1A(float cost1hour)
        {
            this.cost1hour = cost1hour;
        }
        public float calc(float number_hours)
        {
            return number_hours * cost1hour;
        }
    }
    public class Type1B : IBonus
    {
        public float cost1hour { get; set; }
        public float x { get; set; }
        public Type1B(float cost1hour, float x)
        {
            this.cost1hour = cost1hour;
            this.x = x;
        }
        public float calc(float number_hours)
        {
            return number_hours * cost1hour * x;
        }
    }
    public class Type1C : IBonus
    {
        public float cost1hour { get; set; }
        public float x { get; set; }
        public float y { get; set; }
        public Type1C(float cost1hour, float x, float y)
        {
            this.cost1hour = cost1hour;
            this.x = x;
            this.y = y;
        }
        public float calc(float number_hours)
        {
            return number_hours * cost1hour * x + y;
        }
    }
    public class Type2A : IBonus
    {
        public float cost1hour { get; set; }
        public float a { get; set; }
        public Type2A(float cost1hour, float a)
        {
            this.cost1hour = cost1hour;
            this.a = a;
        }
        public float calc(float number_hours)
        {
            return (number_hours + a) * cost1hour;
        }
    }
    public class Type2B : IBonus
    {
        public float cost1hour { get; set; }
        public float x { get; set; }
        public float a { get; set; }
        public Type2B(float cost1hour, float x, float a)
        {
            this.cost1hour = cost1hour;
            this.x = x;
            this.a = a;
        }
        public float calc(float number_hours)
        {
            return (number_hours + a) * cost1hour * x;
        }
    }
    public class Type2C : IBonus
    {
        public float cost1hour { get; set; }
        public float x { get; set; }
        public float y { get; set; }
        public float a { get; set; }
        public Type2C(float cost1hour, float x, float y, float a)
        {
            this.cost1hour = cost1hour;
            this.x = x;
            this.y = y;
            this.a = a;
        }
        public float calc(float number_hours)
        {
            return (number_hours + a) * cost1hour * x + y;
        }
    }
    public class Type3A : IBonus
    {
        public float cost1hour { get; set; }
        public float a { get; set; }
        public float b { get; set; }
        public Type3A(float cost1hour, float a, float b)
        {
            this.cost1hour = cost1hour;
            this.a = a;
            this.b = b;
        }
        public float calc(float number_hours)
        {
            return (number_hours + a) * (cost1hour + b);
        }
    }
    public class Type3B : IBonus
    {
        public float cost1hour { get; set; }
        public float x { get; set; }
        public float a { get; set; }
        public float b { get; set; }
        public Type3B(float cost1hour, float x, float a, float b)
        {
            this.cost1hour = cost1hour;
            this.x = x;
            this.a = a;
            this.b = b;
        }
        public float calc(float number_hours)
        {
            return (number_hours + a) * (cost1hour + b) * x;
        }
    }
    public class Type3C : IBonus
    {
        public float cost1hour { get; set; }
        public float x { get; set; }
        public float y { get; set; }
        public float a { get; set; }
        public float b { get; set; }
        public Type3C(float cost1hour, float x, float y, float a, float b)
        {
            this.cost1hour = cost1hour;
            this.x = x;
            this.y = y;
            this.a = a;
            this.b = b;
        }
        public float calc(float number_hours)
        {
            return (number_hours + a) * (cost1hour + b) * x + y;
        }
    }
}
