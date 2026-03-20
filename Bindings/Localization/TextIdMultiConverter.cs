using System;
using System.Globalization;
using System.Windows.Data;
using CodingSeb.Localization;

namespace Bindings.Localization
{
    public class TextIdMultiConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 0 || values[0] is not string textId || string.IsNullOrWhiteSpace(textId))
            {
                return string.Empty;
            }

            return Loc.Tr(textId);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
