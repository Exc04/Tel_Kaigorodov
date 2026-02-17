using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telefon_Kaigorodov
{
    internal class Calc
    {
        public void calculate()
        {
            for (int i = 1; i <= 10; i++)
            {
                int square = i * i;
                Console.WriteLine($"{i} в квадрате = {square}");

                if (square > 25)
                {
                    break;
                }
            }


        }
    }
}
