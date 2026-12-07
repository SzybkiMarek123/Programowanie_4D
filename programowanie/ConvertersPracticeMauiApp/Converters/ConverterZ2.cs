using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConvertersPracticeMauiApp.Converters
{
    public class ConverterZ2 : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            bool zadaniedrugieczywystepujeteksttegotypu = false;
            string text = (string)value;
            if (!string.IsNullOrWhiteSpace(text))
            {
                zadaniedrugieczywystepujeteksttegotypu = true;
            }
            return zadaniedrugieczywystepujeteksttegotypu;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
