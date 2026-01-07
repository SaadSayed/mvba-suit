using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Dataload
{
	[UsedImplicitly]
	public class TrueAutomationTotalDataColumn
	{
		private static class FieldNames
		{
			public static readonly string EntityId = "entity_id";
			public static readonly string EntityCode = "entity_cd";
			public static readonly string TaxYear = "tax_year";
			public static readonly string BillCount = "bill_count";
			public static readonly string BaseMno = "base_mno";
			public static readonly string BaseIns = "base_ins";
			public static readonly string MnoDue = "mno_due";
			public static readonly string InsDue = "ins_due";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}

		private static readonly Dictionary<string, FileColumnDefinition> _fields;

		static TrueAutomationTotalDataColumn()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.EntityId,FieldNames.EntityId, 12, DataColumnContentType.Int, 0), 
				new FileColumnDefinition(FieldNames.EntityCode,FieldNames.EntityCode, 5, DataColumnContentType.String, 1),
				new FileColumnDefinition(FieldNames.TaxYear,FieldNames.TaxYear, 5, DataColumnContentType.Int, 2),
				new FileColumnDefinition(FieldNames.BillCount,FieldNames.BillCount, 12, DataColumnContentType.Int, 3),
				new FileColumnDefinition(FieldNames.BaseMno,FieldNames.BaseMno, 16, DataColumnContentType.Decimal, 4),
				new FileColumnDefinition(FieldNames.BaseIns,FieldNames.BaseIns, 16, DataColumnContentType.Decimal, 5),
				new FileColumnDefinition(FieldNames.MnoDue,FieldNames.MnoDue, 16, DataColumnContentType.Decimal, 6),
				new FileColumnDefinition(FieldNames.InsDue,FieldNames.InsDue, 16, DataColumnContentType.Decimal, 7)
			};
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			_fields = dict;
		}

		private static FileColumnDefinition GetField(string key)
		{
			return _fields[key];
		}

		public static bool IsEndOfLineIndex(int index)
		{
			return index == GetField(FieldNames.EndOfLine).ZeroBasedStartingColumn;
		}
	}
}