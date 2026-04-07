using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba5
{
    class Wings
    {
        public double WingSpan { get; set; }
        public string Color { get; set; }

        public Wings(double WingSpan, string Color)
        {
            Console.WriteLine("Викликано конструктор класу Wings.");
            this.WingSpan = WingSpan;
            this.Color = Color;
        }
        public void Fly()
        {
            Console.WriteLine("Викликано метод Wings.Fly().");
            Console.WriteLine($"Розмах крил при взльоті - {WingSpan} м, птах взлітає");
        }
        public void Land()
        {
            Console.WriteLine("Викликано метод Wings.Fly().");
            Console.WriteLine($"Птах сідає");
        }
        public override string ToString()
        {
            Console.WriteLine("Викликано метод Wings.ToString().");
            return $"Крила: розмах = {WingSpan} м, колір = {Color}";
        }
        public override bool Equals(object obj)
        {
            Console.WriteLine("Викликано метод Wings.Equals().");

            if (obj == null || GetType() != obj.GetType())
                return false;

            Wings other = (Wings)obj;
            return WingSpan == other.WingSpan && Color == other.Color;
        }
        public override int GetHashCode()
        {
            Console.WriteLine("Викликано метод Wings.GetHashCode().");
            // беремо хеш кожного поля i XOR об’єднуємо
            return WingSpan.GetHashCode() ^ Color.GetHashCode();
        }
    }
    class Beak
    {
        public string BeakShape { get; set; }
        public string BeakColor { get; set; }
        public Beak(string shape, string materialColor)
        {
            Console.WriteLine("Викликано конструктор Beak.");
            this.BeakShape = shape;
            this.BeakColor = materialColor;
        }
        public void Food()
        {
            Console.WriteLine("Викликано метод Beak.Food().");
            Console.WriteLine($"Птах харчується, його форма дзьоба - {BeakShape}");
        }
        public void Attack()
        {
            Console.WriteLine("Викликано метод Beak.Attack().");
            Console.WriteLine("Птах атакує");
        }
        public override bool Equals(object obj)
        {
            Console.WriteLine("Викликано метод Beak.Equals().");

            if (obj == null || GetType() != obj.GetType())
                return false;

            Beak other = (Beak)obj;
            return BeakShape == other.BeakShape && BeakColor == other.BeakColor;
        }

        public override int GetHashCode()
        {
            Console.WriteLine("Викликано метод Beak.GetHashCode().");
            return BeakShape.GetHashCode() ^ BeakColor.GetHashCode();
        }
    }
    class Bird
    {
        public string Name { get; set; }
        public string Species { get; set; }
        public Wings Wings { get; set; }
        public Beak Beak { get; set; }

        public Bird(string name, string species, Wings wings, Beak beak)
        {
            Console.WriteLine("Викликано construktor Bird");
            this.Name = name;
            this.Species = species;
            this.Wings = wings;
            this.Beak = beak;
        }
        public void Fly()
        {
            Console.WriteLine($"Птах {Species} {Name} начинає летіти");
            Wings.Fly();
        }
        public void Land()
        {
            Console.WriteLine($"Птах {Species} {Name} начинає сідає");
            Wings.Land();
        }
        public void Eat()
        {
            Console.WriteLine($"Птах {Species} {Name} начинає їсти");
            Beak.Food();
        }
        public void Attack()
        {
            Console.WriteLine($"Птах {Species} {Name} начинає атакувати");
            Beak.Attack();
        }
        public override string ToString()
        {
            Console.WriteLine("Викликано метод Bird.ToString().");
            return $"Птах: ім'я = {Name}, вид = {Species}\n{Wings}\n{Beak}";
        }

        public override bool Equals(object obj)
        {
            Console.WriteLine("Викликано метод Bird.Equals().");

            if (obj == null || GetType() != obj.GetType())
                return false;

            Bird other = (Bird)obj;
            return Name == other.Name &&
                   Species == other.Species &&
                   Equals(Wings, other.Wings) &&
                   Equals(Beak, other.Beak);
        }

        public override int GetHashCode()
        {
            Console.WriteLine("Викликано метод Bird.GetHashCode().");
            return Name.GetHashCode() ^ Species.GetHashCode() ^ Wings.GetHashCode() ^ Beak.GetHashCode();
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("        РОБОТА З КЛАСОМ ПТАХА");
            // Створення об'єктів
            Wings wings = new Wings(1.2, "Сині");
            Beak beak = new Beak("гострий", "синій");
            Bird bird = new Bird("Голубчик", "Синя Ара", wings, beak);

            Console.WriteLine("\nІНФОРМАЦІЯ ПРО ПТАХА");
            Console.WriteLine(bird);

            Console.WriteLine("\nДІЇ ПТАХА");
            bird.Fly();
            Console.WriteLine("----------------------------------------");
            bird.Land();
            Console.WriteLine("----------------------------------------");
            bird.Eat();
            Console.WriteLine("----------------------------------------");
            bird.Attack();

            Console.WriteLine("\nEQUALS");

            Wings wings2 = new Wings(1.2, "білий");
            Beak beak2 = new Beak("гострий", "жовтий");
            Bird bird2 = new Bird("Кеша", "Орел", wings2, beak2);

            Console.WriteLine($"Результат порівняння: {bird.Equals(bird2)}");

            Console.WriteLine("\nХЕШ-КОДИ");
            Console.WriteLine($"HashCode bird  = {bird.GetHashCode()}");
            Console.WriteLine($"HashCode bird2 = {bird2.GetHashCode()}");

            Console.ReadKey();
        }
    }
}
