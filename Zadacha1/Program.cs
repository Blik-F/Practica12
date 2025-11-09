using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Сложение: {Calculator.Add(12, 3)}");
            Console.WriteLine($"Вычитание: {Calculator.Min(42, 8)}");
            Console.WriteLine($"Умножение: {Calculator.Ymn(7, 6)}");
            Console.WriteLine($"Деление: {Calculator.Divide(52, 5)}");
            Console.WriteLine($"Деление на 0: {Calculator.Divide(20, 0)}");
            Console.ReadKey();
        }
    }
}