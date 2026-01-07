using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.EnterpriseData
{
	[RavenDbCollectionName("SuitProcessingInstruction")]
	[DomainEntityUIDescription("Suit Processing Instruction")]

	public class SuitProcessingInstruction : IHaveStringId
	{
		public string CountyKey { get; set; }
		public string JurisdictionKey { get; set; }
		public string Instructions { get; set; }
		public string Id => (JurisdictionKey??CountyKey).ToFullyQualifiedRavenDbId<SuitProcessingInstruction>();
	}
}