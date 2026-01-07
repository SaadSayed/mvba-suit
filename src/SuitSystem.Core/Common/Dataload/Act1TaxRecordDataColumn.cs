using System.Collections.Generic;
using System.Linq;

using MvbaCore;

// ReSharper disable IdentifierTypo

namespace SuitSystem.Core.Common.Dataload
{
	public static class Act1TaxRecordDataColumn
	{
		public static class FieldNames
		{
			public static readonly string AccountNumber = "AccountNumber";
			public static readonly string TaxYear = "TaxYear";
			public static readonly string SubjurisdictionCode = "SubjurisdictionCode";
			public static readonly string Rtype = "Rtype";
			public static readonly string OwnerNumber = "OwnerNumber";
			public static readonly string ReceiptNumber = "ReceiptNumber";
			public static readonly string GrossValue = "GrossValue";
			public static readonly string Rroll = "Rroll";
			public static readonly string TaxableValue = "TaxableValue";
			public static readonly string Levy = "Levy";
			public static readonly string DiscountGranted = "DiscountGranted";
			public static readonly string FreezeYear = "FreezeYear";
			public static readonly string ExemptionsHomestead = "ExemptionsHomestead";
			public static readonly string ExemptionsOver65 = "ExemptionsOver65";
			public static readonly string ExemptionsVeteran = "ExemptionsVeteran";
			public static readonly string ExemptionsDisabled = "ExemptionsDisabled";
			public static readonly string DueDate = "DueDate";
			public static readonly string Date3307 = "Date3307";
			public static readonly string Date3308 = "Date3308";
			public static readonly string Date3348 = "Date3348";
			public static readonly string OmitFlag = "OmitFlag";
			public static readonly string PandIFlag = "PandIFlag";
			public static readonly string LevyPaid = "LevyPaid";
			public static readonly string Flag2525d = "Flag2525d";
			public static readonly string Date4208 = "Date4208";
			public static readonly string LienType = "LienType";
			public static readonly string SplitPayFlag = "SplitPayFlag";
			public static readonly string AgMarket = "AgMarket";
			public static readonly string AgUse = "AgUse";
			public static readonly string TimberMarket = "TimberMarket";
			public static readonly string TimberUse = "TimberUse";
			public static readonly string HsPaBeginDate = "HsPaBeginDate";
			public static readonly string DelayedOmitDate = "DelayedOmitDate";
			public static readonly string ValdtlSource = "ValdtlSource";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}

		private static readonly Dictionary<string, FileColumnDefinition> _fields;

		static Act1TaxRecordDataColumn()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.AccountNumber, "ACCOUNT-NUMBER", 34, DataColumnContentType.String, 1, 0),
				new FileColumnDefinition(FieldNames.TaxYear, "YEAR4", 4, DataColumnContentType.Int, 35, 1),
				new FileColumnDefinition(FieldNames.SubjurisdictionCode, "JURISDICTION", 4, DataColumnContentType.Int, 39, 2),
				new FileColumnDefinition(FieldNames.Rtype, "R-TYPE", 2, DataColumnContentType.String, 43, 3),
				new FileColumnDefinition(FieldNames.OwnerNumber, "OWNER-NUMBER", 7, DataColumnContentType.Int, 45, 4),
				new FileColumnDefinition(FieldNames.ReceiptNumber, "RECEIPT-NUMBER", 11, DataColumnContentType.Int, 52, 5),
				new FileColumnDefinition(FieldNames.GrossValue, "GROSS-VALUE", 11, DataColumnContentType.Decimal, 63, 6),
				new FileColumnDefinition(FieldNames.Rroll, "R-ROLL", 2, DataColumnContentType.String, 74, 7),
				new FileColumnDefinition(FieldNames.TaxableValue, "TAXABLE-VALUE", 11, DataColumnContentType.Decimal, 76, 8),
				new FileColumnDefinition(FieldNames.Levy, "LEVY", 11, DataColumnContentType.Decimal, 87, 9),
				new FileColumnDefinition(FieldNames.DiscountGranted, "DISCOUNT-GRANTED", 11, DataColumnContentType.Decimal, 98, 10),
				new FileColumnDefinition(FieldNames.FreezeYear, "FREEZE-YEAR4", 4, DataColumnContentType.Int, 109, 11),
				new FileColumnDefinition(FieldNames.ExemptionsHomestead, "EXEMPTIONS-HOMESTEAD", 1, DataColumnContentType.String, 113, 12),
				new FileColumnDefinition(FieldNames.ExemptionsOver65, "EXEMPTIONS-OVER65", 1, DataColumnContentType.String, 114, 13),
				new FileColumnDefinition(FieldNames.ExemptionsVeteran, "EXEMPTIONS-VETERAN", 1, DataColumnContentType.String, 115, 14),
				new FileColumnDefinition(FieldNames.ExemptionsDisabled, "EXEMPTIONS-DISABLED", 1, DataColumnContentType.String, 116, 15),
				new FileColumnDefinition(FieldNames.DueDate, "DUE-DATE", 8, DataColumnContentType.Date_YYYYMMDD, 117, 16),
				new FileColumnDefinition(FieldNames.Date3307, "DATE3307", 8, DataColumnContentType.Date_YYYYMMDD, 125, 17),
				new FileColumnDefinition(FieldNames.Date3308, "DATE3308", 8, DataColumnContentType.Date_YYYYMMDD, 133, 18),
				new FileColumnDefinition(FieldNames.Date3348, "DATE3348", 8, DataColumnContentType.Date_YYYYMMDD, 141, 19),
				new FileColumnDefinition(FieldNames.OmitFlag, "OMIT-FLAG", 1, DataColumnContentType.String, 149, 20),
				new FileColumnDefinition(FieldNames.PandIFlag, "PANDI-FLAG", 1, DataColumnContentType.String, 150, 21),
				new FileColumnDefinition(FieldNames.LevyPaid, "LEVY-PAID", 11, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 151, 22),
				new FileColumnDefinition(FieldNames.Flag2525d, "FLAG-2525D", 1, DataColumnContentType.String, 162, 23),
				new FileColumnDefinition(FieldNames.Date4208, "DATE4208", 8, DataColumnContentType.Date_YYYYMMDD, 163, 24),
				new FileColumnDefinition(FieldNames.LienType, "LIEN_TYPE", 1, DataColumnContentType.String, 171, 25),
				new FileColumnDefinition(FieldNames.SplitPayFlag, "SPLIT-PAY-FLAG", 1, DataColumnContentType.String, 172, 26),
				new FileColumnDefinition(FieldNames.AgMarket, "AG-MARKET", 12, DataColumnContentType.Decimal, 173, 27),
				new FileColumnDefinition(FieldNames.AgUse, "AG-USE", 12, DataColumnContentType.Decimal, 185, 28),
				new FileColumnDefinition(FieldNames.TimberMarket, "TIMBER-MARKET", 12, DataColumnContentType.Decimal, 197, 29),
				new FileColumnDefinition(FieldNames.TimberUse, "TIMBER-USE", 12, DataColumnContentType.Decimal, 209, 30),
				new FileColumnDefinition(FieldNames.HsPaBeginDate, "HS-PA-BEGIN-DATE", 8, DataColumnContentType.OptionalDate_YYYYMMDD, 221, 31),
				new FileColumnDefinition(FieldNames.DelayedOmitDate, "DELAYED-OMIT-DATE", 8, DataColumnContentType.Date_YYYYMMDD, 229, 32),
				new FileColumnDefinition(FieldNames.ValdtlSource, "VALDTL-SOURCE", 4, DataColumnContentType.String, 237, 33),
			};
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);

			_fields = dict;
		}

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