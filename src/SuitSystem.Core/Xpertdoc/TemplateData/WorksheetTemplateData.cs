using System;
using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Service;

using User = SuitSystem.Core.Domain.User;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class WorksheetTemplateData : IXpertdocTemplateData
	{
        public IList<WorkSheet> WorkSheets { get; set; } = new List<WorkSheet>();
        public string OutputPath { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
        public string Dataload { get; set; }
        public string DataloadDate { get; set; }
	}

	[Serializable]
	public class WorkSheet
	{
        public string AccountNumber { get; set; }
		public bool AddPageBreak { get; set; } = true;
        public string BankruptcyNumber { get; set; }
		public string CalculationMonth { get; set; }
		public string Comments { get; set; }
		public string DeedReference { get; set; }
		public string GeoNumber { get; set; }
		public bool HasHolds { get; set; }
		public bool HasJudgment { get; set; }
		public string HoldsInformation { get; set; }
		public DateTime? JudgmentDate { get; set; }
		public string JurisdictionName { get; set; }
		public string LegalDescription { get; set; }
		public string OwnerAddressLabel { get; set; }
		public IList<TaxRecordPage> Pages { get; set; } = new List<TaxRecordPage>();
        public string ReturnIndicator { get; set; }
		public string SitusAddress { get; set; }
		public string SuitNumber { get; set; }
		public decimal TotalAmountDue { get; set; }
		public int TotalPages { get; set; }
		public string UserInitials { get; set; }
		public DateTime WorkSheetDate { get; set; }
	}

	[Serializable]
	public class TaxRecordPage
	{
        public bool AddPageBreak { get; set; } = true;
        public bool IsFirstPage { get; set; }
		public int PageNumber { get; set; }
		public IList<string> Subjurisdictions { get; set; } = new List<string>();
        public IList<TaxRecordPageRow> TaxRecordItems { get; } = new List<TaxRecordPageRow>();
    }

	[Serializable]
	public class TaxRecordPageRow
	{
        public int TaxYear { get; set; }
		public IList<decimal?> Taxes { get; } = new List<decimal?>();
        public decimal Total { get; set; }
	}


	public class TaxRecordPager
	{
		// ReSharper disable once MemberCanBePrivate.Global
		public const string FillerSubjurisdictionName = "";
		// ReSharper disable once MemberCanBePrivate.Global
		public const int FirstPageLength = 5;
		// ReSharper disable once MemberCanBePrivate.Global
		public const int PageLength = 24;
		// ReSharper disable once MemberCanBePrivate.Global
		public const int SubjurisdictionSetSize = 9;

		private readonly Dictionary<string, CalculatedTaxRecordModel> _taxRecords;

		public TaxRecordPager(IEnumerable<CalculatedTaxRecordModel> taxRecords)
		{
			_taxRecords = taxRecords.ToDictionary(x => CreateKey(x.Subjurisdiction.ToNonNull().ContractSortName + " " + x.Subjurisdiction.ToNonNull().SubjurisdictionCode, x.TaxYear));
			PagedSubjurisdictionNames = _taxRecords.Values
				.Select(x => x.Subjurisdiction.ToNonNull().ContractSortName + " " + x.Subjurisdiction.ToNonNull().SubjurisdictionCode)
				.Distinct()
				.OrderBy(x => x)
				.InSetsOf(SubjurisdictionSetSize, true, FillerSubjurisdictionName)
				.ToList();
			PagedYears = _taxRecords.Values
				.Select(x => x.TaxYear)
				.Distinct()
				.OrderByDescending(x => x)
				.ToPageSets(FirstPageLength, PageLength)
				.ToList();
		}

		public bool HasMultipleSubjurisdictionNameSets => PagedSubjurisdictionNames.Count > 1;
		public bool HasMultipleYearSets => PagedYears.Count > 1;

		public CalculatedTaxRecordModel this[string subjurisdictionContractSortName, int year]
		{
			get
			{
				if (!_taxRecords.TryGetValue(CreateKey(subjurisdictionContractSortName, year), out var taxRecord))
				{
					taxRecord = new CalculatedTaxRecordModel();
				}
				return taxRecord;
			}
		}

		public List<List<string>> PagedSubjurisdictionNames { get; }
		public List<List<int>> PagedYears { get; }

		private static string CreateKey(string subjurisdictionContractSortName, int year)
		{
			return subjurisdictionContractSortName + "|" + year;
		}
	}

	public class WorksheetFormData
	{
		public User RequestedByUser { get; set; }
		public CalculationDate CalculationDate { get; set; }
	}
}