using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Envelope Service Contact")]
// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class EFileTexasCaseFilingEnvelopeServiceContact : DomainEntity<EFileTexasCaseFilingEnvelopeServiceContact>, ICanSetEFileTexasCaseFilingEnvelope
	{
		[NaturalKey]
        [CanBeNull]
		public virtual string ServiceContactGuid { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFileTexasCaseFilingEnvelope EFileTexasCaseFilingEnvelope { get; set; } = null; // not null in the db

        [TrimmedValueMaxLength(EFileTexasCaseFilingEnvelopeServiceContactMap.NameMaxLength)]
        [CanBeNull]
        public virtual string FirstName { get; set; }
        [TrimmedValueMaxLength(EFileTexasCaseFilingEnvelopeServiceContactMap.NameMaxLength)]
        [CanBeNull]
		public virtual string LastName { get; set; }
        [TrimmedValueMaxLength(EFileTexasCaseFilingEnvelopeServiceContactMap.EmailMaxLength)]
        [NaturalKey]
        [CanBeNull]
		public virtual string Email { get; set; }
	}
}