using System.Data;
using KmsDesktop.Models;

namespace KmsDesktop.Services
{
    public class ReferenceClassDBFactory
    {
        public DisabilityDBFactory DisabilityFt { get; }
        public GradeDBFactory GradeFt { get; }
        public PrefixDBFactory PrefixFt { get; }
        public StudentStatusDBFactory StdStatusFt { get; }
        public ThAddressDBFactory ThAddrFt { get; }

        public ReferenceClassDBFactory(IDbConnection conn)
        {
            DisabilityFt = new DisabilityDBFactory(conn);
            GradeFt = new GradeDBFactory(conn);
            PrefixFt = new PrefixDBFactory(conn);
            StdStatusFt = new StudentStatusDBFactory(conn);
            ThAddrFt = new ThAddressDBFactory(conn);
        }

        public Grade GetGradeByCode(string gradeCode) => GradeFt.ByCode(gradeCode);
        public Grade GetGradeByFullName(string gradeFullName) => GradeFt.ByFullName(gradeFullName);
        public Grade GetGradeByPSMCode(string psmCode) => GradeFt.ByPSMCode(psmCode);

        public Prefix GetPrefixByCode(int prefixCode) => PrefixFt.ByCode(prefixCode);
        public Prefix GetPrefixByShortThai(string shortText) => PrefixFt.ByShortThai(shortText);
        public Prefix GetPrefixByFullText(string fullText) => PrefixFt.ByFullText(fullText);

        public StudentStatus GetStdStatusByCode(int stdStatusCode) => StdStatusFt.ByCode(stdStatusCode);
        public StudentStatus GetStdStatusByText(string stdStatusText) => StdStatusFt.ByText(stdStatusText);

        public ThAddress GetThAddressByCode(int thAddrcode) => ThAddrFt.AddressByCode(thAddrcode);

        public Disability GetDisabilityByCode(int disabilityCode) => DisabilityFt.ByCode(disabilityCode);
        public Disability GetDisabilityByText(string disabilityText) => DisabilityFt.ByText(disabilityText);
    }
}
