using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Case Fee")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class CaseFee : DomainEntity<CaseFee>, IDisplayOrder, ICanSetCase
	{
		public virtual decimal Amount { get; set; }

		[NaturalKey]
		[TrimmedValueMaxLength(CaseFeeMap.DescriptionMaxLength)]
        [CanBeNull]
		public virtual string Description { get; set; }
		public virtual bool Paid { get; set; }

        [CanBeNull]
		[TrimmedValueMaxLength(CaseFeeMap.PayeeMaxLength)]
		public virtual string Payee { get; set; }

        [NotNull]
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual SuitCaseFeeType Type { get; set; } = null; // not null in the db

        // [NotNull]
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Case Case { get; set; } = null; // not null in the db

		public virtual int DisplayOrderNumber { get; set; }
	}
}