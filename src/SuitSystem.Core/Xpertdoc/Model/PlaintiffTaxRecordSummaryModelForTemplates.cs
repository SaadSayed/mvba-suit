using System;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class PlaintiffTaxRecordSummaryModelForTemplates
	{
		public NameAddressModelForTemplates Address { get; set; }
		public bool AllIntervenorsHaveTaxesDue { get; set; }
		public string Name { get; set; }
		public string TaxCollectorName { get; set; }
		public string TaxCollectorTitle { get; set; }
		public decimal? TotalAmountDue { get; set; }
		public decimal? TotalNextAmountDue { get; set; }
		public bool AmountNotProvided { get; set; }
		public bool NoTaxesDue { get; set; }
		public decimal TotalThirdMonthAmountDue { get; set; }
		public decimal TotalFourthMonthAmountDue { get; set; }
		public string YearsDue { get; set; }
	}
	[Serializable]
	public class IntervenorTaxRecordSummaryModelForTemplates
	{
		public NameAddressModelForTemplates Address { get; set; }
		public bool AllIntervenorsHaveTaxesDue { get; set; }
		public string Name { get; set; }
		public string TaxCollectorName { get; set; }
		public string TaxCollectorTitle { get; set; }
		public decimal? TotalAmountDue { get; set; }
		public decimal? TotalNextAmountDue { get; set; }
		public bool AmountNotProvided { get; set; }
		public bool NoTaxesDue { get; set; }
		public decimal TotalThirdMonthAmountDue { get; set; }
		public decimal TotalFourthMonthAmountDue { get; set; }
		public string YearsDue { get; set; }
	}
}