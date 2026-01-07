using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service.eFileTexas
{
    public class CourtInfo : IEFileTexasCode
    {
        public bool AllowFilingIntoNonIndexedCase { get; set; }
        public EFileTexasFilingType FilingType { get; set; }
        public OptionalRequiredNotAllowed EnvelopeLevelCommentConfiguration { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }
}