namespace KmsDesktop.Models
{
    public class Classroom
    {
        public string GradeText { get; set; }
        public string GradeCode { get; set; }
        public int ClassroomNumber { get; set; }
        public string PrefixAdv { get; set; }
        public string AdvisorName { get; set; }
        public string AdvisorSurname { get; set; }

        public override string ToString()
        {
            string sip = GradeCode == "00" ? " " : "/";
            string advName = AdvisorName ?? "";
            string advSurname = AdvisorSurname ?? "";
            return $"ชั้น {GradeText}{sip}{ClassroomNumber} ครูประจำชั้น : {advName} {advSurname}";
        }
    }
}
