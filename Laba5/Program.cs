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
        public void Fly ()
        {
            Console.WriteLine("Викликано метод Wings.AssistFly().");
            Console.WriteLine($"Розмах крил при взльоті - {WingSpan} м, птах взлітає");
        }
        public void Land ()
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
        
    }
}
