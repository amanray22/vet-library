using System;
using Windows.UI.Xaml.Data;

namespace Vet_Details.Converters
{

    //String Format Converter 
    public class StringFormatConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value == null) return string.Empty;

            // Check if the value is DateTime or DateTimeOffset
            if (value is DateTime dt)
            {
                if (parameter is string format)
                {
                    if (format.ToLower() == "dateonly")
                        return dt.ToString("yyyy-MM-dd"); // Only date
                    else
                        return string.Format(format, dt);
                }
                return dt.ToString();
            }

            if (value is DateTimeOffset dto)
            {
                if (parameter is string format)
                {
                    if (format.ToLower() == "dateonly")
                        return dto.Date.ToString("yyyy-MM-dd"); // Only date
                    else
                        return string.Format(format, dto.Date);
                }
                return dto.Date.ToString();
            }

            // Default: apply format if any
            if (parameter is string strFormat)
                return string.Format(strFormat, value);

            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}

