using System.Collections.Generic;
using System.Linq;

using MvbaCore;

// ReSharper disable IdentifierTypo

namespace SuitSystem.Core.Common.Dataload
{
	public static class PAndAParcelMineralValueFileDataColumn
	{
		private static class FieldNames
		{
			public static readonly string Id = "Id";
			public static readonly string ParcelId = "ParcelId";
			public static readonly string Jurisdiction = "Jurisdiction";
			public static readonly string JurisdictionSequence = "JurisdictionSequence";
			public static readonly string MarketValue = "MarketValue";
			public static readonly string FreeportValue = "FreeportValue";
			public static readonly string AbatementValue = "AbatementValue";
			public static readonly string TransferValue = "TransferValue";
			public static readonly string UnknownValue = "UnknownValue";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}

		static PAndAParcelMineralValueFileDataColumn()
		{ 
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.Id, "id", 19, DataColumnContentType.Int, 1,0),
				new FileColumnDefinition(FieldNames.ParcelId, "parcel_id", 19, DataColumnContentType.Int, 20,1),
				new FileColumnDefinition(FieldNames.Jurisdiction, "jurisdiction", 10, DataColumnContentType.String, 39,2),
				new FileColumnDefinition(FieldNames.JurisdictionSequence, "jurisdiction_sequence", 11, DataColumnContentType.Int, 49,3),
				new FileColumnDefinition(FieldNames.MarketValue, "market_value", 19, DataColumnContentType.Decimal, 60,4),
				new FileColumnDefinition(FieldNames.FreeportValue, "freeport_value", 19, DataColumnContentType.Decimal, 79,5),
				new FileColumnDefinition(FieldNames.AbatementValue, "abatement_value", 19, DataColumnContentType.Decimal, 98,6),
				new FileColumnDefinition(FieldNames.TransferValue, "transfer_value", 19, DataColumnContentType.Decimal, 117,7),
				new FileColumnDefinition(FieldNames.UnknownValue, "unknown_value", 19, DataColumnContentType.Decimal, 136,8),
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

		private static FileColumnDefinition GetField(string key)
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