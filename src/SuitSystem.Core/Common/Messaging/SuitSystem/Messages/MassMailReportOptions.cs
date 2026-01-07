using System;
using System.Collections.Generic;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{
    [Serializable]
	public class MassMailReportOptions : IHaveCurrentAndPriorYearRequirements
	{
		public DateTime? CurrentDateTime { get; set; }
		[CanBeNull]
        public string ReportComments { get; set; }
		public string RunType { get; set; }
		public bool AggregateTaxDueByOwner { get; set; }
		public bool SpecificYearSelection { get; set; }
		public string PriorYearRequirement { get; set; }
		public int CurrentYear { get; set; }
		public string Returns { get; set; }
		public string AmountType { get; set; }
		public string AccountsWithNoAttorneyFees { get; set; }
		public string Bankruptcies { get; set; }
		public string Suits { get; set; }
		public string Judgments { get; set; }
		public string JurisdictionKey { get; set; }
		public string ZeroDueAccounts { get; set; }
		public List<MassMailPropertyAccount> PropertyAccounts { get; set; }
		public string CurrentYearRequirement { get; set; }

		[CanBeNull]
		public IList<string> HoldKeys { get; set; }

		public string NonDelinquent { get; set; }

		[CanBeNull]
		public IList<string> PropertyTypes { get; set; }

		public int? YearRangeFrom { get; set; }
		public int? YearRangeTo { get; set; }
		public string TaxRecordFilterType { get; set; }
		public decimal? AmountDueRangeFrom { get; set; }
		public decimal? AmountDueRangeTo { get; set; }
		public bool SelectSubjurisdictions { get; set; }
		public int? CannotOweAnyTaxesBefore { get; set; }
		public int? CannotOweAnyTaxesAfter { get; set; }
		public int? MostRecentTaxesMustBeAfter { get; set; }
		public int? RealPropertyTypeCannotOweAnyTaxesBefore { get; set; }
		public int? RealPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
		public int? PersonalPropertyTypeCannotOweAnyTaxesBefore { get; set; }
		public int? PersonalPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
		public int? OilPropertyTypeCannotOweAnyTaxesBefore { get; set; }
		public int? OilPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
		public int? OtherPropertyTypeCannotOweAnyTaxesBefore { get; set; }
		public int? OtherPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
		public int? UnknownPropertyTypeCannotOweAnyTaxesBefore { get; set; }
		public int? UnknownPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
		public int? MobileHomePropertyTypeCannotOweAnyTaxesBefore { get; set; }
		public int? MobileHomePropertyTypeMostRecentTaxesMustBeAfter { get; set; }

		[CanBeNull]
		public IList<string> SubjurisdictionKeys { get; set; }

		public int CalculationMonth { get; set; }
		public int CalculationYear { get; set; }
		public string InvalidNames { get; set; }
		
		public string QuarterPayType { get; set; }
		public string QuarterPays { get; set; }
		public string HalfPayType { get; set; }
		public string HalfPays { get; set; }
		public string InsolventTaxRecords { get; set; }
		public string CanceledTaxRecords { get; set; }
		public string PaidTaxRecords { get; set; }
		public string OutputDirectory { get; set; }
		[CanBeNull]
        public string BatchKey { get; set; }
		public string AlteringUserLoginName { get; set; }
		public DataLoadEvent DataLoadEvent { get; set; }
		[CanBeNull]
		public string RequireExcludeAccountsWithSelectedSubjurisdictions { get; set; }
		[CanBeNull]
		public IList<string> RequireExcludeAccountsSubjurisdictionKeys { get; set; }
        public string FileFormat { get; set; }
    }
}