using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Penalty and Interest Rate")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class PenaltyAndInterestRate : DomainEntity<PenaltyAndInterestRate>
	{
		[RequiresNonNullValueForPersistence]
		[NaturalKey]
        public virtual int EffectiveTaxYear { get; set; }

        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual InterestCalcType InterestCalcType { get; set; } = null; // not null in the db
        [RequiresNonNullValueForPersistence]
        [NaturalKey]
        [TrimmedValueMaxLength(PenaltyAndInterestRateMap.NameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db
		public virtual decimal NewInterestMonthlyRate { get; set; }
		public virtual decimal OldInterestMonthlyRate { get; set; }
		public virtual decimal PenaltyMaxRate { get; set; }
		public virtual decimal PenaltyMonthlyRate { get; set; }
		public virtual decimal PenaltyRateOffset { get; set; }
		public virtual bool CalculateFees { get; set; }
	}
}