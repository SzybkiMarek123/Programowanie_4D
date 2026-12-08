using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConvertersPracticeMauiApp.Converters
{
    public class ConverterZ7 : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return Binding.DoNothing;
            }


            if ((string)value == "Pilny")
            {
                return new Color(255, 0, 0);
            }
            else if ((string)value == "Ważny")
            {
                return new Color(255, 165, 0);
            }
            else if ((string)value == "Zwykły")
            {
                return new Color(128, 128, 128);
            }
            else
            {
                return Binding.DoNothing;
            }
            
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
