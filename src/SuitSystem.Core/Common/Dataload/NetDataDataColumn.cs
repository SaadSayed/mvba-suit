using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public static class NetDataDataColumn
	{
		public static class FieldNames
		{
			public static readonly string FileType = "FileType";
			public static readonly string AccountNumber = "AccountNumber";
			public static readonly string Name = "Name";
			public static readonly string Address1 = "Address1";
			public static readonly string Address2 = "Address2";
			public static readonly string City = "City";
			public static readonly string State = "State";
			public static readonly string ZipCode = "ZipCode";
			public static readonly string ZipCodeDash = "ZipCodeDash";
			public static readonly string ZipPlus = "ZipPlus";
			public static readonly string RecordType = "RecordType";
			public static readonly string Description = "Description";
			public static readonly string Town = "Town";
			public static readonly string Acres = "Acres";
			public static readonly string InactiveSw = "InactiveSw";
			public static readonly string ReturnMailCode = "ReturnMailCode";
			public static readonly string BankruptcyCode = "BankruptcyCode";
			public static readonly string ContractDate = "ContractDate";
			public static readonly string Filler1 = "Filler1";
			public static readonly string OptionalUseCode = "OptionalUseCode";
			public static readonly string DeferralDate = "DeferralDate";
			public static readonly string JudgmentDate = "JudgmentDate";
			public static readonly string RollCode = "RollCode";
			public static readonly string StreetName = "StreetName";
			public static readonly string StreetNumber = "StreetNumber";
			public static readonly string QuarterPayFlag = "QuarterPayFlag";
			public static readonly string SuitNumber = "SuitNumber";
			public static readonly string Address3 = "Address3";
			public static readonly string DeferralCode = "DeferralCode";
			public static readonly string RenditionFlag = "RenditionFlag";
			public static readonly string PropertyType1 = "PropertyType1";
			public static readonly string PropertyType2 = "PropertyType2";
			public static readonly string PropertyType3 = "PropertyType3";
			public static readonly string PropertyType4 = "PropertyType4";
			public static readonly string Filler2 = "Filler2";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}


		private static readonly Dictionary<string, FileColumnDefinition> _fields;


		static NetDataDataColumn()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.FileType, "file-type", 1, DataColumnContentType.String, 1, 0),
				new FileColumnDefinition(FieldNames.AccountNumber, "account-number", 25, DataColumnContentType.String, 2, 1),
				new FileColumnDefinition(FieldNames.Name, "name", 40, DataColumnContentType.String, 27, 2),
				new FileColumnDefinition(FieldNames.Address1, "address1", 40, DataColumnContentType.String, 67, 3),
				new FileColumnDefinition(FieldNames.Address2, "address2", 30, DataColumnContentType.String, 107, 4),
				new FileColumnDefinition(FieldNames.City, "city", 15, DataColumnContentType.String, 137, 5),
				new FileColumnDefinition(FieldNames.State, "state", 2, DataColumnContentType.String, 152, 6),
				new FileColumnDefinition(FieldNames.ZipCode, "zipcode", 5, DataColumnContentType.String, 154, 7),
				new FileColumnDefinition(FieldNames.ZipCodeDash, "zipcode-dash", 1, DataColumnContentType.String, 159, 8),
				new FileColumnDefinition(FieldNames.ZipPlus, "zipplus", 4, DataColumnContentType.String, 160, 9),
				new FileColumnDefinition(FieldNames.RecordType, "record-type", 1, DataColumnContentType.String, 164, 10),
				new FileColumnDefinition(FieldNames.Description, "description", 200, DataColumnContentType.String, 165, 11),
				new FileColumnDefinition(FieldNames.Town, "town", 15, DataColumnContentType.String, 365, 12),
				new FileColumnDefinition(FieldNames.Acres, "acres", 9, DataColumnContentType.String, 380, 13),
				new FileColumnDefinition(FieldNames.InactiveSw, "inactive-sw", 1, DataColumnContentType.String, 389, 14),
				new FileColumnDefinition(FieldNames.ReturnMailCode, "return-mail-code", 1, DataColumnContentType.String, 390, 15),
				new FileColumnDefinition(FieldNames.BankruptcyCode, "bankruptcy-code", 1, DataColumnContentType.String, 391, 16),
				new FileColumnDefinition(FieldNames.ContractDate, "contract-date", 8, DataColumnContentType.OptionalDate_YYYYMMDD, 392, 17),
				new FileColumnDefinition(FieldNames.Filler1, "filler-1", 5, DataColumnContentType.String, 400, 18),
				new FileColumnDefinition(FieldNames.OptionalUseCode, "optional-use-code", 1, DataColumnContentType.String, 405, 19),
				new FileColumnDefinition(FieldNames.DeferralDate, "deferral-date", 8, DataColumnContentType.Date_YYYYMMDD, 406, 20),
				new FileColumnDefinition(FieldNames.JudgmentDate, "judgment-date", 8, DataColumnContentType.Date_YYYYMMDD, 414, 21),
				new FileColumnDefinition(FieldNames.RollCode, "roll-code", 1, DataColumnContentType.String, 422, 22),
				new FileColumnDefinition(FieldNames.StreetName, "street-name", 20, DataColumnContentType.String, 423, 23),
				new FileColumnDefinition(FieldNames.StreetNumber, "street-number", 6, DataColumnContentType.String, 443, 24),
				new FileColumnDefinition(FieldNames.QuarterPayFlag, "quarter-pay-flag", 1, DataColumnContentType.String, 449, 25),
				new FileColumnDefinition(FieldNames.SuitNumber, "suit-number", 16, DataColumnContentType.String, 450, 26),
				new FileColumnDefinition(FieldNames.Address3, "address3", 30, DataColumnContentType.String, 466, 27),
				new FileColumnDefinition(FieldNames.DeferralCode, "deferral-code", 1, DataColumnContentType.String, 496, 28),
				new FileColumnDefinition(FieldNames.RenditionFlag, "rendition-flag", 1, DataColumnContentType.String, 497, 29),
				new FileColumnDefinition(FieldNames.PropertyType1, "property-type-1", 1, DataColumnContentType.String, 498, 30),
				new FileColumnDefinition(FieldNames.PropertyType2, "property-type-2", 1, DataColumnContentType.String, 499, 31),
				new FileColumnDefinition(FieldNames.PropertyType3, "property-type-3", 1, DataColumnContentType.String, 500, 32),
				new FileColumnDefinition(FieldNames.PropertyType4, "property-type-4", 1, DataColumnContentType.String, 501, 33),
				new FileColumnDefinition(FieldNames.Filler2, "filler-2", 304, DataColumnContentType.String, 502, 34),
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