using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace IDCP.Converters
{
	public class BoolToVisibilityConverterBackward : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is bool flag && flag)
				return Visibility.Hidden;

			return Visibility.Visible;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is Visibility visibility)
				return visibility == Visibility.Hidden;

			return false;
		}
	}
}
