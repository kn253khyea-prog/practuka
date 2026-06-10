using BookApp.Data;
using BookApp.Models.Entities;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace BookApp.Services
{
    public class BookService
    {
       
        private AppDbContext context;

        public BookService()
        {
            context = new AppDbContext();
        }

        // Отримати книги тільки поточного користувача
        public ObservableCollection<Book> GetBooksByUser(int userId)
        {
            try
            {
                var books = context.Books
                    .Where(book => book.UserId == userId)
                    .ToList();

                return new ObservableCollection<Book>(books);
            }
            catch (Exception ex)
            {
                throw new Exception("Не вдалося завантажити книги: " + ex.Message);
            }
        }

       
        public void AddBook(Book book, int userId)
        {
            try
            {
                book.UserId = userId;

                context.Books.Add(book);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Не вдалося додати книгу: " + ex.Message);
            }
        }
    }
}