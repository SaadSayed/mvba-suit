using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public static class MagnaTypeDDataColumn
	{
		private static class FieldNames
		{
			public static readonly string RecordType = "RecordType";
			public static readonly string AccountId = "AccountId";
			public static readonly string TaxYear1 = "TaxYear1";
			public static readonly string EntityCode1 = "EntityCode1";
			public static readonly string SequenceNumber1 = "SequenceNumber1";
			public static readonly string TaxAmount1 = "TaxAmount1";
			public static readonly string DelinquentTaxPaid1 = "DelinquentTaxPaid1";
			public static readonly string PenaltyAndInterestPaid1 = "PenaltyAndInterestPaid1";
			public static readonly string DatePaid1 = "DatePaid1";
			public static readonly string AttorneyFees1 = "AttorneyFees1";
			public static readonly string TaxYear2 = "TaxYear2";
			public static readonly string EntityCode2 = "EntityCode2";
			public static readonly string SequenceNumber2 = "SequenceNumber2";
			public static readonly string TaxAmount2 = "TaxAmount2";
			public static readonly string DelinquentTaxPaid2 = "DelinquentTaxPaid2";
			public static readonly string PenaltyAndInterestPaid2 = "PenaltyAndInterestPaid2";
			public static readonly string DatePaid2 = "DatePaid2";
			public static readonly string AttorneyFees2 = "AttorneyFees2";
			public static readonly string TaxYear3 = "TaxYear3";
			public static readonly string EntityCode3 = "EntityCode3";
			public static readonly string SequenceNumber3 = "SequenceNumber3";
			public static readonly string TaxAmount3 = "TaxAmount3";
			public static readonly string DelinquentTaxPaid3 = "DelinquentTaxPaid3";
			public static readonly string PenaltyAndInterestPaid3 = "PenaltyAndInterestPaid3";
			public static readonly string DatePaid3 = "DatePaid3";
			public static readonly string AttorneyFees3 = "AttorneyFees3";
			public static readonly string TaxYear4 = "TaxYear4";
			public static readonly string EntityCode4 = "EntityCode4";
			public static readonly string SequenceNumber4 = "SequenceNumber4";
			public static readonly string TaxAmount4 = "TaxAmount4";
			public static readonly string DelinquentTaxPaid4 = "DelinquentTaxPaid4";
			public static readonly string PenaltyAndInterestPaid4 = "PenaltyAndInterestPaid4";
			public static readonly string DatePaid4 = "DatePaid4";
			public static readonly string AttorneyFees4 = "AttorneyFees4";
			public static readonly string TaxYear5 = "TaxYear5";
			public static readonly string EntityCode5 = "EntityCode5";
			public static readonly string SequenceNumber5 = "SequenceNumber5";
			public static readonly string TaxAmount5 = "TaxAmount5";
			public static readonly string DelinquentTaxPaid5 = "DelinquentTaxPaid5";
			public static readonly string PenaltyAndInterestPaid5 = "PenaltyAndInterestPaid5";
			public static readonly string DatePaid5 = "DatePaid5";
			public static readonly string AttorneyFees5 = "AttorneyFees5";
			public static readonly string TaxYear6 = "TaxYear6";
			public static readonly string EntityCode6 = "EntityCode6";
			public static readonly string SequenceNumber6 = "SequenceNumber6";
			public static readonly string TaxAmount6 = "TaxAmount6";
			public static readonly string DelinquentTaxPaid6 = "DelinquentTaxPaid6";
			public static readonly string PenaltyAndInterestPaid6 = "PenaltyAndInterestPaid6";
			public static readonly string DatePaid6 = "DatePaid6";
			public static readonly string AttorneyFees6 = "AttorneyFees6";
			public static readonly string TaxYear7 = "TaxYear7";
			public static readonly string EntityCode7 = "EntityCode7";
			public static readonly string SequenceNumber7 = "SequenceNumber7";
			public static readonly string TaxAmount7 = "TaxAmount7";
			public static readonly string DelinquentTaxPaid7 = "DelinquentTaxPaid7";
			public static readonly string PenaltyAndInterestPaid7 = "PenaltyAndInterestPaid7";
			public static readonly string DatePaid7 = "DatePaid7";
			public static readonly string AttorneyFees7 = "AttorneyFees7";
			public static readonly string Empty = "Empty";
			public static readonly string LineNumber = "LineNumber";
			public static readonly string Plus = "Plus";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}


		private static readonly Dictionary<string, FileColumnDefinition> _fields;


		static MagnaTypeDDataColumn()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.RecordType, "record-type", 1, DataColumnContentType.String, 1, 0),
				new FileColumnDefinition(FieldNames.AccountId, "account-id", 8, DataColumnContentType.String, 2, 1),

				new FileColumnDefinition(FieldNames.TaxYear1, "tax-year-1", 4, DataColumnContentType.Year, 10, 2),
				new FileColumnDefinition(FieldNames.EntityCode1, "entity-code-1", 2, DataColumnContentType.String, 14, 3),
				new FileColumnDefinition(FieldNames.SequenceNumber1, "sequence-number-1", 2, DataColumnContentType.String, 16, 4),
				new FileColumnDefinition(FieldNames.TaxAmount1, "tax-amount-1", 10, DataColumnContentType.Decimal, 18, 5),
				new FileColumnDefinition(FieldNames.DelinquentTaxPaid1, "delinquent-tax-paid-1", 10, DataColumnContentType.Decimal, 28, 6),
				new FileColumnDefinition(FieldNames.PenaltyAndInterestPaid1, "penalty-and-interest-paid-1", 8, DataColumnContentType.Decimal, 38, 7),
				new FileColumnDefinition(FieldNames.DatePaid1, "date-paid-1", 8, DataColumnContentType.Date_YYYYMMDD, 46, 8),
				new FileColumnDefinition(FieldNames.AttorneyFees1, "attorney-fees-1", 8, DataColumnContentType.Decimal, 54, 9),

				new FileColumnDefinition(FieldNames.TaxYear2, "tax-year-2", 4, DataColumnContentType.OptionalYear, 62, 10),
				new FileColumnDefinition(FieldNames.EntityCode2, "entity-code-2", 2, DataColumnContentType.String, 66, 11),
				new FileColumnDefinition(FieldNames.SequenceNumber2, "sequence-number-2", 2, DataColumnContentType.String, 68, 12),
				new FileColumnDefinition(FieldNames.TaxAmount2, "tax-amount-2", 10, DataColumnContentType.OptionalDecimal, 70, 13),
				new FileColumnDefinition(FieldNames.DelinquentTaxPaid2, "delinquent-tax-paid-2", 10, DataColumnContentType.OptionalDecimal, 80, 14),
				new FileColumnDefinition(FieldNames.PenaltyAndInterestPaid2, "penalty-and-interest-paid-2", 8, DataColumnContentType.OptionalDecimal, 90, 15),
				new FileColumnDefinition(FieldNames.DatePaid2, "date-paid-2", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 98, 16),
				new FileColumnDefinition(FieldNames.AttorneyFees2, "attorney-fees-2", 8, DataColumnContentType.OptionalDecimal, 106, 17),

				new FileColumnDefinition(FieldNames.TaxYear3, "tax-year-3", 4, DataColumnContentType.OptionalYear, 114, 18),
				new FileColumnDefinition(FieldNames.EntityCode3, "entity-code-3", 2, DataColumnContentType.String, 118, 19),
				new FileColumnDefinition(FieldNames.SequenceNumber3, "sequence-number-3", 2, DataColumnContentType.String, 120, 20),
				new FileColumnDefinition(FieldNames.TaxAmount3, "tax-amount-3", 10, DataColumnContentType.OptionalDecimal, 122, 21),
				new FileColumnDefinition(FieldNames.DelinquentTaxPaid3, "delinquent-tax-paid-3", 10, DataColumnContentType.OptionalDecimal, 132, 22),
				new FileColumnDefinition(FieldNames.PenaltyAndInterestPaid3, "penalty-and-interest-paid-3", 8, DataColumnContentType.OptionalDecimal, 142, 23),
				new FileColumnDefinition(FieldNames.DatePaid3, "date-paid-3", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 150, 24),
				new FileColumnDefinition(FieldNames.AttorneyFees3, "attorney-fees-3", 8, DataColumnContentType.OptionalDecimal, 158, 25),

				new FileColumnDefinition(FieldNames.TaxYear4, "tax-year-4", 4, DataColumnContentType.OptionalYear, 166, 26),
				new FileColumnDefinition(FieldNames.EntityCode4, "entity-code-4", 2, DataColumnContentType.String, 170, 27),
				new FileColumnDefinition(FieldNames.SequenceNumber4, "sequence-number-4", 2, DataColumnContentType.String, 172, 28),
				new FileColumnDefinition(FieldNames.TaxAmount4, "tax-amount-4", 10, DataColumnContentType.OptionalDecimal, 174, 29),
				new FileColumnDefinition(FieldNames.DelinquentTaxPaid4, "delinquent-tax-paid-4", 10, DataColumnContentType.OptionalDecimal, 184, 30),
				new FileColumnDefinition(FieldNames.PenaltyAndInterestPaid4, "penalty-and-interest-paid-4", 8, DataColumnContentType.OptionalDecimal, 194, 31),
				new FileColumnDefinition(FieldNames.DatePaid4, "date-paid-4", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 202, 32),
				new FileColumnDefinition(FieldNames.AttorneyFees4, "attorney-fees-4", 8, DataColumnContentType.OptionalDecimal, 210, 33),

				new FileColumnDefinition(FieldNames.TaxYear5, "tax-year-5", 4, DataColumnContentType.OptionalYear, 218, 34),
				new FileColumnDefinition(FieldNames.EntityCode5, "entity-code-5", 2, DataColumnContentType.String, 222, 35),
				new FileColumnDefinition(FieldNames.SequenceNumber5, "sequence-number-5", 2, DataColumnContentType.String, 224, 36),
				new FileColumnDefinition(FieldNames.TaxAmount5, "tax-amount-5", 10, DataColumnContentType.OptionalDecimal, 226, 37),
				new FileColumnDefinition(FieldNames.DelinquentTaxPaid5, "delinquent-tax-paid-5", 10, DataColumnContentType.OptionalDecimal, 236, 38),
				new FileColumnDefinition(FieldNames.PenaltyAndInterestPaid5, "penalty-and-interest-paid-5", 8, DataColumnContentType.OptionalDecimal, 246, 39),
				new FileColumnDefinition(FieldNames.DatePaid5, "date-paid-5", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 254, 40),
				new FileColumnDefinition(FieldNames.AttorneyFees5, "attorney-fees-5", 8, DataColumnContentType.OptionalDecimal, 262, 41),

				new FileColumnDefinition(FieldNames.TaxYear6, "tax-year-6", 4, DataColumnContentType.OptionalYear, 270, 42),
				new FileColumnDefinition(FieldNames.EntityCode6, "entity-code-6", 2, DataColumnContentType.String, 274, 43),
				new FileColumnDefinition(FieldNames.SequenceNumber6, "sequence-number-6", 2, DataColumnContentType.String, 276, 44),
				new FileColumnDefinition(FieldNames.TaxAmount6, "tax-amount-6", 10, DataColumnContentType.OptionalDecimal, 278, 45),
				new FileColumnDefinition(FieldNames.DelinquentTaxPaid6, "delinquent-tax-paid-6", 10, DataColumnContentType.OptionalDecimal, 288, 46),
				new FileColumnDefinition(FieldNames.PenaltyAndInterestPaid6, "penalty-and-interest-paid-6", 8, DataColumnContentType.OptionalDecimal, 298, 47),
				new FileColumnDefinition(FieldNames.DatePaid6, "date-paid-6", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 306, 48),
				new FileColumnDefinition(FieldNames.AttorneyFees6, "attorney-fees-6", 8, DataColumnContentType.OptionalDecimal, 314, 49),

				new FileColumnDefinition(FieldNames.TaxYear7, "tax-year-7", 4, DataColumnContentType.OptionalYear, 322, 50),
				new FileColumnDefinition(FieldNames.EntityCode7, "entity-code-7", 2, DataColumnContentType.String, 326, 51),
				new FileColumnDefinition(FieldNames.SequenceNumber7, "sequence-number-7", 2, DataColumnContentType.String, 328, 52),
				new FileColumnDefinition(FieldNames.TaxAmount7, "tax-amount-7", 10, DataColumnContentType.OptionalDecimal, 330, 53),
				new FileColumnDefinition(FieldNames.DelinquentTaxPaid7, "delinquent-tax-paid-7", 10, DataColumnContentType.OptionalDecimal, 340, 54),
				new FileColumnDefinition(FieldNames.PenaltyAndInterestPaid7, "penalty-and-interest-paid-7", 8, DataColumnContentType.OptionalDecimal, 350, 55),
				new FileColumnDefinition(FieldNames.DatePaid7, "date-paid-7", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 358, 56),
				new FileColumnDefinition(FieldNames.AttorneyFees7, "attorney-fees-7", 8, DataColumnContentType.OptionalDecimal, 366, 57),

				new FileColumnDefinition(FieldNames.Empty, "empty", 20, DataColumnContentType.String, 374, 58),
				new FileColumnDefinition(FieldNames.LineNumber, "line-number", 6, DataColumnContentType.Int, 394, 59),
				new FileColumnDefinition(FieldNames.Plus, "plus", 1, DataColumnContentType.String, 400, 60),
			};
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			_fields = dict;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public static bool IsEndOfLineIndex(int index)
		{
			return index == GetField(FieldNames.EndOfLine).ZeroBasedStartingColumn;
		}

		public static DataloadFileFieldValue GetValue(DataloadFileLine line, string key, bool trim = true)
		{
			var columnDefinition = line.GetValue(GetField(key), trim);
			return columnDefinition;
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

		public static IEnumerable<FileColumnDefinition> GetAll()
		{
			return _fields.Values;
		}

	}
}