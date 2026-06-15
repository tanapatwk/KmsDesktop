namespace KmsDesktop.Models
{
    public class Grade
    {
        public string GCode { get; }
        public string PCode { get; }
        public string GFullText { get; }
        public int GClassify { get; }

        public Grade(string code, string psmGradeCode, string fullText, int classify)
        {
            GCode = code;
            PCode = psmGradeCode;
            GFullText = fullText;
            GClassify = classify;
        }

        public override string ToString()
        {
            return GFullText;
        }
    }
}
