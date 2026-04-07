using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tourist
{
    class Tour
    {
        private readonly string code;   // код
        private string name;            // назва
        private double price;           // ціна

        static int count = 0;

        public Tour(string code, string name, double price)
        {
            this.code = code;
            this.name = name;
            this.price = price;
            count++;
        }
        public virtual string GetInfo()
        {
            Console.WriteLine("Викликано метод Tour.GetInfo()");
            return $"Код: {code}, назва: {name}, ціна: {price}";
        }
        public bool IsExpensive()
        {
            Console.WriteLine("Викликано метод Tour.IsExpensive().");
            return price > 20000;
        }
        public static int GetCount()
        {
            return count;
        }
    }
    
}
