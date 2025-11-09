using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha2
{
    internal class ProgramConfig
    {
        private const string versia = "0.9";
        private const string name = "Blik";

        public static void ShowInfo()
        {
            Console.WriteLine($"Версия программы: {versia}, разработчик: {name}");
        }
    }
}