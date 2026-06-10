using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp.Models.Entities
{
    internal class Genre:BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public List<Book> Books { get; set; } = new();
    }
}
