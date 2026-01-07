using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public static class PAndAOwnershipCollectionCodeFileDataColumn
	{
		public static class FieldNames
		{
			public static readonly string Id = "Id";
			public static readonly string ParcelId = "ParcelId";
			public static readonly string OwnershipSequence = "OwnershipSequence";
			public static readonly string OwnershipId = "OwnershipId";
			public static readonly string Code = "Code";
			public static readonly string Number = "Number";
			public static readonly string YearFrom = "YearFrom";
			public static readonly string YearTo = "YearTo";
			public static readonly string IsJudgment = "IsJudgment";
			public static readonly string IsSuit = "IsSuit";
			public static readonly string IsBankruptcy = "IsBankruptcy";
			public static readonly string IsOther = "IsOther";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;

		}

		static PAndAOwnershipCollectionCodeFileDataColumn()
		{ 
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.Id, "id", 19, DataColumnContentType.Int, 1,0),
				new FileColumnDefinition(FieldNames.ParcelId, "parcel_id", 19, DataColumnContentType.Int, 20,1),
				new FileColumnDefinition(FieldNames.OwnershipSequence, "ownership_sequence", 11, DataColumnContentType.Int, 39,2),
				new FileColumnDefinition(FieldNames.OwnershipId, "ownership_id", 19, DataColumnContentType.Int, 50,3),
				new FileColumnDefinition(FieldNames.Code, "code", 10, DataColumnContentType.String, 69,4),
				new FileColumnDefinition(FieldNames.Number, "number", 15, DataColumnContentType.String, 79,5),
				new FileColumnDefinition(FieldNames.YearFrom, "year_from", 11, DataColumnContentType.YearOrZeroesWith7LeadingZeroes, 94,6),
				new FileColumnDefinition(FieldNames.YearTo, "year_to", 11, DataColumnContentType.YearOrZeroesWith7LeadingZeroes, 105,7),
				new FileColumnDefinition(FieldNames.IsJudgment, "is_judgement", 1, DataColumnContentType.YN, 116,8),
				new FileColumnDefinition(FieldNames.IsSuit, "is_suit", 1, DataColumnContentType.YN, 117,9),
				new FileColumnDefinition(FieldNames.IsBankruptcy, "is_bankruptcy", 1, DataColumnContentType.YN, 118,10),
				new FileColumnDefinition(FieldNames.IsOther, "is_other", 1, DataColumnContentType.YN, 119,11),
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
	}
}