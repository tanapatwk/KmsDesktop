namespace KmsDesktop.Models
{
    public class StudentStatus
    {
        public int Code { get; }
        public string Text { get; }

        public StudentStatus(int code, string status)
        {
            Code = code;
            Text = status;
        }

        public override string ToString()
        {
            return Text;
        }
    }
}
