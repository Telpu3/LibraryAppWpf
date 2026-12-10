using System;

namespace LibraryAppWpf.Models
{
    /// <summary>
    /// Книга в библиотеке.
    /// </summary>
    public class Book
    {
        public string Author { get; set; }   // Фамилия и инициалы автора
        public string Title { get; set; }    // Название
        public int Year { get; set; }        // Год издания
        public int Copies { get; set; }      // Кол-во экземпляров

        public Book() { }

        public Book(string author, string title, int year, int copies)
        {
            Author = author;
            Title = title;
            Year = year;
            Copies = copies;
        }

        public override string ToString()
        {
            return $"{Author} — «{Title}» ({Year}), {Copies} шт.";
        }
    }
}