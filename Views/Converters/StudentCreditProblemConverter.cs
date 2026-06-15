using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using KmsDesktop.Models;
using KmsDesktop.Services;

namespace KmsDesktop.Views.Converters
{
    public class StudentCreditProblemConverter : IValueConverter
    {
        public static CreditProblem CrPb { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Student std && CrPb != null)
            {
                string problem = CrPb.CheckCredit(std.StdId);
                if (problem != null)
                {
                    // Pink background for students with credit problems
                    return new SolidColorBrush(Color.Parse("#FFC0CB"));
                }
            }
            return Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
