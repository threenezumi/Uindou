using System;
using Microsoft.UI.Xaml.Data;

namespace Uindou.Helpers
{
    /// <summary>
    /// Converter that converts between an Enum and a String (used for ComboBox Tag binding).
    /// </summary>
    public class EnumToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return value?.ToString() ?? string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            if (value is string str && !string.IsNullOrEmpty(str))
            {
                // Remove generic types for clarity if any
                var type = Nullable.GetUnderlyingType(targetType) ?? targetType;
                if (type.IsEnum)
                {
                    return Enum.Parse(type, str);
                }
            }
            return null!;
        }
    }
}
