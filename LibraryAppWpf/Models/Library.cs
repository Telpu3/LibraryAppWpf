using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryAppWpf.Models
{
    /// <summary>
    /// Хранилище книг: добавление, удаление, сортировки.
    /// </summary>
    public class Library
    {
        private readonly List<Book> _books = new List<Book>();

        public int Count => _books.Count;
        public bool IsEmpty => _books.Count == 0;

        public void AddBook(Book book)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));
            _books.Add(book);
        }

        public bool RemoveBook(string author, string title)
        {
            var book = _books.FirstOrDefault(b =>
                string.Equals(b.Author, author, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(b.Title, title, StringComparison.OrdinalIgnoreCase));

            if (book == null) return false;
            _books.Remove(book);
            return true;
        }

        public IEnumerable<Book> GetBooksSortedByAuthor()
            => _books.OrderBy(b => b.Author, StringComparer.OrdinalIgnoreCase);

        public IEnumerable<Book> GetBooksSortedByYear()
            => _books.OrderBy(b => b.Year);
    }
}