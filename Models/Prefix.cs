namespace KmsDesktop.Models
{
    public class Prefix
    {
        public int Code { get; }
        public string ShortThai { get; }
        public string Thai { get; }

        public Prefix(int code, string shortThai, string thai)
        {
            Code = code;
            ShortThai = shortThai;
            Thai = thai;
        }

        public override string ToString()
        {
            return Thai;
        }
    }
}
