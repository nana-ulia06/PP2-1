namespace Lec03LibN
{
    public interface IBonus
    {
        float cost1hour { get; set; }
        float calc(float number_hours);
    }

    public interface IFactory
    {
        IBonus getA(float cost1hour);
        IBonus getB(float cost1hour, float x);
        IBonus getC(float cost1hour, float x, float y);
    }

    static public class Lec03LibN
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

    public class Employee
    {
        public IBonus bonus { get; private set; }
        public Employee(IBonus bonus)
        {
            this.bonus = bonus;
        }

        public float calcBonus(float number_hours)
        {
            return bonus.calc(number_hours);
        }
    }

    // Level1 IFactory
    public class Level1 : IFactory
    {
        public IBonus getA(float cost1hour)
        {
            return new Level1A(cost1hour);
        }
        public IBonus getB(float cost1hour, float x)
        {
            return new Level1B(cost1hour, x);
        }
        public IBonus getC(float cost1hour, float x, float y)
        {
            return new Level1C(cost1hour, x, y);
        }
    }

    // Level2 IFactory
    public class Level2 : IFactory
    {
        public float a { get; set; }

        public Level2(float a)
        {
            this.a = a;
        }

        public IBonus getA(float cost1hour)
        {
            return new Level2A(cost1hour, a);
        }
        public IBonus getB(float cost1hour, float x)
        {
            return new Level2B(cost1hour, x, a);
        }
        public IBonus getC(float cost1hour, float x, float y)
        {
            return new Level2C(cost1hour, x, y, a);
        }
    }

    // Level3 IFactory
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
            return new Level3A(cost1hour, a, b);
        }
        public IBonus getB(float cost1hour, float x)
        {
            return new Level3B(cost1hour, x, a, b);
        }
        public IBonus getC(float cost1hour, float x, float y)
        {
            return new Level3C(cost1hour, x, y, a, b);
        }
    }


    public class Level1A : IBonus
    {
        public float cost1hour { get; set; }

        public Level1A(float cost1hour)
        {
            this.cost1hour = cost1hour;
        }

        public float calc(float number_hours)
        {
            return number_hours * cost1hour;
        }
    }


    public class Level1B : IBonus
    {
        public float cost1hour { get; set; }
        public float x { get; set; }

        public Level1B(float cost1hour, float x)
        {
            this.cost1hour = cost1hour;
            this.x = x;
        }

        public float calc(float number_hours)
        {
            return number_hours * cost1hour * x;
        }
    }

    public class Level1C : IBonus
    {
        public float cost1hour { get; set; }
        public float x { get; set; }
        public float y { get; set; }

        public Level1C(float cost1hour, float x, float y)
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


    public class Level2A : IBonus
    {
        public float cost1hour { get; set; }
        public float a { get; set; }

        public Level2A(float cost1hour, float a)
        {
            this.cost1hour = cost1hour;
            this.a = a;
        }

        public float calc(float number_hours)
        {
            return (number_hours + a) * cost1hour;
        }
    }

    public class Level2B : IBonus
    {
        public float cost1hour { get; set; }
        public float x { get; set; }
        public float a { get; set; }

        public Level2B(float cost1hour, float x, float a)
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

    public class Level2C : IBonus
    {
        public float cost1hour { get; set; }
        public float x { get; set; }
        public float y { get; set; }
        public float a { get; set; }

        public Level2C(float cost1hour, float x, float y, float a)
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


    public class Level3A : IBonus
    {
        public float cost1hour { get; set; }
        public float a { get; set; }
        public float b { get; set; }

        public Level3A(float cost1hour, float a, float b)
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

    public class Level3B : IBonus
    {
        public float cost1hour { get; set; }
        public float a { get; set; }
        public float b { get; set; }
        public float x { get; set; }

        public Level3B(float cost1hour, float x, float a, float b)
        {
            this.cost1hour = cost1hour;
            this.a = a;
            this.b = b;
            this.x = x;
        }

        public float calc(float number_hours)
        {
            return (number_hours + a) * (cost1hour + b) * x;
        }
    }

    public class Level3C : IBonus
    {
        public float cost1hour { get; set; }
        public float a { get; set; }
        public float b { get; set; }
        public float x { get; set; }
        public float y { get; set; }

        public Level3C(float cost1hour, float x, float y, float a, float b)
        {
            this.cost1hour = cost1hour;
            this.a = a;
            this.b = b;
            this.x = x;
            this.y = y;
        }

        public float calc(float number_hours)
        {
            return (number_hours + a) * (cost1hour + b) * x + y;
        }
    }
}