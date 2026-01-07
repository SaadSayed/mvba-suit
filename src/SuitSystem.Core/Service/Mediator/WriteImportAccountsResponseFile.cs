using System;
using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class WriteImportAccountsResponseFile : RequestHandler<WriteImportAccountsResponseFile.Request, string>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public WriteImportAccountsResponseFile(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<string>
		{
			public string OutputFilePath { get; }
			public IEnumerable<ImportAccountFileResponseRecord> Records { get; }

			public Request(string outputFilePath, IEnumerable<ImportAccountFileResponseRecord> records)
			{
				OutputFilePath = outputFilePath;
				Records = records;
			}
		}

		protected override string Handle(Request request)
		{
			var columnsInOrder = ImportAccountResponseColumn.GetAll().OrderBy(x => x.ColumnIndex).ToList();
			var columnHeaders = columnsInOrder.Select(x => x.CsvColumnHeader).ToArray();
			var records = request.Records.Select(x => new Record(columnsInOrder.Select(y => y.GetValue(x)).ToArray(),
				columnHeaders));

			_mediator.Send(new WriteRecordsToCsvFile.Request(records, request.OutputFilePath)).Wait();
			return request.OutputFilePath;
		}
	}

	public class ImportAccountResponseColumn : NamedConstant<ImportAccountResponseColumn>
	{
		public static readonly ImportAccountResponseColumn AccountNumber = new ImportAccountResponseColumn("account-number", "Account Number", 0, x => x.AccountNumber);
		public static readonly ImportAccountResponseColumn GeoNumber = new ImportAccountResponseColumn("geo-number", "Geo Number", 1, x => x.GeoNumber);
		public static readonly ImportAccountResponseColumn Name1 = new ImportAccountResponseColumn("name1", "Name1", 2, x => x.Name1);
		public static readonly ImportAccountResponseColumn Name2 = new ImportAccountResponseColumn("name2", "Name2", 3, x => x.Name2);
		public static readonly ImportAccountResponseColumn Return = new ImportAccountResponseColumn("return", "Return", 4, x => x.Return);
		public static readonly ImportAccountResponseColumn FullAddress = new ImportAccountResponseColumn("full-address", "Full Address", 5, x => x.FullAddress);
		public static readonly ImportAccountResponseColumn CauseNumber = new ImportAccountResponseColumn("cause-number", "Cause Number", 6, x => x.CauseNumber);
		public static readonly ImportAccountResponseColumn DateFiled = new ImportAccountResponseColumn("date-filed", "Date Filed", 7, x => x.DateFiled);
		public static readonly ImportAccountResponseColumn JudgmentDate = new ImportAccountResponseColumn("judgment-date", "Judgment Date", 8, x => x.JudgmentDate);
		public static readonly ImportAccountResponseColumn BankruptcyNum = new ImportAccountResponseColumn("bankruptcy-num", "Bankruptcy Num", 9, x => x.BankruptcyNum);
		public static readonly ImportAccountResponseColumn HoldInd = new ImportAccountResponseColumn("hold-ind", "Hold Ind", 10, x => x.HoldInd);
		public static readonly ImportAccountResponseColumn BaseTax = new ImportAccountResponseColumn("base-tax", "Base Tax", 11, x => x.BaseTax);
		public static readonly ImportAccountResponseColumn YearsDue = new ImportAccountResponseColumn("years-due", "Years Due", 12, x => x.YearsDue);
		public static readonly ImportAccountResponseColumn OldestYearDue = new ImportAccountResponseColumn("oldest-year-due", "Oldest Year Due", 13, x => x.OldestYearDue);
		public static readonly ImportAccountResponseColumn NewestYearDue = new ImportAccountResponseColumn("newest-year-due", "Newest Year Due", 14, x => x.NewestYearDue);
		public static readonly ImportAccountResponseColumn Comments = new ImportAccountResponseColumn("comments", "Comments", 15, x => x.Comments);
		public static readonly ImportAccountResponseColumn OtherData = new ImportAccountResponseColumn("other-data", "Other Data", 16, x => x.OtherData);

		public static readonly ImportAccountResponseColumn ImpactAccountNumber = new ImportAccountResponseColumn("impact-account-number", "Account Number Impact", 17, x => x.ImpactAccountNumber);
		public static readonly ImportAccountResponseColumn ImpactGeoNumber = new ImportAccountResponseColumn("impact-geo-number", "Geo Number Impact", 18, x => x.ImpactGeoNumber);
		public static readonly ImportAccountResponseColumn ImpactName1 = new ImportAccountResponseColumn("impact-name1", "Name Impact1", 19, x => x.ImpactName1);
		public static readonly ImportAccountResponseColumn ImpactName2 = new ImportAccountResponseColumn("impact-name2", "Name2 Impact", 20, x => x.ImpactName2);
		public static readonly ImportAccountResponseColumn ImpactReturn = new ImportAccountResponseColumn("impact-return", "Return Impact", 21, x => x.ImpactReturn);
		public static readonly ImportAccountResponseColumn ImpactFullAddress = new ImportAccountResponseColumn("impact-full-address", "Full Address Impact", 22, x => x.ImpactFullAddress);
		public static readonly ImportAccountResponseColumn ImpactCauseNumber = new ImportAccountResponseColumn("impact-cause-number", "Cause Number Impact", 23, x => x.ImpactCauseNumber);
		public static readonly ImportAccountResponseColumn ImpactDateFiled = new ImportAccountResponseColumn("impact-date-filed", "Date Filed Impact", 24, x => x.ImpactDateFiled);
		public static readonly ImportAccountResponseColumn ImpactJudgmentDate = new ImportAccountResponseColumn("impact-judgment-date", "Judgment Date Impact", 25, x => x.ImpactJudgmentDate);
		public static readonly ImportAccountResponseColumn ImpactBankruptcyNum = new ImportAccountResponseColumn("impact-bankruptcy-num", "Bankruptcy Num Impact", 26, x => x.ImpactBankruptcyNum);
		public static readonly ImportAccountResponseColumn ImpactHoldInd = new ImportAccountResponseColumn("impact-hold-ind", "Hold Ind Impact", 27, x => x.ImpactHoldInd);
		public static readonly ImportAccountResponseColumn ImpactBaseTax = new ImportAccountResponseColumn("impact-base-tax", "Base Tax Impact", 28, x => x.ImpactBaseTax);
		public static readonly ImportAccountResponseColumn ImpactYearsDue = new ImportAccountResponseColumn("impact-years-due", "Years Due Impact", 29, x => x.ImpactYearsDue);
		public static readonly ImportAccountResponseColumn ImpactOldestYearDue = new ImportAccountResponseColumn("impact-oldest-year-due", "Oldest Year Due Impact", 30, x => x.ImpactOldestYearDue);
		public static readonly ImportAccountResponseColumn ImpactNewestYearDue = new ImportAccountResponseColumn("impact-newest-year-due", "Newest Year Due Impact", 31, x => x.ImpactNewestYearDue);
		public static readonly ImportAccountResponseColumn ImpactComments = new ImportAccountResponseColumn("impact-comments", "Comments Impact", 32, x => x.ImpactComments);

		public static readonly ImportAccountResponseColumn Address1 = new ImportAccountResponseColumn("address1", "Address 1", 33, x => x.Address1);
		public static readonly ImportAccountResponseColumn Address2 = new ImportAccountResponseColumn("address2", "Address 2", 34, x => x.Address2);
		public static readonly ImportAccountResponseColumn City = new ImportAccountResponseColumn("city", "City", 35, x => x.City);
		public static readonly ImportAccountResponseColumn State = new ImportAccountResponseColumn("state", "State", 36, x => x.State);
		public static readonly ImportAccountResponseColumn ZipCode = new ImportAccountResponseColumn("zip-code", "ZipCode", 37, x => x.ZipCode);
		public static readonly ImportAccountResponseColumn ZipPlus = new ImportAccountResponseColumn("zip-plus", "ZipPlus", 38, x => x.ZipPlus);
		public static readonly ImportAccountResponseColumn SitusFullAddress = new ImportAccountResponseColumn("situs-full-address", "Situs Full Address", 39, x => x.SitusFullAddress);
		public static readonly ImportAccountResponseColumn LegalDescription = new ImportAccountResponseColumn("legal-description", "Legal Description", 40, x => x.LegalDescription);
		public static readonly ImportAccountResponseColumn TypeTax = new ImportAccountResponseColumn("type-tax", "Type Tax", 41, x => x.TypeTax);
		public static readonly ImportAccountResponseColumn CurrentTotalDue = new ImportAccountResponseColumn("current-total-due", "Current Total Due", 42, x => x.CurrentTotalDue);
		public static readonly ImportAccountResponseColumn NextTotalDue = new ImportAccountResponseColumn("next-total-due", "Next Total Due", 43, x => x.NextTotalDue);

		private ImportAccountResponseColumn(string key, string csvColumnHeader, int columnIndex, Func<ImportAccountFileResponseRecord, string> getValue)
		{
			Add(key, this);
			CsvColumnHeader = csvColumnHeader;
			ColumnIndex = columnIndex;
			GetValue = getValue;
		}

		public string CsvColumnHeader { get; }
		public int ColumnIndex { get; }
		public Func<ImportAccountFileResponseRecord, string> GetValue { get; }
	}

	public class ImportAccountFileResponseRecord
	{
		public string AccountNumber { get; set; }
		public string GeoNumber { get; set; }
		public string Name1 { get; set; }
		public string Name2 { get; set; }
		public string Return { get; set; }
		public string FullAddress { get; set; }
		public string CauseNumber { get; set; }
		public string DateFiled { get; set; }
		public string JudgmentDate { get; set; }
		public string BankruptcyNum { get; set; }
		public string HoldInd { get; set; }
		public string BaseTax { get; set; }
		public string YearsDue { get; set; }
		public string OldestYearDue { get; set; }
		public string NewestYearDue { get; set; }
		public string Comments { get; set; }
		public string OtherData { get; set; }

		public string ImpactAccountNumber { get; set; }
		public string ImpactGeoNumber { get; set; }
		public string ImpactName1 { get; set; }
		public string ImpactName2 { get; set; }
		public string ImpactReturn { get; set; }
		public string ImpactFullAddress { get; set; }
		public string ImpactCauseNumber { get; set; }
		public string ImpactDateFiled { get; set; }
		public string ImpactJudgmentDate { get; set; }
		public string ImpactBankruptcyNum { get; set; }
		public string ImpactHoldInd { get; set; }
		public string ImpactBaseTax { get; set; }
		public string ImpactYearsDue { get; set; }
		public string ImpactOldestYearDue { get; set; }
		public string ImpactNewestYearDue { get; set; }
		public string ImpactComments { get; set; }

		public string Address1 { get; set; }
		public string Address2 { get; set; }
		public string City { get; set; }
		public string State { get; set; }
		public string ZipCode { get; set; }
		public string ZipPlus { get; set; }
		public string SitusFullAddress { get; set; }
		public string LegalDescription { get; set; }
		public string TypeTax { get; set; }
		public string CurrentTotalDue { get; set; }
		public string NextTotalDue { get; set; }
	}
}