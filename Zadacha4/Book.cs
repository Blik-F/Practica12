using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha4
{
    internal class Book
    {
        private readonly int isbn;
        private string title;
        private string author;

        public Book(int isbn)
        {
            this.isbn = isbn;
        }
        public string Title
        {
            get { return title; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка, название пустое");
                    title = "Без названия";
                    return;
                }
                title = value;
            }
        }
        public string Author
        {
            get { return author; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка, имя автора пустое");
                    author = "Неизвестный";
                    return;
                }
                author = value;
            }
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Книга: {title}, автор: {author}, ISBN: {isbn}.");
        }
    }
}