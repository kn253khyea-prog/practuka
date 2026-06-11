using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using BookApp.Models.Entities;

namespace BookApp.Helpers
{
    public class ValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is List<BookAuthor> bookAuthors && bookAuthors.Any())
            {
                return string.Join(", ", bookAuthors.Select(ba => ba.Author?.FullName ?? "Невідомий автор"));
            }

            return "Автор не вказаний";
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
