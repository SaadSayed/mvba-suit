using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public static class MagnaTypeBDataColumn
	{		
		public static class FieldNames
		{
			public static readonly string RecordType = "RecordType";
			public static readonly string AccountId = "AccountId";
			public static readonly string TaxOfficeId = "TaxOfficeId";
			public static readonly string SchoolAccountId = "SchoolAccountId";
			public static readonly string LegalDescription4 = "LegalDescription4";
			public static readonly string LegalDescription5 = "LegalDescription5";
			public static readonly string EntityCode7 = "EntityCode7";
			public static readonly string EntityCode8 = "EntityCode8";
			public static readonly string ZipCode = "ZipCode";
			public static readonly string ZipPlus = "ZipPlus";
			public static readonly string PropertyOwnerPhone = "PropertyOwnerPhone";
			public static readonly string FreezePortabilityPercentage = "FreezePortabilityPercentage";
			public static readonly string FreezePortabilityStatus = "FreezePortabilityStatus";
			public static readonly string TaxAgent = "TaxAgent";
			public static readonly string CityFreezeYear = "CityFreezeYear";
			public static readonly string CityFrozenTaxAmount = "CityFrozenTaxAmount";
			public static readonly string Empty = "Empty";
			public static readonly string LineNumber = "LineNumber";
			public static readonly string Plus = "Plus";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;

		}


		private static readonly Dictionary<string, FileColumnDefinition> _fields;


		static MagnaTypeBDataColumn()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.RecordType, "record-type", 1, DataColumnContentType.String, 1, 0),
				new FileColumnDefinition(FieldNames.AccountId, "account-id", 8, DataColumnContentType.String, 2, 1),
				new FileColumnDefinition(FieldNames.TaxOfficeId, "tax-office-id", 2, DataColumnContentType.String, 10, 2),
				new FileColumnDefinition(FieldNames.SchoolAccountId, "school-account-id", 20, DataColumnContentType.String, 12, 3),
				new FileColumnDefinition(FieldNames.LegalDescription4, "legal-description-4", 30, DataColumnContentType.String, 32, 4),
				new FileColumnDefinition(FieldNames.LegalDescription5, "legal-description-5", 30, DataColumnContentType.String, 62, 5),
				new FileColumnDefinition(FieldNames.EntityCode7, "entity-code-7", 2, DataColumnContentType.String, 92, 6),
				new FileColumnDefinition(FieldNames.EntityCode8, "entity-code-8", 2, DataColumnContentType.String, 94, 7),
				new FileColumnDefinition(FieldNames.ZipCode, "zip-code", 5, DataColumnContentType.String, 96, 8),
				new FileColumnDefinition(FieldNames.ZipPlus, "zip-plus", 4, DataColumnContentType.String, 101, 9),
				new FileColumnDefinition(FieldNames.PropertyOwnerPhone, "property-owner-phone", 10, DataColumnContentType.String, 105, 10),
				new FileColumnDefinition(FieldNames.FreezePortabilityPercentage, "freeze-portability-percentage", 5, DataColumnContentType.OptionalDecimal, 115, 11),
				new FileColumnDefinition(FieldNames.FreezePortabilityStatus, "freeze-portability-status", 1, DataColumnContentType.String, 120, 12),
				new FileColumnDefinition(FieldNames.TaxAgent, "tax-agent", 5, DataColumnContentType.String, 121, 13),
				new FileColumnDefinition(FieldNames.CityFreezeYear, "city-freeze-year", 4, DataColumnContentType.String, 126, 14),
				new FileColumnDefinition(FieldNames.CityFrozenTaxAmount, "city-frozen-tax-amount", 6, DataColumnContentType.String, 130, 15),
				new FileColumnDefinition(FieldNames.Empty, "empty", 258, DataColumnContentType.String, 136, 16),
				new FileColumnDefinition(FieldNames.LineNumber, "line-number", 6, DataColumnContentType.Int, 394, 17),
				new FileColumnDefinition(FieldNames.Plus, "plus", 1, DataColumnContentType.String, 400, 18),
			};
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			_fields = dict;
		}

		private static bool IsEndOfLineIndex(int index)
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