using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using KmsDesktop.Models;
using KmsDesktop.Services;

namespace KmsDesktop.Views.Converters
{
    public class StudentLimitedWarningConverter : IMultiValueConverter
    {
        public static CSVStudentLimited StdLimited { get; set; }

        public object Convert(IList<object> values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null || values.Count < 2 || StdLimited == null)
                return Brushes.Transparent;

            var row = values[0] as ClassroomStudentSum;
            string col = values[1] as string;

            if (row == null || string.IsNullOrEmpty(col))
                return Brushes.Transparent;

            int maxStd = StdLimited.GetMaxStudentInClass(row.ClassroomName);
            int total = row.Total;

            if (total >= maxStd)
            {
                // Pink background for capacity overflow
                return new SolidColorBrush(Color.Parse("#FFC0CB"));
            }
            if (total >= maxStd - 2)
            {
                // Yellow background for near capacity
                return Brushes.Yellow;
            }
            if (col == "Male" && row.MaleAmount >= maxStd / 2)
            {
                // Orange background for high male concentration in Male column
                return Brushes.Orange;
            }
            if (col == "Female" && row.FemaleAmount >= maxStd / 2)
            {
                // Orange background for high female concentration in Female column
                return Brushes.Orange;
            }

            return Brushes.Transparent;
        }
    }
}
