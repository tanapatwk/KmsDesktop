using System;
using System.Data;
using Avalonia.Controls;
using Avalonia.Threading;
using KmsDesktop.Models;
using KmsDesktop.Services;
using KmsDesktop.Views.Converters;

namespace KmsDesktop.Views
{
    public partial class ClassroomInfoDialog : Window
    {
        private readonly IDbConnection _conn;
        private readonly ClassroomStudentSum _classroomInfo;
        private readonly Setting _setting;
        private readonly StudentPSM_RefDBManager _sm;
        private DispatcherTimer _timer;

        // Default constructor for designer
        public ClassroomInfoDialog()
        {
            InitializeComponent();
        }

        public ClassroomInfoDialog(IDbConnection conn, ClassroomStudentSum classroomInfo, Setting setting)
        {
            InitializeComponent();
            
            _conn = conn;
            _classroomInfo = classroomInfo;
            _setting = setting;

            // Initialize credit warning converter reference
            StudentCreditProblemConverter.CrPb = new CreditProblem(_setting.CreditProblemFileLocation);

            _sm = new StudentPSM_RefDBManager(_conn, _conn);
            _sm.SetEduYear(_setting.EduYear);

            LoadHeaderData();
            RefreshStudentList();
            StartRefreshTimer();
        }

        private void LoadHeaderData()
        {
            ClassroomNameText.Text = _classroomInfo.ClassroomName;
            AdvisorNameText.Text = _classroomInfo.AdvName ?? "ไม่มีครูประจำชั้น";
            MaleCountText.Text = $"{_classroomInfo.MaleAmount} คน";
            FemaleCountText.Text = $"{_classroomInfo.FemaleAmount} คน";
            TotalCountText.Text = $"{_classroomInfo.Total} คน";
        }

        private void RefreshStudentList()
        {
            try
            {
                var stdList = _sm.GetStudentByClass(_classroomInfo.ClassroomName, null);
                StudentGrid.ItemsSource = stdList;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading students in dialog: " + ex.Message);
                
                // Fallback dummy data for designer / testing on macOS
                LoadDummyStudents();
            }
        }

        private void StartRefreshTimer()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(_setting.TimeInterval)
            };
            _timer.Tick += (s, e) =>
            {
                RefreshStudentList();
                LoadHeaderData();
            };
            _timer.Start();
        }

        private void LoadDummyStudents()
        {
            var dummyList = new[]
            {
                new Student(1001) { Prefix = new Prefix(1, "ด.ช.", "เด็กชาย"), StdName = "สมชาย", StdSurname = "รักดี" },
                new Student(1002) { Prefix = new Prefix(2, "ด.ญ.", "เด็กหญิง"), StdName = "สมศรี", StdSurname = "รักสวย" },
                new Student(1003) { Prefix = new Prefix(1, "ด.ช.", "เด็กชาย"), StdName = "มานะ", StdSurname = "อดทน" },
                new Student(1004) { Prefix = new Prefix(2, "ด.ญ.", "เด็กหญิง"), StdName = "ปิติ", StdSurname = "ยินดี" }
            };
            StudentGrid.ItemsSource = dummyList;
        }

        protected override void OnClosing(WindowClosingEventArgs e)
        {
            _timer?.Stop();
            base.OnClosing(e);
        }
    }
}
