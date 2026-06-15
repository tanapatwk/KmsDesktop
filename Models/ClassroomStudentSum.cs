namespace KmsDesktop.Models
{
    public class ClassroomStudentSum
    {
        public int EduYear { get; set; }
        public string GradeCode { get; set; }
        public string Grade { get; set; }
        public int Classroom { get; set; }
        public int MaleAmount { get; set; }
        public int FemaleAmount { get; set; }
        public string AdvName { get; set; }
        public string AdvCode { get; set; }

        public ClassroomStudentSum(string grade, int classroom)
        {
            Grade = grade;
            Classroom = classroom;
            MaleAmount = 0;
            FemaleAmount = 0;
        }

        public ClassroomStudentSum(string grade, int classroom, int maleAmount, int femaleAmount, string advisor)
        {
            Grade = grade;
            Classroom = classroom;
            MaleAmount = maleAmount;
            FemaleAmount = femaleAmount;
            AdvName = advisor;
        }

        public int Total => MaleAmount + FemaleAmount;

        public void setAdvisor(string advisorName)
        {
            AdvName = advisorName;
        }

        public string ClassroomName
        {
            get
            {
                string sp = Grade == "ตอ." ? " " : "/";
                return $"{Grade}{sp}{Classroom}";
            }
        }

        public bool Compare(string classroomName)
        {
            string[] crn;
            if (classroomName.StartsWith("ตอ."))
            {
                crn = classroomName.Split(' ');
            }
            else
            {
                crn = classroomName.Split('/');
            }
            if (crn.Length < 2) return false;
            return crn[0] == Grade && int.TryParse(crn[1], out int num) && num == Classroom;
        }

        public override string ToString()
        {
            return $"{ClassroomName}\t นร.ชาย {MaleAmount}, นร.หญิง {FemaleAmount} รวม {Total}, ครูประจำชั้น {AdvName}";
        }
    }
}
