using BookApp.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp.Models.Entities
{
    public class Book : BaseEntity
    {
        public string Title { get; set; } = string.Empty;

        public int? Year { get; set; }

        public int? PageCount { get; set; }

        public string? Description { get; set; }

        public string? ISBN { get; set; }

        public string? CoverPath { get; set; }

        public ReadingStatus ReadingStatus { get; set; } = ReadingStatus.Planned;

        public int? Rating { get; set; }

        public bool IsFavorite { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.Now;

        public AddingSource AddingSource { get; set; } = AddingSource.BasicAdding;

        public int UserId { get; set; }

        public User User { get; set; } = null!;

      //  public Genre? Genre { get; set; }

        public List<BookAuthor> Authors { get; set; } = new();

        public ReadingRecord? ReadingRecord { get; set; }

        public List<BookGenresID> bookGenres { get; set; } = new();
    }
}
