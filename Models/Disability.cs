namespace KmsDesktop.Models
{
    public class Disability
    {
        public int Code { get; }
        public string Name { get; }

        public Disability(int code, string name)
        {
            Code = code;
            Name = name;
        }

        public override string ToString()
        {
            return $"[Code] = {Code},\t[Name] = {Name}";
        }
    }
}
