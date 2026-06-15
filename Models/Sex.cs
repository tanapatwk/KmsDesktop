namespace KmsDesktop.Models
{
    public enum Sex
    {
        MALE,
        FEMALE,
        NA
    }

    public static class SexExtensions
    {
        public static string ToText(this Sex sex)
        {
            return sex switch
            {
                Sex.MALE => "ผู้ชาย",
                Sex.FEMALE => "ผู้หญิง",
                _ => "ไม่ระบุ"
            };
        }
    }
}
