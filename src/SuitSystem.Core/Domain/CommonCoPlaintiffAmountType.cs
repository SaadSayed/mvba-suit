using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Common Co-Plaintiff Amount Type")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class CommonCoPlaintiffAmountType : DomainEntity<CommonCoPlaintiffAmountType>, ICanBeInactive, ICanSetCommonCoPlaintiff
    {
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual string Description { get; set; } = ""; // not null in the db
		public virtual decimal Fee { get; set; }
		public virtual bool Inactive { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual CommonCoPlaintiff CommonCoPlaintiff { get; set; } = null; // not null in the db
    }
}