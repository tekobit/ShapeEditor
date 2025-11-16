using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace ShapeEditor.Converters; 

public class NullToMinConverter : IValueConverter
{
    public double MinValue { get; set; } = 10.0;

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value == null)
        {
            return MinValue;
        }

        return value;
    }
}