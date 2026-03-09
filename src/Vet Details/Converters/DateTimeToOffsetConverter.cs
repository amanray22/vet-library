using System;
using Windows.UI.Xaml.Data;

namespace Vet_Details.Converters
{
    /// <summary>
    /// This converter is used to convert between DateTime (used in the model) 
    /// and DateTimeOffset (used in UI controls like CalendarDatePicker)
    /// </summary>
    public class DateTimeToOffsetConverter : IValueConverter
    {
        /// <summary>
        /// Convert a DateTime from the model to DateTimeOffset for UI binding
        /// </summary>
        /// <param name="value">The value from the model (DateTime)</param>
        /// <param name="targetType">Target type</param>
        /// <param name="parameter">Optional parameter</param>
        /// <param name="language">Language info</param>
        /// <returns>DateTimeOffset object for UI, or MinValue if conversion fails</returns>
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            try
            {
                if (value == null) return null; // No value to convert
                DateTime date = (DateTime)value;
                return new DateTimeOffset(date); // Wrap DateTime in DateTimeOffset
            }
            catch (Exception)
            {
                // Return minimal value if conversion fails to prevent crashes
                return DateTimeOffset.MinValue;
            }
        }

        /// <summary>
        /// Convert back from DateTimeOffset (UI) to DateTime (model)
        /// </summary>
        /// <param name="value">The value from UI (DateTimeOffset)</param>
        /// <param name="targetType">Target type </param>
        /// <param name="parameter">Optional parameter </param>
        /// <param name="language">Language info</param>
        /// <returns>DateTime object for model, or MinValue if conversion fails</returns>
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            try
            {
                if (value == null) return null; // No value to convert back
                DateTimeOffset dateTimeo = (DateTimeOffset)value;
                return dateTimeo.DateTime; // Extract DateTime from DateTimeOffset
            }
            catch (Exception)
            {
                // Return minimal value if conversion fails to prevent crashes
                return DateTime.MinValue;
            }
        }
    }
}

