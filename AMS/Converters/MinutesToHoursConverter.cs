using System;
using System.Globalization;
using System.Windows.Data;

namespace AMS.Converters
{
	public class MinutesToHoursConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is int minutes)
			{
				return (minutes / 60.0).ToString("F1") + " h";
			}

			return value;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}