using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telefon_Kaigorodov
{
    internal class Watch
    {
        public void Watchs()
        {
            Calc calculator = new Calc();
            calculator.calculate();

            Console.WriteLine("Квадрат числа больше 25!");
        }
    }
}
