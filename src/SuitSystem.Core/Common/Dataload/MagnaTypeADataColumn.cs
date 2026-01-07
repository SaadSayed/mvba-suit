using System.Collections.Generic;
using System.Linq;

using MvbaCore;
// ReSharper disable IdentifierTypo

namespace SuitSystem.Core.Common.Dataload
{
	public static class MagnaTypeADataColumn
	{
		public static class FieldNames
		{
			public static readonly string RecordType = "RecordType";
			public static readonly string AccountId = "AccountId";
			public static readonly string TaxOfficeId = "TaxOfficeId";
			public static readonly string AccountNumber = "AccountNumber";
			public static readonly string OwnerId = "OwnerId";
			public static readonly string SitusAddress = "SitusAddress";
			public static readonly string Flags = "Flags";
			public static readonly string RollCode = "RollCode";
			public static readonly string Acreage = "Acreage";
			public static readonly string SptbCode = "SptbCode";
			public static readonly string LoanCompanyId = "LoanCompanyId";
			public static readonly string EntityCode1 = "EntityCode1";
			public static readonly string EntityCode2 = "EntityCode2";
			public static readonly string EntityCode3 = "EntityCode3";
			public static readonly string EntityCode4 = "EntityCode4";
			public static readonly string EntityCode5 = "EntityCode5";
			public static readonly string EntityCode6 = "EntityCode6";
			public static readonly string Name = "Name";
			public static readonly string Address1 = "Address1";
			public static readonly string Address2 = "Address2";
			public static readonly string Address3 = "Address3";
			public static readonly string Address4 = "Address4";
			public static readonly string ExemptionCodes = "ExemptionCodes";
			public static readonly string LegalDescription1 = "LegalDescription1";
			public static readonly string LegalDescription2 = "LegalDescription2";
			public static readonly string LegalDescription3 = "LegalDescription3";
			public static readonly string SchoolFreezeYear = "SchoolFreezeYear";
			public static readonly string SchoolFrozenTaxAmount = "SchoolFrozenTaxAmount";
			public static readonly string Empty = "Empty";
			public static readonly string LineNumber = "LineNumber";
			public static readonly string Plus = "Plus";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}


		private static readonly Dictionary<string, FileColumnDefinition> _fields;


		static MagnaTypeADataColumn()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.RecordType, "record-type", 1, DataColumnContentType.String, 1, 0),
				new FileColumnDefinition(FieldNames.AccountId, "account-id", 8, DataColumnContentType.String, 2, 1),
				new FileColumnDefinition(FieldNames.TaxOfficeId, "tax-office-id", 2, DataColumnContentType.String, 10, 2),
				new FileColumnDefinition(FieldNames.AccountNumber, "account-number", 26, DataColumnContentType.String, 12, 3),
				new FileColumnDefinition(FieldNames.OwnerId, "owner-id", 6, DataColumnContentType.String, 38, 4),
				new FileColumnDefinition(FieldNames.SitusAddress, "situs-address", 30, DataColumnContentType.String, 44, 5),
				new FileColumnDefinition(FieldNames.Flags, "flags", 7, DataColumnContentType.String, 74, 6),
				new FileColumnDefinition(FieldNames.RollCode, "roll-code", 1, DataColumnContentType.String, 81, 7),
				new FileColumnDefinition(FieldNames.Acreage, "acreage", 9, DataColumnContentType.OptionalDecimal, 82, 8),
				new FileColumnDefinition(FieldNames.SptbCode, "sptb-code", 4, DataColumnContentType.String, 91, 9),
				new FileColumnDefinition(FieldNames.LoanCompanyId, "loan-company-id", 4, DataColumnContentType.String, 95, 10),
				new FileColumnDefinition(FieldNames.EntityCode1, "entity-code-1", 2, DataColumnContentType.String, 99, 11),
				new FileColumnDefinition(FieldNames.EntityCode2, "entity-code-2", 2, DataColumnContentType.String, 101, 12),
				new FileColumnDefinition(FieldNames.EntityCode3, "entity-code-3", 2, DataColumnContentType.String, 103, 13),
				new FileColumnDefinition(FieldNames.EntityCode4, "entity-code-4", 2, DataColumnContentType.String, 105, 14),
				new FileColumnDefinition(FieldNames.EntityCode5, "entity-code-5", 2, DataColumnContentType.String, 107, 15),
				new FileColumnDefinition(FieldNames.EntityCode6, "entity-code-6", 2, DataColumnContentType.String, 109, 16),
				new FileColumnDefinition(FieldNames.Name, "owner-name", 30, DataColumnContentType.String, 111, 17),
				new FileColumnDefinition(FieldNames.Address1, "address-1", 30, DataColumnContentType.String, 141, 18),
				new FileColumnDefinition(FieldNames.Address2, "address-2", 30, DataColumnContentType.String, 171, 19),
				new FileColumnDefinition(FieldNames.Address3, "address-3", 30, DataColumnContentType.String, 201, 20),
				new FileColumnDefinition(FieldNames.Address4, "address-4", 30, DataColumnContentType.String, 231, 21),
				new FileColumnDefinition(FieldNames.ExemptionCodes, "exemption-codes", 3, DataColumnContentType.String, 261, 22),
				new FileColumnDefinition(FieldNames.LegalDescription1, "legal-description-1", 30, DataColumnContentType.String, 264, 23),
				new FileColumnDefinition(FieldNames.LegalDescription2, "legal-description-2", 30, DataColumnContentType.String, 294, 24),
				new FileColumnDefinition(FieldNames.LegalDescription3, "legal-description-3", 30, DataColumnContentType.String, 324, 25),
				new FileColumnDefinition(FieldNames.SchoolFreezeYear, "school-freeze-year", 4, DataColumnContentType.String, 354, 26),
				new FileColumnDefinition(FieldNames.SchoolFrozenTaxAmount, "school-frozen-tax-amount", 8, DataColumnContentType.OptionalDecimal, 358, 27),
				new FileColumnDefinition(FieldNames.Empty, "empty", 28, DataColumnContentType.String, 366, 28),
				new FileColumnDefinition(FieldNames.LineNumber, "line-number", 6, DataColumnContentType.Int, 394, 29),
				new FileColumnDefinition(FieldNames.Plus, "plus", 1, DataColumnContentType.String, 400, 30),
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