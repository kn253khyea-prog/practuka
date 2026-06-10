using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp.Models.Entities
{
    internal class ReadingRecord:BaseEntity
    {
        public int BookId { get; set; }

        public Book Book { get; set; } = null!;

        public DateTime? StartDate { get; set; }

        public DateTime? FinishDate { get; set; }

        public string? Note { get; set; }
    }
}
