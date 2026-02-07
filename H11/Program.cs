using System.Xml.Linq;

namespace H11
{
    public class Hero
    {
        public string Name { get; set; }
        public int Power { get; set; }
        public Hero(string name, int power)
        {
            Name = name;
            Power = power;
        }
        public static Hero operator +(Hero left, Hero right)
            => new Hero(left.Name + " + " + right.Name, left.Power + right.Power);
        public static Hero operator -(Hero left, Hero right)
            => new Hero(left.Name + " - " + right.Name, left.Power - right.Power);
        public static Hero operator *(Hero left, Hero right)
            => new Hero(left.Name + " * " + right.Name, left.Power * right.Power);
        public static Hero operator /(Hero left, Hero right)
        {
            if (right.Power != 0)
            {
                return new Hero(left.Name + " / " + right.Name, left.Power / right.Power);
            }
            throw new DivideByZeroException("Power is zero ...");
        }

        public static bool operator >(Hero left, Hero right)
            => left.Power > right.Power;
        public static bool operator <(Hero left, Hero right)
            => left.Power < right.Power;
        public static bool operator ==(Hero left, Hero right)
            => left.Power == right.Power;
        public static bool operator !=(Hero left, Hero right)
            => left.Power != right.Power;
        public override string ToString()
        {
            return $"Hero: {Name}, Power: {Power}";
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            Hero hero1 = new Hero("Sword", 50);
            Console.WriteLine(hero1);
            Hero hero2 = new Hero("Mage", 40);
            Console.WriteLine(hero2);
            Console.WriteLine();
            Hero add = hero1 + hero2;
            Hero sub = hero1 - hero2;  
            Hero mul = hero1 * hero2; 
            Hero div = hero1 / hero2; 
            Console.WriteLine(add);
            Console.WriteLine(sub);
            Console.WriteLine(mul);
            Console.WriteLine(div);
            if (hero1 > hero2)
            {
                Console.WriteLine("Hero 1 stronger!");
            }
            else if (hero1 < hero2) 
            {
                Console.WriteLine("Hero 2 stronger!");
            }
            else
            {
                Console.WriteLine("Same power");
            }
            Console.Write("Strenght is the same: ");
            bool eq = hero1 == hero2;
            Console.WriteLine(eq);

            Console.ReadKey();
        }
    }
}
