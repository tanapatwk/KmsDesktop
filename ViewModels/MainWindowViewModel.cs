using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using KmsDesktop.Models;
using KmsDesktop.Services;

namespace KmsDesktop.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private string _title;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private string _totalStudentsText;
        public string TotalStudentsText
        {
            get => _totalStudentsText;
            set => SetProperty(ref _totalStudentsText, value);
        }

        public ObservableCollection<ClassroomStudentSum> Classrooms { get; } = new ObservableCollection<ClassroomStudentSum>();

        private Setting _setting;
        private IDbConnection _psmConn;
        private PSMClassroomStudentSumFactory _cif;
        private Avalonia.Threading.DispatcherTimer _timer;

        public MainWindowViewModel()
        {
            LoadSettingsAndData();
        }

        public IDbConnection GetPsmConnection() => _psmConn;
        public Setting GetSetting() => _setting;

        private void LoadSettingsAndData()
        {
            _setting = Setting.Read("setting.xml");
            Title = $"โปรแกรมจัดการรายชื่อนักเรียน     ปีการศึกษา {_setting.EduYear}";

            // Register CodePagesEncodingProvider to support Windows-874 / TIS-620
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            // Initialize warning converter quota file reference
            KmsDesktop.Views.Converters.StudentLimitedWarningConverter.StdLimited = new CSVStudentLimited(_setting.StudentLimitedFileLocation);

            try
            {
                // Try connecting to Access database
                _psmConn = DatabaseConnectionFactory.AccessConnection(
                    PSMConfig.MDB_FILE, 
                    PSMConfig.MDW_FILE, 
                    PSMConfig.USER, 
                    PSMConfig.PASSWORD);

                if (_psmConn is SqliteConnectionWrapper)
                {
                    Console.WriteLine("Running in SQLite mock/testing mode (KmsTest.db).");
                }

                _cif = new PSMClassroomStudentSumFactory(_psmConn);
                _cif.SetEduYear(_setting.EduYear);
                _cif.ShowNullAdvisorClass(_setting.ShowNullAdvClass);

                RefreshClassroomList();

                // Setup auto-refresh timer matching Swing Timer
                _timer = new Avalonia.Threading.DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(_setting.TimeInterval)
                };
                _timer.Tick += (s, e) =>
                {
                    _cif.UpdateClassroomInfoList();
                    UpdateClassroomCollection();
                };
                _timer.Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Warning: Database connection failed (normal if not running on Windows or missing driver): " + ex.Message);
                TotalStudentsText = "0 (ฐานข้อมูล Access ไม่สนับสนุนบน macOS)";
                
                // Load dummy data for UI testing in development
                LoadDummyData();
            }
        }

        private void RefreshClassroomList()
        {
            if (_cif == null) return;
            var list = _cif.CreateClassroomInfoList();
            Classrooms.Clear();
            foreach (var item in list)
            {
                Classrooms.Add(item);
            }
            UpdateTotalStudents();
        }

        private void UpdateClassroomCollection()
        {
            UpdateTotalStudents();
            // Refresh observable collection to update UI bindings
            var list = Classrooms.ToArray();
            Classrooms.Clear();
            foreach (var item in list)
            {
                Classrooms.Add(item);
            }
        }

        private void UpdateTotalStudents()
        {
            int sum = Classrooms.Sum(c => c.Total);
            TotalStudentsText = sum.ToString();
        }

        private void LoadDummyData()
        {
            Classrooms.Clear();
            Classrooms.Add(new ClassroomStudentSum("อ.1", 1, 15, 12, "นางสมศรี ดีใจ") { GradeCode = "01" });
            Classrooms.Add(new ClassroomStudentSum("อ.1", 2, 10, 14, "นางสมหมาย มุ่งมั่น") { GradeCode = "01" });
            Classrooms.Add(new ClassroomStudentSum("ป.1", 1, 20, 18, "นายประเสริฐ เลิศดี") { GradeCode = "11" });
            Classrooms.Add(new ClassroomStudentSum("ป.1", 2, 22, 19, "นางสาวสมจิตร รักเรียน") { GradeCode = "11" });
            Classrooms.Add(new ClassroomStudentSum("ป.6", 1, 25, 23, "นายอำพล พลศึกษา") { GradeCode = "16" });
            UpdateTotalStudents();
        }
    }
}
