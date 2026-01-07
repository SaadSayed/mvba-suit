using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Common.Dataload
{
    public class EFileTexasPaymentAccount : IHaveStringId
    {
        public string Id => CourtCode.ToFullyQualifiedRavenDbId<EFileTexasPaymentAccount>();
        public string CourtCode { get; set; }
        public string Guid { get; set; }
    }
}