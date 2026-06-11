using BookApp.Data;
using BookApp.Models;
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


        public void AddBook(Book book, int userId, string genresText)
        {
            try
            {
                book.UserId = userId;

                context.Books.Add(book);
                context.SaveChanges();

                if (!string.IsNullOrWhiteSpace(genresText))
                {
                    var genreNames = genresText
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(g => g.Trim())
                        .Where(g => g.Length > 0)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    foreach (var genreName in genreNames)
                    {
                        var genre = context.Genres
                            .FirstOrDefault(g => g.Name.ToLower() == genreName.ToLower());

                        if (genre == null)
                        {
                            genre = new Genre
                            {
                                Name = genreName
                            };

                            context.Genres.Add(genre);
                            context.SaveChanges();
                        }

                        var bookGenre = new BookGenresID
                        {
                            BookId = book.Id,
                            GenreId = genre.Id
                        };

                        context.bookGenres.Add(bookGenre);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Не вдалося додати книгу: " + ex.Message);
            }
        }

    }
}