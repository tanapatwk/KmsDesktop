using System;

namespace KmsDesktop.Models
{
    public class Student : ICloneable
    {
        public enum StudentFlag
        {
            NEW,
            UPDATE,
            DEL,
            OK
        }

        private StudentFlag _flag = StudentFlag.NEW;

        public int StdId { get; }
        public int StdClassID { get; set; } = 0;

        private Prefix _prefix;
        public Prefix Prefix
        {
            get => _prefix;
            set { _flag = StudentFlag.UPDATE; _prefix = value; }
        }

        private string _stdName;
        public string StdName
        {
            get => _stdName;
            set { _flag = StudentFlag.UPDATE; _stdName = value ?? ""; }
        }

        private string _stdSurname;
        public string StdSurname
        {
            get => _stdSurname;
            set { _flag = StudentFlag.UPDATE; _stdSurname = value ?? ""; }
        }

        private string _nationId;
        public string NationId
        {
            get => _nationId;
            set { _flag = StudentFlag.UPDATE; _nationId = value; }
        }

        public DateTime? BirthDate { get; set; }
        public Sex? Sex { get; set; }
        public Religion? Religion { get; set; }
        public string Address { get; set; }
        public ThAddress AddressCode { get; set; }
        public string ZipCode { get; set; }
        public string PhoneNumber { get; set; }
        public Disability DisabilityType { get; set; }
        public string DisabledNumber { get; set; }
        public DateTime? DisableExpDate { get; set; }
        public StudentStatus StudentStatus { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public string FromSchool { get; set; } = "";
        public ThAddress AddrCodeFromSchool { get; set; }
        public bool EquipmentSupport { get; set; } = true;
        public bool BookSupport { get; set; } = true;
        public bool UniformSupport { get; set; } = true;
        public bool ActivitySupport { get; set; } = true;
        public Prefix FatherPrefixName { get; set; }
        public string FatherName { get; set; }
        public string FatherSurname { get; set; }
        public string FatherPhoneNum { get; set; }
        public Prefix MotherPrefixName { get; set; }
        public string MotherName { get; set; }
        public string MotherSurname { get; set; }
        public string MotherPhoneNum { get; set; }
        public Prefix GurdianPrefixName { get; set; }
        public string GurdianName { get; set; }
        public string GurdianSurname { get; set; }
        public string GurdianPhoneNum { get; set; }
        public int Classroom { get; set; } = 0;
        public Grade Grade { get; set; }
        public DateTime? ResignDate { get; set; }
        public string ResignResult { get; set; } = "";
        
        public StudentFlag Flag
        {
            get => _flag;
            set => _flag = value;
        }

        public string UserFlag { get; set; }
        public bool Wellfare { get; set; } = false;
        public string Note { get; set; } = "";

        public Student(int stdId)
        {
            StdId = stdId;
        }

        public string FullName => $"{(Prefix != null ? Prefix.ShortThai : "")}{StdName} {StdSurname}".Trim();

        public object Clone()
        {
            return MemberwiseClone();
        }
    }
}
