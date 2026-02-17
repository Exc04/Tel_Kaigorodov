using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telefon_Kaigorodov
{
    internal class Tel
    {
        public int day;
        public double Time;
        public double Price;

        public int Day
        {
            get { return day; }
            set
            {
                // Проверяем, входит ли день в интервал 1-7
                while (value < 1 || value > 7)
                {
                    Console.Write("Ошибка! Введите день от 1 до 7: ");
                    string input = Console.ReadLine();
                    if (int.TryParse(input, out int newValue))
                    {
                        value = newValue;
                    }
                }
                day = value;
            }
        }

        public double GetPrice(double priceMin)
        {
            double price = Time * priceMin;
            if (Day == 6 || Day == 7)
            {
                price *= 0.9;
            }
            return price;
        }
    }
}
