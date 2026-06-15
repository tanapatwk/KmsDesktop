using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using KmsDesktop.Models;
using KmsDesktop.ViewModels;

namespace KmsDesktop.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnFindStudentClick(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Find student clicked");
        }

        private void OnPrepareNewEduYearClick(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Prepare new eduyear clicked");
        }

        private void OnChangeStudentIdClick(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Change student ID clicked");
        }

        private void OnImportDataClick(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Import data clicked");
        }

        private void OnExportDataClick(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Export data clicked");
        }

        private void OnSettingsClick(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Settings clicked");
        }

        private void OnExitClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void OnReportTotalSummaryClick(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Report total summary clicked");
        }

        private void OnReportNotRegisteredClick(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Report not registered clicked");
        }

        private void OnReportUnpaidSummaryClick(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Report unpaid summary clicked");
        }

        private void OnReportDailyReceiptClick(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Report daily receipt clicked");
        }

        private void OnReportSchoolBusClick(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Report school bus clicked");
        }

        private void OnAboutClick(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("About clicked");
        }

        private async void OnDataGridDoubleTapped(object sender, TappedEventArgs e)
        {
            var grid = sender as DataGrid;
            if (grid?.SelectedItem is ClassroomStudentSum selectedClassroom)
            {
                var vm = DataContext as MainWindowViewModel;
                if (vm == null) return;

                var dialog = new ClassroomInfoDialog(vm.GetPsmConnection(), selectedClassroom, vm.GetSetting());
                await dialog.ShowDialog(this);
            }
        }
    }
}