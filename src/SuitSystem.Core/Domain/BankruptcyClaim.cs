using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class BankruptcyClaim : DomainEntity<BankruptcyClaim>
    {
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyCaseEvent BankruptcyCaseEvent { get; set; } = null; // not null in the db
		[NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyPropertyAccount BankruptcyPropertyAccount { get; set; } = null; // not null in the db
		public virtual decimal BaseTax { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Claimant Claimant { get; set; } = null; // not null in the db
        [TrimmedValueMaxLength(BankruptcyClaimMap.EstimatedYearsMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual string EstimatedYears { get; set; } = ""; // not null in the db
		public virtual decimal TotalDue { get; set; }
        [TrimmedValueMaxLength(BankruptcyClaimMap.YearsDueMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string YearsDue { get; set; } = null; // not null in the db
    }
}