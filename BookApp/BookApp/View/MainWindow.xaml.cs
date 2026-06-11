using BookApp.Models.Entities;
using BookApp.Services;
using BookApp.View;
using System.Collections.ObjectModel;
using System.Windows;

namespace BookApp
{
    public partial class MainWindow : Window
    {
        private readonly User currentUser;

        private ObservableCollection<Book> shelf = new ObservableCollection<Book>();

        private BookService bookService = new BookService();

        public MainWindow(User user)
        {
            InitializeComponent();

            currentUser = user;

            LoadBooks();
        }

        
        private void LoadBooks()
        {
            shelf = bookService.GetBooksByUser(currentUser.Id);

            BooksGrid.ItemsSource = shelf;
        }

        // Відкриття вікна додавання книги
        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            BookWindow addBookWindow = new BookWindow();

            this.Hide();

            bool? result = addBookWindow.ShowDialog();

            this.Show();

            if (result == true && addBookWindow.newbook != null)
            {
                bookService.AddBook(addBookWindow.newbook, currentUser.Id,addBookWindow.Genretext);

                LoadBooks();
            }
        }
    }
}