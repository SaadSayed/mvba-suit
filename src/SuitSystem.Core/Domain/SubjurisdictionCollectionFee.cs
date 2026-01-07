using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class SubjurisdictionCollectionFee : DomainEntity<SubjurisdictionCollectionFee>, ICanSetSubjurisdiction
	{
		public virtual decimal CollectionFeeRate { get; set; }
		[NaturalKey]
		public virtual int EffectiveYear { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Subjurisdiction Subjurisdiction { get; set; } = null; // not null in the db
    }
}