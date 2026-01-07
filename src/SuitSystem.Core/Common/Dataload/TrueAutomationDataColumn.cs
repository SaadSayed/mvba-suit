using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public static class TrueAutomationDataColumn
	{
		public static class FieldNames
		{
			public static readonly string AccountNumber = "AccountNumber";
			public static readonly string PropertyType = "PropertyType";
			public static readonly string GeoNumber = "GeoNumber";
			public static readonly string OwnerId = "OwnerId";
			public static readonly string Name1 = "Name1";
			public static readonly string Name2 = "Name2";
			public static readonly string Address1 = "Address1";
			public static readonly string Address2 = "Address2";
			public static readonly string City = "City";
			public static readonly string State = "State";
			public static readonly string Zip = "Zip";
			public static readonly string Country = "Country";
			public static readonly string Undelivered = "Undelivered";
			public static readonly string Desc1 = "Desc1";
			public static readonly string Desc2 = "Desc2";
			public static readonly string Desc3 = "Desc3";
			public static readonly string Desc4 = "Desc4";
			public static readonly string FreezeYear = "FreezeYear";
			public static readonly string FreezeCeiling = "FreezeCeiling";
			public static readonly string BillId = "BillId";
			public static readonly string JurisNum = "JurisNum";
			public static readonly string SubjurisdictionCode = "SubjurisdictionCode";
			public static readonly string TaxYear = "TaxYear";
			public static readonly string StatementNum = "StatementNum";
			public static readonly string AssessedValue = "AssessedValue";
			public static readonly string TaxableValue = "TaxableValue";
			public static readonly string EffectiveDate = "EffectiveDate";
			public static readonly string TaxMO = "TaxMO";
			public static readonly string TaxIS = "TaxIS";
			public static readonly string TaxDueMO = "TaxDueMO";
			public static readonly string TaxDueIS = "TaxDueIS";
			public static readonly string SuitTest = "SuitTest";
			public static readonly string Cause = "Cause";
			public static readonly string BankruptNum = "BankruptNum";
			public static readonly string JudgmentDate = "JudgmentDate";
			public static readonly string JudgmentFrom = "JudgmentFrom";
			public static readonly string JudgmentTo = "JudgmentTo";
			public static readonly string MortgageLender = "MortgageLender";
			public static readonly string MortgageAccount = "MortgageAccount";
			public static readonly string DeferralDate = "DeferralDate";
			public static readonly string DeferralEnd = "DeferralEnd";
			public static readonly string MhLienDate = "MhLienDate";
			public static readonly string MhLienRelease = "MhLienRelease";
			public static readonly string PayType = "PayType";
			public static readonly string BillType = "BillType";
			public static readonly string Pay1Due = "Pay1Due";
			public static readonly string Pay1DueDate = "Pay1DueDate";
			public static readonly string Pay2Due = "Pay2Due";
			public static readonly string Pay2DueDate = "Pay2DueDate";
			public static readonly string Pay3Due = "Pay3Due";
			public static readonly string Pay3DueDate = "Pay3DueDate";
			public static readonly string Pay4Due = "Pay4Due";
			public static readonly string Pay4DueDate = "Pay4DueDate";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}

		static TrueAutomationDataColumn()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.AccountNumber, "I-PROP-ID", 12, DataColumnContentType.Int, 1, 0),
				new FileColumnDefinition(FieldNames.PropertyType, "PROP-TYPE", 5, DataColumnContentType.String, 13, 1),
				new FileColumnDefinition(FieldNames.GeoNumber, "I-GEO-NUMBER", 50, DataColumnContentType.String, 18, 2),
				new FileColumnDefinition(FieldNames.OwnerId, "I-OWNER-ID", 12, DataColumnContentType.Int, 68, 3),
				new FileColumnDefinition(FieldNames.Name1, "I-NAME", 70, DataColumnContentType.String, 80, 4),
				new FileColumnDefinition(FieldNames.Name2, "I-ADDR1", 60, DataColumnContentType.String, 150, 5),
				new FileColumnDefinition(FieldNames.Address1, "I-ADDR2", 60, DataColumnContentType.String, 210, 6),
				new FileColumnDefinition(FieldNames.Address2, "I-ADDR3", 60, DataColumnContentType.String, 270, 7),
				new FileColumnDefinition(FieldNames.City, "I-CITY", 50, DataColumnContentType.String, 330, 8),
				new FileColumnDefinition(FieldNames.State, "I-STATE", 50, DataColumnContentType.String, 380, 9),
				new FileColumnDefinition(FieldNames.Zip, "I-ZIP", 50, DataColumnContentType.String, 430, 10),
				new FileColumnDefinition(FieldNames.Country, "I-COUNTRY", 5, DataColumnContentType.String, 480, 11),
				new FileColumnDefinition(FieldNames.Undelivered, "I-UNDELIVER-FLAG", 1, DataColumnContentType.String, 485, 12),
				new FileColumnDefinition(FieldNames.Desc1, "I-DESC1", 75, DataColumnContentType.String, 486, 13),
				new FileColumnDefinition(FieldNames.Desc2, "I-DESC2", 75, DataColumnContentType.String, 561, 14),
				new FileColumnDefinition(FieldNames.Desc3, "I-DESC3", 75, DataColumnContentType.String, 636, 15),
				new FileColumnDefinition(FieldNames.Desc4, "I-DESC4", 30, DataColumnContentType.String, 711, 16),
				new FileColumnDefinition(FieldNames.FreezeYear, "I-FREEZE-YEAR", 4, DataColumnContentType.YearOrZeroes, 741, 17),
				new FileColumnDefinition(FieldNames.FreezeCeiling, "I-FREEZE-CEILING", 16, DataColumnContentType.Int, 745, 18),
				new FileColumnDefinition(FieldNames.BillId, "BILL-ID", 12, DataColumnContentType.Int, 761, 19),
				new FileColumnDefinition(FieldNames.JurisNum, "I-JURIS-NUM", 12, DataColumnContentType.Int, 773, 20),
				new FileColumnDefinition(FieldNames.SubjurisdictionCode, "I-JURIS", 5, DataColumnContentType.String, 785, 21),
				new FileColumnDefinition(FieldNames.TaxYear, "I-YEAR", 4, DataColumnContentType.Year, 790, 22),
				new FileColumnDefinition(FieldNames.StatementNum, "I-STATEMENT-NUM", 12, DataColumnContentType.Int, 794, 23),
				new FileColumnDefinition(FieldNames.AssessedValue, "I-ASSESSED-VALUE", 15, DataColumnContentType.Int, 806, 24),
				new FileColumnDefinition(FieldNames.TaxableValue, "I-TAXABLE-VALUE", 15, DataColumnContentType.Int, 821, 25),
				new FileColumnDefinition(FieldNames.EffectiveDate, "I-EFFECTIVE-DATE", 25, DataColumnContentType.OptionalDate_MMDDYYYY, 836, 26),
				new FileColumnDefinition(FieldNames.TaxMO, "I-TAX-MO", 16, DataColumnContentType.Decimal, 861, 27),
				new FileColumnDefinition(FieldNames.TaxIS, "I-TAX-IS", 16, DataColumnContentType.Decimal, 877, 28),
				new FileColumnDefinition(FieldNames.TaxDueMO, "I-TAX-DUE-MO", 16, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 893, 29),
				new FileColumnDefinition(FieldNames.TaxDueIS, "I-TAX-DUE-IS", 16, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 909, 30),
				new FileColumnDefinition(FieldNames.SuitTest, "SUIT-TEST", 10, DataColumnContentType.String, 925, 31),
				new FileColumnDefinition(FieldNames.Cause, "I-CAUSE", 50, DataColumnContentType.String, 935, 33),
				new FileColumnDefinition(FieldNames.BankruptNum, "I-BANKRUPT-NO", 50, DataColumnContentType.String, 985, 34),
				new FileColumnDefinition(FieldNames.JudgmentDate, "I-JUDGMENT-DATE", 25, DataColumnContentType.OptionalDate_MMDDYYYY, 1035, 35),
				new FileColumnDefinition(FieldNames.JudgmentFrom, "I-JUDG-FROM", 4, DataColumnContentType.YearOrZeroes, 1060, 36),
				new FileColumnDefinition(FieldNames.JudgmentTo, "I-JUDG-TO", 4, DataColumnContentType.YearOrZeroes, 1064, 37),
				new FileColumnDefinition(FieldNames.MortgageLender, "I-MORTGAGE-LENDER", 70, DataColumnContentType.String, 1068, 38),
				new FileColumnDefinition(FieldNames.MortgageAccount, "I-MORTGAGE-ACCT", 50, DataColumnContentType.String, 1138, 39),
				new FileColumnDefinition(FieldNames.DeferralDate, "I-DEFERRAL-DATE", 25, DataColumnContentType.OptionalDate_MMDDYYYY, 1188, 40),
				new FileColumnDefinition(FieldNames.DeferralEnd, "I-DEFERRAL-END", 25, DataColumnContentType.OptionalDate_MMDDYYYY, 1213, 41),
				new FileColumnDefinition(FieldNames.MhLienDate, "I-MH-LIENDATE", 25, DataColumnContentType.OptionalDate_MMDDYYYY, 1238, 42),
				new FileColumnDefinition(FieldNames.MhLienRelease, "I-MH-LIENRELEASE", 25, DataColumnContentType.OptionalDate_MMDDYYYY, 1263, 43),
				new FileColumnDefinition(FieldNames.PayType, "PAY-TYPE", 1, DataColumnContentType.Char, 1288, 44),
				new FileColumnDefinition(FieldNames.BillType, "BILL-TYPE", 5, DataColumnContentType.String, 1289, 45),
				new FileColumnDefinition(FieldNames.Pay1Due, "PAY-1-DUE", 16, DataColumnContentType.Decimal, 1294, 46),
				new FileColumnDefinition(FieldNames.Pay1DueDate, "PAY-1-DUEDATE", 25, DataColumnContentType.OptionalDate_MMDDYYYY, 1310, 47),
				new FileColumnDefinition(FieldNames.Pay2Due, "PAY-2-DUE", 16, DataColumnContentType.Decimal, 1335, 48),
				new FileColumnDefinition(FieldNames.Pay2DueDate, "PAY-2-DUEDATE", 25, DataColumnContentType.OptionalDate_MMDDYYYY, 1351, 49),
				new FileColumnDefinition(FieldNames.Pay3Due, "PAY-3-DUE", 16, DataColumnContentType.Decimal, 1376, 50),
				new FileColumnDefinition(FieldNames.Pay3DueDate, "PAY-3-DUEDATE", 25, DataColumnContentType.OptionalDate_MMDDYYYY, 1392, 51),
				new FileColumnDefinition(FieldNames.Pay4Due, "PAY-4-DUE", 16, DataColumnContentType.Decimal, 1417, 52),
				new FileColumnDefinition(FieldNames.Pay4DueDate, "PAY-4-DUEDATE", 25, DataColumnContentType.OptionalDate_MMDDYYYY, 1433, 53),
			};
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			_fields = dict;
		}
		
		private static readonly Dictionary<string, FileColumnDefinition> _fields;

		public static bool IsEndOfLineIndex(int index)
		{
			return index == GetField(FieldNames.EndOfLine).ZeroBasedStartingColumn;
		}

		public static FileColumnDefinition GetField(string key)
		{
			return _fields[key];
		}

		public static Notification VerifyColumns(DataloadFileLine line)
		{
			if (!IsEndOfLineIndex(line.Length))
			{
				return Notification.ErrorFor("Line " + line.LineNumber + " has " + line.Length + " characters but should have " + GetField(FieldNames.EndOfLine).ZeroBasedStartingColumn + " characters: " + line.OriginalString);
            }
			return line.VerifyColumns(_fields.Values);
		}
	}
}