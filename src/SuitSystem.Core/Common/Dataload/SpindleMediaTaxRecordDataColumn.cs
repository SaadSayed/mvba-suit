using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public static class SpindleMediaTaxRecordDataColumn
	{
		public static class FieldNames
		{
			public static readonly string AccountNumber = "AccountNumber";
			public static readonly string TaxYear = "TaxYear";
			public static readonly string TaxUnitNumber = "TaxUnitNumber";
			public static readonly string ReceivableTypeCode = "ReceivableTypeCode";
			public static readonly string SequenceNumber = "SequenceNumber";
			public static readonly string AppraisedValue = "Value";
			public static readonly string ExemptionValue = "ExemptionValue";
			public static readonly string AdjustedLevy = "AdjustedLevy";
			public static readonly string AmountDue = "AmountDue";
			public static readonly string DelinquencyDate = "DelinquencyDate";
			public static readonly string Date3307 = "Date3307";
			public static readonly string JudgmentDate = "JudgmentDate";
			public static readonly string SuitNumber = "SuitNumber";
			public static readonly string SuitFiledDate = "SuitFiledDate";
			public static readonly string BankruptcyNumber = "BankruptcyNumber";
			public static readonly string BankruptcyFiledDate = "BankruptcyFiledDate";
			public static readonly string AccountStatusCodes = "AccountStatusCodes";
			public static readonly string SequenceTypeCode = "SequenceTypeCode";
			public static readonly string Installment = "Installment";
			public static readonly string InstallmentType = "InstallmentType";
			public static readonly string InstallmentStartDate = "InstallmentStartDate";
			public static readonly string InstallmentEndDate = "InstallmentEndDate";
			public static readonly string InstallmentPaidOffDate = "InstallmentPaidOffDate";
			public static readonly string OverlapAccountNumber = "OverlapAccountNumber";
			public static readonly string OverlapCountyCode = "OverlapCountyCode";
			public static readonly string TadLitigationFlag = "TadLitigationFlag";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}


		private static readonly Dictionary<SubType, Dictionary<string, FileColumnDefinition>> _fields;

		static SpindleMediaTaxRecordDataColumn()
		{
			_fields = new Dictionary<SubType, Dictionary<string, FileColumnDefinition>>
			{
				{ SubType.Default, GetDefaultSubTypeFields() },
				{ SubType.OverlapVariant, GetOverlapSubTypeFields() }
			};
		}

		private static Dictionary<string, FileColumnDefinition> GetDefaultSubTypeFields()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.AccountNumber, "account-number", 30, DataColumnContentType.String, 1, 0),
				new FileColumnDefinition(FieldNames.TaxYear, "tax-year", 4, DataColumnContentType.String, 31, 1),
				new FileColumnDefinition(FieldNames.TaxUnitNumber, "tax-unit-number", 3, DataColumnContentType.String, 35, 2),
				new FileColumnDefinition(FieldNames.ReceivableTypeCode, "receivable-type-code", 3, DataColumnContentType.String, 38, 3),
				new FileColumnDefinition(FieldNames.SequenceNumber, "sequence-number", 2, DataColumnContentType.String, 41, 4),
				new FileColumnDefinition(FieldNames.AppraisedValue, "appraised-value", 11, DataColumnContentType.String, 43, 5),
				new FileColumnDefinition(FieldNames.ExemptionValue, "exemption-value", 11, DataColumnContentType.String, 54, 6),
				new FileColumnDefinition(FieldNames.AdjustedLevy, "adjusted-levy", 11, DataColumnContentType.String, 65, 7),
				new FileColumnDefinition(FieldNames.AmountDue, "amount-due", 12, DataColumnContentType.String, 76, 8),
				new FileColumnDefinition(FieldNames.DelinquencyDate, "delinquency-date", 10, DataColumnContentType.SlashDelimitedDateOr_01019999, 88, 9),
				new FileColumnDefinition(FieldNames.Date3307, "3307-date", 10, DataColumnContentType.String, 98, 10),
				new FileColumnDefinition(FieldNames.JudgmentDate, "judgment-date", 10, DataColumnContentType.SlashDelimitedDateOr_01019999, 108, 11),
				new FileColumnDefinition(FieldNames.SuitNumber, "suit-number", 18, DataColumnContentType.String, 118, 12),
				new FileColumnDefinition(FieldNames.SuitFiledDate, "suit-filed-date", 10, DataColumnContentType.String, 136, 13),
				new FileColumnDefinition(FieldNames.BankruptcyNumber, "bankruptcy-number", 18, DataColumnContentType.String, 146, 14),
				new FileColumnDefinition(FieldNames.BankruptcyFiledDate, "bankruptcy-filed-date", 10, DataColumnContentType.String, 164, 15),
				new FileColumnDefinition(FieldNames.AccountStatusCodes, "account-status-codes", 15, DataColumnContentType.String, 174, 16),
				new FileColumnDefinition(FieldNames.SequenceTypeCode, "sequence-type-code", 2, DataColumnContentType.String, 189, 17),
				new FileColumnDefinition(FieldNames.Installment, "installment", 1, DataColumnContentType.String, 191, 18),
				new FileColumnDefinition(FieldNames.InstallmentType, "installment-type", 3, DataColumnContentType.String, 192, 19),
				new FileColumnDefinition(FieldNames.InstallmentStartDate, "installment-start-date", 10, DataColumnContentType.String, 195, 20),
				new FileColumnDefinition(FieldNames.InstallmentEndDate, "installment-end-date", 10, DataColumnContentType.String, 205, 21),
				new FileColumnDefinition(FieldNames.InstallmentPaidOffDate, "installment-paid-off-date", 10, DataColumnContentType.String, 215, 22),
			};
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}
		private static Dictionary<string, FileColumnDefinition> GetOverlapSubTypeFields()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.AccountNumber, "account-number", 30, DataColumnContentType.String, 1, 0),
				new FileColumnDefinition(FieldNames.TaxYear, "tax-year", 4, DataColumnContentType.String, 31, 1),
				new FileColumnDefinition(FieldNames.TaxUnitNumber, "tax-unit-number", 3, DataColumnContentType.String, 35, 2),
				new FileColumnDefinition(FieldNames.ReceivableTypeCode, "receivable-type-code", 3, DataColumnContentType.String, 38, 3),
				new FileColumnDefinition(FieldNames.SequenceTypeCode, "sequence-type-code", 2, DataColumnContentType.String, 41, 4),
				new FileColumnDefinition(FieldNames.SequenceNumber, "sequence-number", 2, DataColumnContentType.String, 43, 5),
				new FileColumnDefinition(FieldNames.AppraisedValue, "appraised-value", 11, DataColumnContentType.String, 45, 6),
				new FileColumnDefinition(FieldNames.ExemptionValue, "exemption-value", 11, DataColumnContentType.String, 56, 7),
				new FileColumnDefinition(FieldNames.AdjustedLevy, "adjusted-levy", 12, DataColumnContentType.String, 67, 8),
				new FileColumnDefinition(FieldNames.AmountDue, "amount-due", 12, DataColumnContentType.String, 79, 9),
				new FileColumnDefinition(FieldNames.DelinquencyDate, "delinquency-date", 10, DataColumnContentType.SlashDelimitedDate, 91, 10),
				new FileColumnDefinition(FieldNames.Date3307, "3307-date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 101, 11),
				new FileColumnDefinition(FieldNames.JudgmentDate, "judgment-date", 10, DataColumnContentType.SlashDelimitedDateOr_01019999, 111, 12),
				new FileColumnDefinition(FieldNames.SuitNumber, "suit-number", 18, DataColumnContentType.String, 121, 13),
				new FileColumnDefinition(FieldNames.SuitFiledDate, "suit-filed-date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 139, 14),
				new FileColumnDefinition(FieldNames.BankruptcyNumber, "bankruptcy-number", 18, DataColumnContentType.String, 149, 15),
				new FileColumnDefinition(FieldNames.BankruptcyFiledDate, "bankruptcy-filed-date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 167, 16),
				new FileColumnDefinition(FieldNames.AccountStatusCodes, "account-status-codes", 15, DataColumnContentType.String, 177, 17),
				new FileColumnDefinition(FieldNames.OverlapAccountNumber, "overlap-account-number", 30, DataColumnContentType.String, 192, 18),
				new FileColumnDefinition(FieldNames.OverlapCountyCode, "overlap-county-code", 10, DataColumnContentType.String, 222, 19),
				new FileColumnDefinition(FieldNames.TadLitigationFlag, "tad-litigation-flag", 2, DataColumnContentType.String, 232, 20),
				new FileColumnDefinition(FieldNames.Installment, "installment", 1, DataColumnContentType.String, 234, 21),
				new FileColumnDefinition(FieldNames.InstallmentType, "installment-type", 3, DataColumnContentType.String, 235, 22),
				new FileColumnDefinition(FieldNames.InstallmentStartDate, "installment-start-date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 238, 23),
				new FileColumnDefinition(FieldNames.InstallmentEndDate, "installment-end-date", 10, DataColumnContentType.String, 248, 24),
				new FileColumnDefinition(FieldNames.InstallmentPaidOffDate, "installment-paid-off-date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 258, 25)
			};
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}

		public static bool IsEndOfLineIndex(int index)
		{
			return index == GetField(SubType.Default, FieldNames.EndOfLine).ZeroBasedStartingColumn ||
			       index == GetField(SubType.OverlapVariant, FieldNames.EndOfLine).ZeroBasedStartingColumn;
		}

		public static FileColumnDefinition GetField(SubType subType, string key)
		{
			var columnDefinitions = _fields[subType];
			return columnDefinitions[key];
		}

		public static SubType GetSubType(string line)
		{
			foreach (var subType in _fields.Keys)
			{
				var recordTypeField = GetField(subType, FieldNames.EndOfLine);
				if (recordTypeField.ZeroBasedStartingColumn == line.Length)
				{
					return subType;
				}
			}

			return SubType.Unknown;
		}

		public enum SubType
		{
			Unknown = 0,
			Default = 10,
			OverlapVariant = 30 // 20220425
		}

		public static Notification VerifyColumns(SubType subType, DataloadFileLine line)
		{
			if (!IsEndOfLineIndex(line.Length))
			{
				return Notification.ErrorFor("Line " + line.LineNumber + " has " + line.Length + " characters but should have " + GetField(subType, FieldNames.EndOfLine).ZeroBasedStartingColumn + " characters: " + line.OriginalString);
            }
			return line.VerifyColumns(_fields[subType].Values);
		}

	}
}