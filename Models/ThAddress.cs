namespace KmsDesktop.Models
{
    public class ThAddress
    {
        public int Code { get; }
        public string Name { get; }

        public ThAddress(string addr, int addrCode)
        {
            Code = addrCode;
            Name = addr;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
