using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telefon_Kaigorodov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //з-1
            Console.Write("Сколько телефонов хотите добавить? ");
            int count = int.Parse(Console.ReadLine());

            Tel[] calls = new Tel[count];


            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nТелефон {i + 1} ");
                calls[i] = new Tel();

                Console.Write("Введите день (1-7): ");
                calls[i].Day = int.Parse(Console.ReadLine());

                Console.Write("Введите время разговора (в минутах): ");
                calls[i].Time = double.Parse(Console.ReadLine());

                Console.Write("Введите стоимость минуты: ");
                calls[i].Price = double.Parse(Console.ReadLine());
            }


            for (int i = 0; i < calls.Length; i++)
            {
                double total = calls[i].GetPrice(calls[i].Price);

                Console.WriteLine($"-------------Телефон:{i + 1,2}-------------");
                Console.WriteLine($"День: {calls[i].Day}");
                Console.WriteLine($"Время: {calls[i].Time:F1}");
                Console.WriteLine($"Цена за минуту: {calls[i].Price:F2}");
                Console.WriteLine($"Итого: {total:F2} руб");
                Console.WriteLine(" ");
            }


            //з-3

            Watch watcher = new Watch();
            watcher.Watchs();



            Console.ReadKey();
        }
    }
}
