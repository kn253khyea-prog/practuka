using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp.Models.Entities
{
    internal class Author: BaseEntity
    {
        public string FullName { get; set; } = string.Empty;

        public string? Country { get; set; }

        public int? BirthYear { get; set; }

        public List<BookAuthor> BookAuthors { get; set; } = new();
    }
}
