using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Tax Record")]
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class TractTaxRecord : DomainEntity<TractTaxRecord>, ITaxRecord, ICanSetTractPropertyAccount, IConvertibleToTaxRecordDto
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
		private CalculatedAmounts _calculatedAmounts;
		BaseTaxType IConvertibleToTaxRecordDto.BaseTaxType => Subjurisdiction.Jurisdiction.BaseTaxType;
		public virtual CancelIndicatorType CancelIndicator { get; set; }
		[RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual DateTime? DelinquencyDate { get; set; }
		public virtual DateTime? DisplayDelinquencyDate { get; set; }
		public virtual PaidIndicatorType PaidIndicator { get; set; }
		string IConvertibleToTaxRecordDto.SubjurisdictionCode => Subjurisdiction.SubjurisdictionCode;
		public virtual RollbackIndicatorType RollbackIndicatorType { get; set; }
		decimal ITaxRecord.InterestDue => CalculatedAmounts.CurrentMonth.InterestDue;
		public virtual decimal InterestSinkingTax { get; set; }
		string IConvertibleToTaxRecordDto.JurisdictionCode => Subjurisdiction.Jurisdiction.JurisdictionCode;
		public virtual decimal MaintenanceOperationsTax { get; set; }
		decimal ITaxRecord.PenaltyDue => CalculatedAmounts.CurrentMonth.PenaltyDue;
		public virtual decimal BaseTax { get; set; }
		decimal ITaxRecord.CollectionFee => CalculatedAmounts.CurrentMonth.CollectionFee;
		decimal ITaxRecord.CurrentTotalDue => CalculatedAmounts.CurrentMonth.TotalDue;
		DateTime? ITaxRecord.DueDate => CalculatedAmounts.DueDate;
		public virtual string Key => Subjurisdiction.Key + "_" + TaxYear;

		public static string GetSubjurisdictionKeyFromTaxRecordKey(string key)
		{
			var idx = key.LastIndexOf('_');
			var subjurisdictionKey = key.Substring(0, idx);
			return subjurisdictionKey;
		}
		public static int GetTaxYearFromTaxRecordKey(string key)
		{
			var idx = key.LastIndexOf('_');
			var taxYear = int.Parse(key.Substring(idx + 1));
			return taxYear;
		}

		/// <summary>
		/// not stored
		/// </summary>
		public virtual CalculatedAmounts CalculatedAmounts => _calculatedAmounts ?? (_calculatedAmounts = new CalculatedAmounts());

		[NaturalKey]
		[RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual Subjurisdiction Subjurisdiction { get; set; }
		decimal ITaxRecord.SuitFee => CalculatedAmounts.CurrentMonth.SuitFee;

		[NaturalKey]
		[RequiresValueInRangeForPersistence(Constants.Years.MinDateYear, Constants.Years.MaxDateYear)]
		public virtual int TaxYear { get; set; }

		[NaturalKey]
        // [NotNull]
        [RequiresNonNullValueForPersistence]
        public virtual TractPropertyAccount TractPropertyAccount { get; set; }

		/// <summary>
		/// not stored
		/// </summary>
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual string EnterprisePropertyAccountId { get; set; }

		public virtual bool IsMobileHome { get; set; }
	}
}