using BookApp.Models.Entities;//для моїх класів
using Microsoft.EntityFrameworkCore;
using System;
using System.Text;

namespace BookApp.Data
{
    internal class AppDbContext:Microsoft.EntityFrameworkCore.DbContext
    {
        public Microsoft.EntityFrameworkCore.DbSet<User> Users { get; set; } = null!;//повний рядок для прикладу
        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<Genre>Genres { get; set; } = null!;
        public DbSet<Author> Authors { get; set; } = null!;
        public DbSet<ReadingRecord> ReadingRecords { get; set; } = null!;
        public DbSet<BookAuthor> BookAuthors { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dataDirectory = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");//шлях до папки дата

            if (!System.IO.Directory.Exists(dataDirectory))
            {
                System.IO.Directory.CreateDirectory(dataDirectory);
            }

            string databasePath = System.IO.Path.Combine(dataDirectory, "BookApp.db");//шлях до бази даних

            optionsBuilder.UseSqlite($"Data Source={databasePath}");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BookAuthor>()
                .HasKey(bookAuthor => new
                {
                    bookAuthor.BookId,
                    bookAuthor.AuthorId
                });

            modelBuilder.Entity<BookAuthor>()
                .HasOne(bookAuthor => bookAuthor.Book)
                .WithMany(book => book.BookAuthors)
                .HasForeignKey(bookAuthor => bookAuthor.BookId);

            modelBuilder.Entity<BookAuthor>()
                .HasOne(bookAuthor => bookAuthor.Author)
                .WithMany(author => author.BookAuthors)
                .HasForeignKey(bookAuthor => bookAuthor.AuthorId);

            modelBuilder.Entity<Book>()
                .HasOne(book => book.User)
                .WithMany()
                .HasForeignKey(book => book.UserId);

            modelBuilder.Entity<Book>()
                .HasOne(book => book.Genre)
                .WithMany(genre => genre.Books)
                .HasForeignKey(book => book.GenreId);

            modelBuilder.Entity<ReadingRecord>()
                .HasOne(readingRecord => readingRecord.Book)
                .WithOne(book => book.ReadingRecord)
                .HasForeignKey<ReadingRecord>(readingRecord => readingRecord.BookId);

            var hasher = new BookApp.Helpers.PasswordHasher();

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "Микола",
                    Email = "test@email.com",
                    Password = hasher.HashPassword("1234") 
                }
            );
        }



    }

}
//DbContext — це вся база даних
//DbSet — це одна конкретна таблиця в цій базі
//Entity / модель — це один рядок у таблиці