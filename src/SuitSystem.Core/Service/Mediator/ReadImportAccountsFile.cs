using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

using CsvHelper.Configuration;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class ReadImportAccountsFile : RequestHandler<ReadImportAccountsFile.Request, IEnumerable<ImportAccountFileRecord>>
	{
		private readonly IFileSystemService _fileSystemService;

		[System.Diagnostics.DebuggerStepThrough]
		public ReadImportAccountsFile(
			IFileSystemService fileSystemService)
		{
			_fileSystemService = fileSystemService;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IEnumerable<ImportAccountFileRecord>>
		{
			public string TdhcaFilePath { get; }

			public Request(string tdhcaFilePath)
			{
				TdhcaFilePath = tdhcaFilePath;
			}
		}

		protected override IEnumerable<ImportAccountFileRecord> Handle(Request request)
		{
			var records = ReadFrom(request.TdhcaFilePath);
			return records;
		}

		private IEnumerable<ImportAccountFileRecord> ReadFrom(string filePath)
		{
			using (var stream = _fileSystemService.OpenRead(filePath))
			{
				foreach (var item in ReadFrom(stream).Skip(1)) // skip the header row
				{
					yield return item;
				}
			}
		}

		private static IEnumerable<ImportAccountFileRecord> ReadFrom(Stream stream)
		{
			var csv = new CsvHelper.CsvReader(new StreamReader(new BufferedStream(stream, 4096)), new CsvConfiguration(CultureInfo.CurrentCulture){HasHeaderRecord = false, InjectionOptions = InjectionOptions.None });
			var columns = ImportAccountColumn.GetAll().ToArray();
			while (csv.Read())
			{
				var account = new ImportAccountFileRecord();
				foreach (var column in columns)
				{
					column.SetValue(account, csv.GetField(column.ColumnIndex));
				}

				yield return account;
			}
		}
	}

	public class ImportAccountColumn : NamedConstant<ImportAccountColumn>
	{
		public static readonly ImportAccountColumn AccountNumber = new ImportAccountColumn("account-number", "Account Number", 0, (x, v) => x.AccountNumber = v);
		public static readonly ImportAccountColumn GeoNumber = new ImportAccountColumn("geo-number", "Geo Number", 1, (x, v) => x.GeoNumber = v);
		public static readonly ImportAccountColumn Name1 = new ImportAccountColumn("name-1", "Name 1", 2, (x, v) => x.Name1 = v);
		public static readonly ImportAccountColumn Name2 = new ImportAccountColumn("name-2", "Name 2", 3, (x, v) => x.Name2 = v);
		public static readonly ImportAccountColumn Return = new ImportAccountColumn("return", "Return", 4, (x, v) => x.Return = v);
		public static readonly ImportAccountColumn FullAddress = new ImportAccountColumn("full-address", "Full Address", 5, (x, v) => x.FullAddress = v);
		public static readonly ImportAccountColumn CauseNumber = new ImportAccountColumn("cause-number", "Cause Number", 6, (x, v) => x.CauseNumber = v);
		public static readonly ImportAccountColumn DateFiled = new ImportAccountColumn("date-filed", "Date Filed", 7, (x, v) => x.DateFiled = v);
		public static readonly ImportAccountColumn JudgmentDate = new ImportAccountColumn("judgment-date", "Judgment Date", 8, (x, v) => x.JudgmentDate = v);
		public static readonly ImportAccountColumn BankruptcyNum = new ImportAccountColumn("bankruptcy-num", "Bankruptcy Num", 9, (x, v) => x.BankruptcyNum = v);
		public static readonly ImportAccountColumn HoldInd = new ImportAccountColumn("hold-ind", "Hold Ind", 10, (x, v) => x.HoldInd = v);
		public static readonly ImportAccountColumn BaseTax = new ImportAccountColumn("base-tax", "Base Tax", 11, (x, v) => x.BaseTax = v);
		public static readonly ImportAccountColumn YearsDue = new ImportAccountColumn("years-due", "Years Due", 12, (x, v) => x.YearsDue = v);
		public static readonly ImportAccountColumn OldestYearDue = new ImportAccountColumn("oldest-year-due", "Oldest Year Due", 13, (x, v) => x.OldestYearDue = v);
		public static readonly ImportAccountColumn NewestYearDue = new ImportAccountColumn("newest-year-due", "Newest Year Due", 14, (x, v) => x.NewestYearDue = v);
		public static readonly ImportAccountColumn Comments = new ImportAccountColumn("comments", "Comments", 15, (x, v) => x.Comments = v);
		public static readonly ImportAccountColumn OtherData = new ImportAccountColumn("other-data", "Other Data", 16, (x, v) => x.OtherData = v);

		private ImportAccountColumn(string key, string csvColumnHeader, int columnIndex, Action<ImportAccountFileRecord, string> setValue)
		{
			Add(key, this);
			CsvColumnHeader = csvColumnHeader;
			ColumnIndex = columnIndex;
			SetValue = setValue;
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string CsvColumnHeader { get; }
		public int ColumnIndex { get; }
		public Action<ImportAccountFileRecord, string> SetValue { get; }
	}

	public class ImportAccountFileRecord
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
	}
}