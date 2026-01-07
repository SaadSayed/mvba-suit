using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Envelope Service Contact")]
// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant : DomainEntity<EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant>, ICanSetEFileTexasCaseFilingEnvelope
	{
		[NaturalKey]
		public virtual int ParticipantId { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFileTexasCaseFilingEnvelope EFileTexasCaseFilingEnvelope { get; set; } = null; // not null in the db
    }
}