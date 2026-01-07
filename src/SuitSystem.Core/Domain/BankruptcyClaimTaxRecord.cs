using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class BankruptcyClaimTaxRecord : DomainEntity<BankruptcyClaimTaxRecord>, IBankruptcyTaxRecord, ICanSetBankruptcyPropertyAccount
    // ReSharper restore ClassWithVirtualMembersNeverInherited.Global
    {
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyClaimType ClaimType { get; set; } = null; // not null in the db

		public virtual decimal TotalDue { get; set; }
		public virtual bool IsEstimate { get; set; }
		public virtual decimal BaseTax { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual decimal CollectionFee { get; set; } // not stored
        public virtual DateTime DueDate { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual decimal InterestDue { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual decimal InterestSinkingTax { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual decimal MaintenanceOperationsTax { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual decimal NextTotalDue { get; set; } // not stored
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual decimal PenaltyDue { get; set; }
		public virtual decimal CurrentTotalDue => TotalDue; // not stored
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Subjurisdiction Subjurisdiction { get; set; } = null; // not null in the db
        public virtual decimal SuitFee { get; set; } // not stored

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