using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Optional Service")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class EFileTexasLeadDocumentOptionalService : DomainEntity<EFileTexasLeadDocumentOptionalService>
    {
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFileTexasDocument EFileTexasDocument { get; set; } = null; // not null in the db
		public virtual int? Multiplier { get; set; }
        [NaturalKey]
        [TrimmedValueMaxLength(EFileTexasLeadDocumentOptionalServiceMap.CodeMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Code { get; set; } = null;  // not null in the db
        [TrimmedValueMaxLength(EFileTexasLeadDocumentOptionalServiceMap.DescriptionMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Description { get; set; } = null; // not null in the db
    }
}