using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class NonMvbaClientTract : DomainEntity<NonMvbaClientTract>, ICanSetTract
    {
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Party Party { get; set; } = null;  // not null in the db
		[TrimmedValueMaxLength(NonMvbaClientTractMap.TaxYearMaxLength)]
        [CanBeNull]
		public virtual string TaxYear { get; set; }
		public virtual decimal? TotalDue { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Tract Tract { get; set; } = null; // not null in the db
		public virtual bool AmountNotProvided { get; set; }
		public virtual bool NoTaxesDue { get; set; }
	}
}