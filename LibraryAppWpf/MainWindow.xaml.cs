using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using LibraryAppWpf.Models;

namespace LibraryAppWpf
{
    public partial class MainWindow : Window
    {
        private readonly Library _library = new Library();

        // Коллекция для отображения в DataGrid
        private readonly ObservableCollection<Book> _displayed
            = new ObservableCollection<Book>();

        public MainWindow()
        {
            InitializeComponent();

            // Привязываем таблицу к коллекции
            BooksGrid.ItemsSource = _displayed;

            // Тестовые данные (можешь удалить)
            _library.AddBook(new Book("Пушкин А.С.", "Евгений Онегин", 1833, 5));
            _library.AddBook(new Book("Толстой Л.Н.", "Война и мир", 1869, 3));
            _library.AddBook(new Book("Булгаков М.А.", "Мастер и Маргарита", 1967, 4));

            RefreshDisplay(_library.GetBooksSortedByAuthor());
        }

        // Перерисовать таблицу
        private void RefreshDisplay(IEnumerable<Book> books)
        {
            _displayed.Clear();
            foreach (var b in books)
                _displayed.Add(b);
        }

        // ===== ДОБАВЛЕНИЕ =====
        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            AddPanel.Visibility = Visibility.Visible;
            AuthorBox.Focus();
        }

        private void CancelAdd_Click(object sender, RoutedEventArgs e)
        {
            AddPanel.Visibility = Visibility.Collapsed;
            ClearForm();
        }

        private void SaveBook_Click(object sender, RoutedEventArgs e)
        {
            string author = AuthorBox.Text.Trim();
            string title = TitleBox.Text.Trim();

            if (string.IsNullOrEmpty(author) || string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Автор и название обязательны.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(YearBox.Text, out int year)
                || year < 0 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Некорректный год издания.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(CopiesBox.Text, out int copies) || copies <= 0)
            {
                MessageBox.Show("Количество экземпляров должно быть больше 0.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _library.AddBook(new Book(author, title, year, copies));

            AddPanel.Visibility = Visibility.Collapsed;
            ClearForm();

            RefreshDisplay(_library.GetBooksSortedByAuthor());
        }

        private void ClearForm()
        {
            AuthorBox.Text = "";
            TitleBox.Text = "";
            YearBox.Text = "";
            CopiesBox.Text = "";
        }

        // ===== УДАЛЕНИЕ =====
        private void RemoveBook_Click(object sender, RoutedEventArgs e)
        {
            if (!(BooksGrid.SelectedItem is Book selected))
            {
                MessageBox.Show("Выберите книгу в таблице.",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Списать книгу?\n\n{selected.Author} — «{selected.Title}»",
                "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _library.RemoveBook(selected.Author, selected.Title);
                RefreshDisplay(_library.GetBooksSortedByAuthor());
            }
        }

        // ===== СОРТИРОВКИ =====
        private void SortByAuthor_Click(object sender, RoutedEventArgs e)
        {
            RefreshDisplay(_library.GetBooksSortedByAuthor());
        }

        private void SortByYear_Click(object sender, RoutedEventArgs e)
        {
            RefreshDisplay(_library.GetBooksSortedByYear());
        }
    }
}