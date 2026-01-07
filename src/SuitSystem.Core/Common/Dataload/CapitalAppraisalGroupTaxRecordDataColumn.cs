using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public static class CapitalAppraisalGroupTaxRecordDataColumn
	{
		public static class FieldNames
		{
			public static readonly string AsOfTimestamp = "AsOfTimestamp";
			public static readonly string ClientCode = "ClientCode";
			public static readonly string AccountKey = "AccountKey";
			public static readonly string TaxYear = "TaxYear";
			public static readonly string SubjurisdictionCode = "SubjurisdictionCode";
			public static readonly string RemainingAmountDue = "RemainingAmountDue";
			public static readonly string TransactionType = "TransactionType";
			public static readonly string DelinquencyDate = "DelinquencyDate";
			public static readonly string PayoutBeginDate = "PayoutBeginDate";
			public static readonly string PayoutEndDate = "PayoutEndDate";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}


		private static readonly Dictionary<string, FileColumnDefinition> _fields;


		static CapitalAppraisalGroupTaxRecordDataColumn()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.AsOfTimestamp, "DTASOF", 14, DataColumnContentType.String, 1,0),
				new FileColumnDefinition(FieldNames.ClientCode, "DTAUDCCD", 4, DataColumnContentType.String, 15,1),
				new FileColumnDefinition(FieldNames.AccountKey, "DTACCKEY", 8, DataColumnContentType.String, 19,2),
				new FileColumnDefinition(FieldNames.TaxYear, "DTAUDTYR", 4, DataColumnContentType.Year, 27,3),
				new FileColumnDefinition(FieldNames.SubjurisdictionCode, "DTJURCOD", 4, DataColumnContentType.String, 31,4),
				new FileColumnDefinition(FieldNames.RemainingAmountDue, "DTCVTDUE", 13, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 35,5),
				new FileColumnDefinition(FieldNames.TransactionType, "DTTRNCOD", 4, DataColumnContentType.String, 48,6),
				new FileColumnDefinition(FieldNames.DelinquencyDate, "DTJTYQDT", 8, DataColumnContentType.Date_YYYYMMDD, 52,7),
				new FileColumnDefinition(FieldNames.PayoutBeginDate, "DTATYPOB", 8, DataColumnContentType.Date_YYYYMMDD_OrZeroes, 60,8),
				new FileColumnDefinition(FieldNames.PayoutEndDate, "DTATYPOE", 8, DataColumnContentType.Date_YYYYMMDD, 68,9),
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

		public static IEnumerable<FileColumnDefinition> GetAll()
		{
			return _fields.Values;
		}

	}
}