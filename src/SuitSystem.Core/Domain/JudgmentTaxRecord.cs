using System;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Domain
{
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class JudgmentTaxRecord : DomainEntity<JudgmentTaxRecord>, ITaxRecord, ICanSetTractPropertyAccount, IConvertibleToTaxRecordDto
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
        [CanBeNull]
		private CalculatedAmounts _calculatedAmounts;
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual int DisplayOrderNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual decimal FeeDue { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual FeeType FeeSource { get; set; } = null; // not null in the db
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual decimal TotalDue { get; set; }
		public virtual DateTime? DueDate { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual decimal InterestDue { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual decimal InterestSinkingTax { get; set; }
		string IConvertibleToTaxRecordDto.JurisdictionCode => Subjurisdiction.Jurisdiction.JurisdictionCode;
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual decimal MaintenanceOperationsTax { get; set; }
        [CanBeNull]
		PaidIndicatorType IConvertibleToTaxRecordDto.PaidIndicator => GetTractTaxRecord().PaidIndicator;
        [CanBeNull]
		RollbackIndicatorType IConvertibleToTaxRecordDto.RollbackIndicatorType => GetTractTaxRecord().RollbackIndicatorType;
        [NotNull]
		string IConvertibleToTaxRecordDto.SubjurisdictionCode => Subjurisdiction.SubjurisdictionCode;
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual decimal PenaltyDue { get; set; }
		public virtual decimal BaseTax { get; set; }
        [CanBeNull]
		BaseTaxType IConvertibleToTaxRecordDto.BaseTaxType => Subjurisdiction.Jurisdiction.BaseTaxType;
        [CanBeNull]
		CancelIndicatorType IConvertibleToTaxRecordDto.CancelIndicator => GetTractTaxRecord().CancelIndicator;
		DateTime? IConvertibleToTaxRecordDto.DelinquencyDate => GetTractTaxRecord().DelinquencyDate;
		decimal ITaxRecord.CollectionFee
		{
			get
			{
				if (FeeSource == FeeType.CollectionFee || FeeSource == FeeType.EarlyCollectionFee)
				{
					return FeeDue;
				}
				return 0;
			}
		}
		decimal ITaxRecord.CurrentTotalDue => TotalDue;
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Subjurisdiction Subjurisdiction { get; set; } = null; // not null in the db
        [NotNull]
		public virtual string Key => Subjurisdiction.Key + "_" + TaxYear;
        [NotNull]
		public virtual CalculatedAmounts CalculatedAmounts
		{
			get
			{
				if (_calculatedAmounts is null)
				{
					var iTaxRecord = (ITaxRecord)this;
					_calculatedAmounts = new CalculatedAmounts
					                     {
						                     CurrentMonth =
						                     {
												 TotalDue = iTaxRecord.CurrentTotalDue,
												 InterestDue = iTaxRecord.InterestDue,
												 PenaltyDue = iTaxRecord.PenaltyDue,
							                     SuitFee = iTaxRecord.SuitFee,
							                     CollectionFee = iTaxRecord.CollectionFee
						                     }
					                     };
					if (DueDate.HasValue)
					{
						_calculatedAmounts.CurrentMonth.DueDate = DueDate.Value;
					}
				}
				return _calculatedAmounts;
			}
		}

		decimal ITaxRecord.SuitFee
		{
			get
			{
				if (FeeSource == FeeType.SuitFee)
				{
					return FeeDue;
				}
				return 0;
			}
		}


		[NaturalKey]
		[RequiresValueInRangeForPersistence(Constants.Years.MinDateYear, Constants.Years.MaxDateYear)]
		public virtual int TaxYear { get; set; }

        [NotNull]
		private TractTaxRecord GetTractTaxRecord()
		{
			return TractPropertyAccount.TractTaxRecords.Single(x => x.Subjurisdiction == Subjurisdiction && x.TaxYear == TaxYear);
		}

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual TractPropertyAccount TractPropertyAccount { get; set; } = null; // not null in the db
    }
}