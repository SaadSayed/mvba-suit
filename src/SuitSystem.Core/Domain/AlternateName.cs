using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class AlternateName : DomainEntity<AlternateName>, ICanSetParticipant, IDisplayOrder
    {
        [NaturalKey]
        [TrimmedValueMaxLength(AlternateNameMap.NameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db

        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual AlternateNameType NameType { get; set; } = null; // not null in the db
        [NaturalKey]

        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Participant Participant { get; set; } = null; // not null in the db
		public virtual int DisplayOrderNumber { get; set; }
	}

	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
    public class AlternateBusinessName : DomainEntity<AlternateBusinessName>, ICanSetBankruptcyCase, IDisplayOrder
    {
        [NaturalKey]
        [TrimmedValueMaxLength(AlternateBusinessNameMap.NameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual AlternateBusinessNameType NameType { get; set; } = null; // not null in the db
		[NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyCase BankruptcyCase { get; set; } = null; // not null in the db
		public virtual int DisplayOrderNumber { get; set; }
	}
}