using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp.Models.Entities
{
    public class Genre:BaseEntity
    {
       
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public List<BookGenresID> bookGenres { get; set; } = new();
    }
}
