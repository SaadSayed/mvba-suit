using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service.eFileTexas
{
    public class CaseTypeInfo : IEFileTexasCode
    {
        public EFileTexasFilingType FilingType { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }
}