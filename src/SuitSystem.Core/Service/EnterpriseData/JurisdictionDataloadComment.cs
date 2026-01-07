using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.EnterpriseData
{
	[RavenDbCollectionName("JurisdictionDataloadComment")]
	[DomainEntityUIDescription("Jurisdiction Dataload Comment")]

	public class JurisdictionDataloadComment : IHaveStringId
	{
		public string JurisdictionKey { get; set; }
		public string Comment { get; set; }
		public string Id => JurisdictionKey.ToFullyQualifiedRavenDbId<JurisdictionDataloadComment>();
	}
	[RavenDbCollectionName("SubjurisdictionDataloadComment")]
	[DomainEntityUIDescription("Subjurisdiction Dataload Comment")]

	public class SubjurisdictionDataloadComment : IHaveStringId
	{
		public string SubjurisdictionKey { get; set; }
		public string Comment { get; set; }
		public string Id => SubjurisdictionKey.ToFullyQualifiedRavenDbId<SubjurisdictionDataloadComment>();
	}
}