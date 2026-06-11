using BookApp.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp.Models
{
    public class BookGenresID
    {
        public int BookId;
        public Book Book {  get; set; }
        public int GenreId;
        public Genre Genre { get; set; } 
    }
}
