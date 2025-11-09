using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book(6055523);
            book.Title = "Фнаф Серебрянный глаза";
            book.Author = "Великий Скот Коутон";
            book.ShowInfo();
            Console.ReadKey();
        }
    }
}