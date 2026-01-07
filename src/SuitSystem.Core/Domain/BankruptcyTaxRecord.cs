using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Bankruptcy Tax Record")]
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class BankruptcyTaxRecord : DomainEntity<BankruptcyTaxRecord>, IBankruptcyTaxRecord, ICanSetBankruptcyPropertyAccount
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
        [CanBeNull]
		public virtual CancelIndicatorType CancelIndicator { get; set; }
		[RequiresNonNullValueForPersistence]
		public virtual DateTime DelinquencyDate { get; set; }
        [CanBeNull]
        public virtual PaidIndicatorType PaidIndicator { get; set; }
		public virtual bool IsEstimate { get; set; }
		public virtual decimal BaseTax { get; set; }
		public virtual decimal CollectionFee { get; set; }
		public virtual decimal CurrentTotalDue { get; set; }
		public virtual DateTime DueDate { get; set; } 
		public virtual decimal InterestDue { get; set; }
		public virtual decimal InterestSinkingTax { get; set; }
		public virtual decimal MaintenanceOperationsTax { get; set; }
		public virtual decimal NextTotalDue { get; set; }
		public virtual decimal PenaltyDue { get; set; }

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Subjurisdiction Subjurisdiction { get; set; } = null; // not null in the db
        [NotNull]
		public virtual string Key => Subjurisdiction.Key + "_" + TaxYear;
		public virtual decimal SuitFee { get; set; }

		[NaturalKey]
		[RequiresValueInRangeForPersistence(Constants.Years.MinDateYear, Constants.Years.MaxDateYear)]
		public virtual int TaxYear { get; set; }

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyPropertyAccount BankruptcyPropertyAccount { get; set; } = null; // not null in the db
    }
}