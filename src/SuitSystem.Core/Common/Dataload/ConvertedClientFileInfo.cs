using System.Collections.Generic;

using MvbaCore;

using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Core.Common.Dataload
{
	public class ConvertedClientFileInfo
	{
        public DataloadConversionStats DataloadConversionStats { get; } = new DataloadConversionStats();

        public string MapoutFileName { get; set; }
		public List<MissingCode> MissingCodes { get; } = new List<MissingCode>();
        public Notification Notification { get; } = new Notification();
        public decimal PercentBaseTaxGreaterThanOriginalTax { get; set; }
		public bool AdjustedTaxAmounts { get; set; }

		public class MissingCode
		{
			public MissingCode(string theirCode, int lineNumber, string accountNumber, MappingCodeType mappingCodeType)
			{
				TheirCode = theirCode;
				LineNumber = lineNumber;
				AccountNumber = accountNumber;
				CodeType = mappingCodeType;
			}

			public string TheirCode { get; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			// ReSharper disable once MemberCanBePrivate.Global
			public int LineNumber { get; }
			public string AccountNumber { get; }
			public MappingCodeType CodeType { get; }
		}
	}

	public class DataloadConversionStats
	{
		public decimal TotalBaseTaxNotWritten { get; set; }
		public int TotalRecordsNotWritten { get; set; }
		public int TotalRecordsDroppedForCreditBalance { get; set; }
		public decimal TotalTaxDroppedForCreditBalance { get; set; }
		public int TotalRecordsDroppedForUnmappedSubjurisdiction { get; set; }
		public int TotalRecordsWithZeroBaseTaxNotWritten { get; set; }
		public decimal TotalTaxDroppedForTaxYearOutOfRange { get; set; }
		public int TotalRecordsDroppedForYearOutOfRange { get; set; }
		public decimal TotalTaxDroppedForUnmappedSubjurisdiction { get; set; }
		public decimal TotalTaxWritten { get; set; }
		public decimal TotalTaxDueRead { get; set; }
		public int TotalRecordsRead { get; set; }
		public int TotalRecordsWritten { get; set; }
		public decimal TotalBppRead { get; set; }
		public decimal TotalBppWritten { get; set; }

		public IEnumerable<DataloadVerifyTotal> GetTotalsRecords()
		{
			var totals = new List<DataloadVerifyTotal>
			{
				new DataloadVerifyTotal
				{
					Label = "Total tax due read",
					Total = TotalTaxDueRead,
				},
				new DataloadVerifyTotal
				{
					Label = "Total Late Rendition read",
					Total = TotalBppRead,
				},
				new DataloadVerifyTotal
				{
					Label = "Total tax written",
					Total = TotalTaxWritten,
				},
				new DataloadVerifyTotal
				{
					Label = "Total Late Rendition written",
					Total = TotalBppWritten,
				},
				new DataloadVerifyTotal
				{
					Label = "Total tax dropped for tax year out of range",
					Total = TotalTaxDroppedForTaxYearOutOfRange,
				},
				new DataloadVerifyTotal
				{
					Label = "Total tax dropped for unmapped subjurisdiction",
					Total = TotalTaxDroppedForUnmappedSubjurisdiction,
				},
				new DataloadVerifyTotal
				{
					Label = "Total tax dropped for credit balance",
					Total = TotalTaxDroppedForCreditBalance,
				},
				new DataloadVerifyTotal
				{
					Label = "Total records read",
					Total = TotalRecordsRead,
					IsInt = true
				},
				new DataloadVerifyTotal
				{
					Label = "Total records written",
					Total = TotalRecordsWritten,
					IsInt = true
				},
				new DataloadVerifyTotal
				{
					Label = "Total records dropped for tax year out of range",
					Total = TotalRecordsDroppedForYearOutOfRange,
					IsInt = true
				},
				new DataloadVerifyTotal
				{
					Label = "Total records dropped for unmapped subjurisdiction",
					Total = TotalRecordsDroppedForUnmappedSubjurisdiction,
					IsInt = true
				},
				new DataloadVerifyTotal
				{
					Label = "Total records dropped for credit balance",
					Total = TotalRecordsDroppedForCreditBalance,
					IsInt = true
				},
			};
			return totals;
		}
	}

	public class DataloadVerifyTotal
	{
		public string Label { get; set; }
		public decimal Total { get; set; }
		public string TotalStr => Total.FormatAsDollarValue();
		public bool IsInt { get; set; }
	}

}