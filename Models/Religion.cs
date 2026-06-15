namespace KmsDesktop.Models
{
    public enum Religion
    {
        BUD,
        CHR,
        ISL,
        HIN,
        JEW,
        SIK,
        OHI,
        CHI,
        OTH,
        NA
    }

    public static class ReligionExtensions
    {
        public static string ToThai(this Religion religion)
        {
            return religion switch
            {
                Religion.BUD => "ศาสนาพุทธ",
                Religion.CHR => "ศาสนาคริสต์",
                Religion.ISL => "ศาสนาอิสลาม",
                Religion.HIN => "ศาสนาฮินดู",
                Religion.JEW => "ศาสนายิว",
                Religion.SIK => "ศาสนาซิกซ์",
                Religion.OHI => "ศาสนาพราห์ม",
                Religion.CHI => "ศาสนาชินโต",
                Religion.OTH => "ศาสนาอื่นๆ",
                _ => "ไม่มีศาสนา"
            };
        }

        public static string ToEng(this Religion religion)
        {
            return religion switch
            {
                Religion.BUD => "Buddhism",
                Religion.CHR => "Chistianity",
                Religion.ISL => "Islam",
                Religion.HIN => "Hinduism",
                Religion.JEW => "Judaism",
                Religion.SIK => "Sikhism",
                Religion.OHI => "Pram",
                Religion.CHI => "Chinto",
                Religion.OTH => "Other",
                _ => "N/A"
            };
        }

        public static int ToPsmCode(this Religion religion)
        {
            return religion switch
            {
                Religion.BUD => 1,
                Religion.CHR => 2,
                Religion.ISL => 3,
                Religion.HIN => 4,
                Religion.JEW => 7,
                Religion.SIK => 8,
                Religion.OHI => 5,
                Religion.CHI => 6,
                Religion.OTH => 24,
                _ => 99
            };
        }

        public static Religion FromPsmCode(int code)
        {
            return code switch
            {
                1 => Religion.BUD,
                2 => Religion.CHR,
                3 => Religion.ISL,
                4 => Religion.HIN,
                5 => Religion.OHI,
                6 => Religion.CHI,
                7 => Religion.JEW,
                8 => Religion.SIK,
                99 => Religion.NA,
                _ => Religion.OTH
            };
        }
    }
}
