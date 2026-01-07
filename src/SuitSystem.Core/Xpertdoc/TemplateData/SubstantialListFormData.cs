using System;

using JetBrains.Annotations;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class SubstantialListFormData
	{
        [CanBeNull]
		public string AmountRange { get; set; }
		public int CalculationMonth { get; set; }
		public int CalculationYear { get; set; }
		public string CalculationDate { get; set; }
		public string Exclude { get; set; }
        [CanBeNull]
		public string ExcludeAccounts { get; set; }
        [CanBeNull]
		public string ExcludeAccountsWith { get; set; }
        [CanBeNull]
		public string IncludeZeroDueAccounts { get; set; }
        [CanBeNull]
		public string IncludePropertyTypes { get; set; }
        [CanBeNull]
		public string Jurisdiction { get; set; }
		public string RequestedByUser { get; set; }
        [CanBeNull]
		public string SortBy { get; set; }
		public string Subjurisdictions { get; set; }
		public string DataLoadFileDate { get; set; }
		public string DataLoadFileName { get; set; }
		public string SearchAccountNumber { get; set; }
		public string SearchGeoNumber { get; set; }
		public string SearchName { get; set; }
		public bool HasSubjurisdictions => !Subjurisdictions.IsNullOrEmpty(true);
		public bool HasSearchAccountNumber => !SearchAccountNumber.IsNullOrEmpty(true);
		public bool HasSearchGeoNumber => !SearchGeoNumber.IsNullOrEmpty(true);
		public bool HasSearchName => !SearchName.IsNullOrEmpty(true);
		public bool HasExcludeAccounts => !ExcludeAccounts.IsNullOrEmpty(true);
		public bool HasExcludeAccountsWith => !ExcludeAccountsWith.IsNullOrEmpty(true);
		public bool HasIncludePropertyTypes => !IncludePropertyTypes.IsNullOrEmpty(true);
		public bool HasAmountRange => !AmountRange.IsNullOrEmpty(true);
		public bool HasSortBy => !SortBy.IsNullOrEmpty(true);
		public bool HasJurisdiction => !Jurisdiction.IsNullOrEmpty(true);
	}
}