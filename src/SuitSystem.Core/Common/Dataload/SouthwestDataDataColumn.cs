using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public static class SouthwestDataDataColumn
	{
		
		private static readonly Dictionary<string, FileColumnDefinition> _fields;
		public static class FieldNames
		{
			public static readonly string TaxYear = "TaxYear";
			public static readonly string AccountNumber = "AccountNumber";
			public static readonly string SubjurisdictionCode = "SubjurisdictionCode";
			public static readonly string GeoNumber = "GeoNumber";
			public static readonly string OwnerId = "OwnerId";
			public static readonly string OwnerName = "OwnerName";
			public static readonly string OwnerInCareOf = "OwnerInCareOf";
			public static readonly string OwnerAddressLine1 = "OwnerAddressLine1";
			public static readonly string OwnerAddressLine2 = "OwnerAddressLine2";
			public static readonly string OwnerAddressLine3 = "OwnerAddressLine3";
			public static readonly string OwnerCity = "OwnerCity";
			public static readonly string OwnerState = "OwnerState";
			public static readonly string OwnerZip = "OwnerZip";
			public static readonly string OwnerInterest = "OwnerInterest";
			public static readonly string Legal = "Legal";
			public static readonly string StatementNum = "StatementNum";
			public static readonly string PaymentPlan = "PaymentPlan";
			public static readonly string ExemptAssessed = "ExemptAssessed";
			public static readonly string TaxableAssessed = "TaxableAssessed";
			public static readonly string MoRate = "MoRate";
			public static readonly string IsRate = "IsRate";
			public static readonly string TaxRate = "TaxRate";
			public static readonly string AmountDue = "AmountDue";
			public static readonly string Paid = "Paid";
			public static readonly string IsNsf = "IsNsf";
			public static readonly string IsWarrant = "IsWarrant";
			public static readonly string WarrantDate = "WarrantDate";
			public static readonly string IsInstall = "IsInstall";
			public static readonly string IsQuarterPay = "IsQuarterPay";
			public static readonly string IsSplit = "IsSplit";
			public static readonly string IsBankrupt = "IsBankrupt";
			public static readonly string BankruptNum = "BankruptNum";
			public static readonly string BankruptDateStart = "BankruptDateStart";
			public static readonly string BankruptDateEnd = "BankruptDateEnd";
			public static readonly string IsDefer = "IsDefer";
			public static readonly string DeferDateStart = "DeferDateStart";
			public static readonly string DeferDateEnd = "DeferDateEnd";
			public static readonly string IsSuit = "IsSuit";
			public static readonly string SuitNum = "SuitNum";
			public static readonly string SuitFileDate = "SuitFileDate";
			public static readonly string SuitJudgmentDate = "SuitJudgmentDate";
			public static readonly string ReturnMailCode = "ReturnMailCode";
			public static readonly string SitusStreet = "SitusStreet";
			public static readonly string SitusDir = "SitusDir";
			public static readonly string SitusNum = "SitusNum";
			public static readonly string SitusSuffix = "SitusSuffix";
			public static readonly string SitusSuffix2 = "SitusSuffix2";
			public static readonly string SitusUnitInd = "SitusUnitInd";
			public static readonly string SitusUnitNum = "SitusUnitNum";
			public static readonly string SitusZip = "SitusZip";
			public static readonly string LateCode = "LateCode";
			public static readonly string LateFee = "LateFee";
			public static readonly string LatePaid = "LatePaid";
			public static readonly string IsPersonal = "IsPersonal";
			public static readonly string DelinquencyDate = "DelinquencyDate";
			public static readonly string IsInterestOnly = "IsInterestOnly";
			public static readonly string ContractDate = "ContractDate";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}
		
		[SuppressMessage("ReSharper", "StringLiteralTypo")]
		static SouthwestDataDataColumn()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.TaxYear, "yr", 5, DataColumnContentType.Int, 0),
				new FileColumnDefinition(FieldNames.AccountNumber, "id", 25, DataColumnContentType.String, 1),
				new FileColumnDefinition(FieldNames.SubjurisdictionCode, "code", 10, DataColumnContentType.String, 2),
				new FileColumnDefinition(FieldNames.GeoNumber, "geoid", 25, DataColumnContentType.String, 3),
				new FileColumnDefinition(FieldNames.OwnerId, "ownerid", 25, DataColumnContentType.String, 4),
				new FileColumnDefinition(FieldNames.OwnerName, "owner_name", 50, DataColumnContentType.String, 5),
				new FileColumnDefinition(FieldNames.OwnerInCareOf, "owner_incareof", 50, DataColumnContentType.String, 6),
				new FileColumnDefinition(FieldNames.OwnerAddressLine1, "owner_line1", 50, DataColumnContentType.String, 7),
				new FileColumnDefinition(FieldNames.OwnerAddressLine2, "owner_line2", 50, DataColumnContentType.String, 8),
				new FileColumnDefinition(FieldNames.OwnerAddressLine3, "owner_line3", 50, DataColumnContentType.String, 9),
				new FileColumnDefinition(FieldNames.OwnerCity, "owner_city", 50, DataColumnContentType.String, 10),
				new FileColumnDefinition(FieldNames.OwnerState, "owner_state", 2, DataColumnContentType.String, 11),
				new FileColumnDefinition(FieldNames.OwnerZip, "owner_zip", 10, DataColumnContentType.String, 12),
				new FileColumnDefinition(FieldNames.OwnerInterest, "owner_interest", 10, DataColumnContentType.DecimalWithDot, 13),
				new FileColumnDefinition(FieldNames.Legal, "legal", 256, DataColumnContentType.String, 14),
				new FileColumnDefinition(FieldNames.StatementNum, "stmtnum", 10, DataColumnContentType.Int, 15),
				new FileColumnDefinition(FieldNames.PaymentPlan, "payplan", 1, DataColumnContentType.String, 16),
				new FileColumnDefinition(FieldNames.ExemptAssessed, "examt", 10, DataColumnContentType.Int, 17),
				new FileColumnDefinition(FieldNames.TaxableAssessed, "txbl", 10, DataColumnContentType.Int, 18),
				new FileColumnDefinition(FieldNames.MoRate, "morate", 10, DataColumnContentType.DecimalWithDot, 19),
				new FileColumnDefinition(FieldNames.IsRate, "israte", 10, DataColumnContentType.DecimalWithDot, 20),
				new FileColumnDefinition(FieldNames.TaxRate, "rate", 10, DataColumnContentType.DecimalWithDot, 21),
				new FileColumnDefinition(FieldNames.AmountDue, "tax", 12, DataColumnContentType.DecimalWithDot, 22),
				new FileColumnDefinition(FieldNames.Paid, "paid", 12, DataColumnContentType.OptionallyNegativeDecimalWithDot, 23),
				new FileColumnDefinition(FieldNames.IsNsf, "isnsf", 5, DataColumnContentType.TrueFalse, 24),
				new FileColumnDefinition(FieldNames.IsWarrant, "iswarrant", 5, DataColumnContentType.TrueFalse, 25),
				new FileColumnDefinition(FieldNames.WarrantDate, "warrantdt", 10, DataColumnContentType.SlashDelimitedDate, 26),
				new FileColumnDefinition(FieldNames.IsInstall, "isinstall", 5, DataColumnContentType.TrueFalse, 27),
				new FileColumnDefinition(FieldNames.IsQuarterPay, "isquarter", 5, DataColumnContentType.TrueFalse, 28),
				new FileColumnDefinition(FieldNames.IsSplit, "issplit", 5, DataColumnContentType.TrueFalse, 29),
				new FileColumnDefinition(FieldNames.IsBankrupt, "isbankrupt", 5, DataColumnContentType.TrueFalse, 30),
				new FileColumnDefinition(FieldNames.BankruptNum, "bankruptnum", 50, DataColumnContentType.String, 31),
				new FileColumnDefinition(FieldNames.BankruptDateStart, "bankruptdtstart", 10, DataColumnContentType.SlashDelimitedDate, 32),
				new FileColumnDefinition(FieldNames.BankruptDateEnd, "bankruptdtend", 10, DataColumnContentType.SlashDelimitedDate, 33),
				new FileColumnDefinition(FieldNames.IsDefer, "isdefer", 5, DataColumnContentType.TrueFalse, 34),
				new FileColumnDefinition(FieldNames.DeferDateStart, "defdtstart", 10, DataColumnContentType.SlashDelimitedDate, 35),
				new FileColumnDefinition(FieldNames.DeferDateEnd, "defdtend", 10, DataColumnContentType.SlashDelimitedDate, 36),
				new FileColumnDefinition(FieldNames.IsSuit, "issuit", 5, DataColumnContentType.TrueFalse, 37),
				new FileColumnDefinition(FieldNames.SuitNum, "suitnum", 50, DataColumnContentType.String, 38),
				new FileColumnDefinition(FieldNames.SuitFileDate, "suitfiledt", 10, DataColumnContentType.SlashDelimitedDate, 39),
				new FileColumnDefinition(FieldNames.SuitJudgmentDate, "suitjdgdt", 10, DataColumnContentType.SlashDelimitedDate, 40),
				new FileColumnDefinition(FieldNames.ReturnMailCode, "returnmailcd", 10, DataColumnContentType.String, 41),
				new FileColumnDefinition(FieldNames.SitusStreet, "situsstreet", 50, DataColumnContentType.String, 42),
				new FileColumnDefinition(FieldNames.SitusDir, "situsdir", 2, DataColumnContentType.String, 43),
				new FileColumnDefinition(FieldNames.SitusNum, "situsnum", 10, DataColumnContentType.Int, 44),
				new FileColumnDefinition(FieldNames.SitusSuffix, "situssfx", 10, DataColumnContentType.String, 45),
				new FileColumnDefinition(FieldNames.SitusSuffix2, "situssfx2", 10, DataColumnContentType.String, 46),
				new FileColumnDefinition(FieldNames.SitusUnitInd, "situsunitind", 10, DataColumnContentType.String, 47),
				new FileColumnDefinition(FieldNames.SitusUnitNum, "situsunitnum", 10, DataColumnContentType.String, 48),
				new FileColumnDefinition(FieldNames.SitusZip, "situszip", 10, DataColumnContentType.String, 49),
				new FileColumnDefinition(FieldNames.LateCode, "latecd", 10, DataColumnContentType.String, 50),
				new FileColumnDefinition(FieldNames.LateFee, "latefee", 12, DataColumnContentType.DecimalWithDot, 51),
				new FileColumnDefinition(FieldNames.LatePaid, "latepaid", 12, DataColumnContentType.DecimalWithDot, 52),
				new FileColumnDefinition(FieldNames.IsPersonal, "ispersonal", 5, DataColumnContentType.TrueFalse, 53),
				new FileColumnDefinition(FieldNames.DelinquencyDate, "pidt", 10, DataColumnContentType.SlashDelimitedDate, 54),
				new FileColumnDefinition(FieldNames.IsInterestOnly, "isinterestonly", 5, DataColumnContentType.TrueFalse, 55),
				new FileColumnDefinition(FieldNames.ContractDate, "contractdt", 10, DataColumnContentType.SlashDelimitedDate, 56),
			};
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			_fields = dict;
		}

		public static SubType GetSubType(string line)
		{
			var columnHeadingsInOrder = GetAll().OrderBy(x=>x.ZeroBasedFieldNumber).Select(x=>x.TheirFieldName).ToList();
			if (line.Equals(string.Join("|", columnHeadingsInOrder)))
			{
				return SubType.PipeDelimited;
			}

			if (line.Equals(string.Join(",", columnHeadingsInOrder)))
			{
				return SubType.Csv;
			}
			return SubType.Unknown;
		}
		
		public enum SubType
		{
			Unknown = 0,
			PipeDelimited = 10,
			Csv = 20
		}

		public static FileColumnDefinition GetField(SubType subType, string key)
		{
			return _fields[key];
		}

		public static Notification VerifyColumns(DataloadFileLine line)
		{
			return line.VerifyColumns(_fields.Values);
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public static IEnumerable<FileColumnDefinition> GetAll()
		{
			return _fields.Values.Where(x=>x.Key != FieldNames.EndOfLine);
		}
	}
}