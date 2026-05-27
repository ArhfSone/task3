using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace BusStop.App.Converters
{
    /// <summary>
    /// Конвертирует булево значение в цветную кисть.
    /// Используется для индикации состояния (например, переполнения автобуса).
    /// </summary>
    public class BoolToColorConverter : IValueConverter
    {
        /// <summary>
        /// Цвет для значения <c>false</c>. По умолчанию синий.
        /// </summary>
        public Color FalseColor { get; set; } = Colors.Blue;

        /// <summary>
        /// Цвет для значения <c>true</c>. По умолчанию красный.
        /// </summary>
        public Color TrueColor { get; set; } = Colors.Red;

        /// <summary>
        /// Преобразует <see cref="bool"/> в <see cref="SolidColorBrush"/>.
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool booleanValue)
            {
                return new SolidColorBrush(booleanValue ? TrueColor : FalseColor);
            }

            return new SolidColorBrush(FalseColor); // или значение по умолчанию
        }

        /// <summary>
        /// Обратное преобразование не поддерживается.
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException("Обратное преобразование не поддерживается.");
        }
    }
}