using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha1
{
    internal class Calculator
    {
        public static double Add(double x, double y)
        {
            return x + y;
        }
        public static double Min(double x, double y)
        {
            return x - y;
        }
        public static double Ymn(double x, double y)
        {
            return x * y;
        }
        public static double Divide(double x, double y)
        {
            if (y == 0)
            {
                Console.WriteLine("Деление на ноль невозможно");
                return 0;
            }
            else
            {
                return x / y;
            }
        }
    }
}