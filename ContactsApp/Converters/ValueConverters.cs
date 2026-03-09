using System.Globalization;
using System.IO;
using Microsoft.Maui.Controls;

namespace ContactsApp.Converters;


public class InvertedBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return !boolValue;
        return false;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return !boolValue;
        return false;
    }
}


public class NotNullToBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value != null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return false;
    }
}

public class NameLabelConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string str && !string.IsNullOrWhiteSpace(str))
        {
            return str[0].ToString().ToUpper();
        }

        return string.Empty;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
public class ToDateConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateTime dateTime)
            return dateTime;
        if (value is DateTimeOffset dateTimeOffset)
            return dateTimeOffset.DateTime;
        return DateTime.Now;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateTime dateTime)
            return dateTime;
        return null!;
    }
}

public class StringNullOrEmptyToBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return string.IsNullOrEmpty(value as string);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}


public class IsZeroConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int intValue)
            return intValue == 0;
        
        if (value is double doubleValue)
            return doubleValue == 0;
        
        if (value is long longValue)
            return longValue == 0;
        
        return true; // Default to true if value is null or unknown type
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class ImagePathConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string imagePath || string.IsNullOrEmpty(imagePath))
            return null;

        if (imagePath.StartsWith("http://") || imagePath.StartsWith("https://"))
            return imagePath;

        var fullPath = Path.Combine(FileSystem.AppDataDirectory, "ContactImages", imagePath);
        
        if (File.Exists(fullPath))
            return ImageSource.FromFile(fullPath);

        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class ImageLabelConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string imagePath && !string.IsNullOrEmpty(imagePath))
            return "Change picture";

        return "Add picture";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class BoolToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not bool boolValue || parameter is not string colorParam)
            return Colors.Transparent;

        var colors = colorParam.Split('|');
        if (colors.Length != 2)
            return Colors.Transparent;

        var selectedColor = boolValue ? colors[0] : colors[1];

        if (selectedColor == "Transparent")
            return Colors.Transparent;
        if (selectedColor == "White")
            return Colors.White;
        if (selectedColor == "Black")
            return Colors.Black;

        return Color.FromArgb(selectedColor);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class IntToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int intValue)
            return intValue > 0;

        return false;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class IntToBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int intValue)
            return intValue == 0;

        return true;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
public class BoolToSignInOutTextConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return boolValue ? "Sign Out" : "Sign In with Google";

        return "Sign In with Google";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class BoolToChangeColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isPositive)
        {
            return isPositive ? Color.FromArgb("#4CAF50") : Color.FromArgb("#F44336");
        }
        return Colors.Gray;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class StringNotNullOrEmptyToBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return !string.IsNullOrEmpty(value as string);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class NullableDoubleNotNullToBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is double nullableDouble)
        {
            return nullableDouble;
        }
        return false;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class SortByToBackgroundConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string currentSort && parameter is string sortOption)
        {
            return currentSort == sortOption 
                ? Color.FromArgb("#2196F3") // Selected background
                : Colors.Transparent;        // Unselected background
        }
        return Colors.Transparent;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class SortByToTextColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string currentSort && parameter is string sortOption)
        {
            return currentSort == sortOption 
                ? Colors.White                    // Selected text color
                : Color.FromArgb("#2196F3");      // Unselected text color
        }
        return Color.FromArgb("#2196F3");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class SudokuCellValueConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int intValue && intValue > 0)
            return intValue.ToString();
        return string.Empty;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class SudokuCellBackgroundConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // parameter format: "IsSelected|IsHighlighted|IsConflict|IsGiven"
        if (parameter is not string state)
            return Colors.White;

        var parts = state.Split('|');
        if (parts.Length != 4)
            return Colors.White;

        bool isSelected = bool.Parse(parts[0]);
        bool isHighlighted = bool.Parse(parts[1]);
        bool isConflict = bool.Parse(parts[2]);
        bool isGiven = bool.Parse(parts[3]);

        if (isConflict)
            return Color.FromArgb("#FFCDD2"); // Light red
        if (isSelected)
            return Color.FromArgb("#BBDEFB"); // Light blue
        if (isHighlighted)
            return Color.FromArgb("#E3F2FD"); // Very light blue
        if (isGiven)
            return Color.FromArgb("#F5F5F5"); // Light gray

        return Colors.White;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class SudokuCellTextColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // parameter: "IsGiven|IsConflict"
        if (parameter is not string state)
            return Colors.Black;

        var parts = state.Split('|');
        if (parts.Length != 2)
            return Colors.Black;

        bool isGiven = bool.Parse(parts[0]);
        bool isConflict = bool.Parse(parts[1]);

        if (isConflict)
            return Color.FromArgb("#D32F2F"); // Red
        if (isGiven)
            return Colors.Black;

        return Color.FromArgb("#2196F3"); // Blue for user input
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class BoolToFontAttributesConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isGiven && isGiven)
            return FontAttributes.Bold;
        return FontAttributes.None;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class BoolToNoteModeTextConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isNoteMode)
            return isNoteMode ? "Note: ON" : "Note";
        return "Note";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
