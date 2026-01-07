using System;

namespace SuitSystem.Core.Common.Dataload
{
	public static class DataloadAccountTaxRecordExtensions
	{
		public static DateTime? TryParseDateTime(this DataloadAccountTaxRecord record, string value)
		{
			return DateTime.TryParse(value, out var result) ? (DateTime?)result : null;
		}

		public static decimal TryParseDecimal(this DataloadAccountTaxRecord record, string value, decimal defaultValue = 0)
		{
			return decimal.TryParse(value, out var result) ? result : defaultValue;
		}

		public static int ParseId(this DataloadAccountTaxRecord record, string value, int defaultValue = 0)
		{
			return int.TryParse(value, out var result) ? result : defaultValue;
		}

		public static int? ParseInt(this DataloadAccountTaxRecord record, string value)
		{
			return int.TryParse(value, out var result) ? result : (int?)null;
		}
		public static decimal? ParseDecimal(this DataloadAccountTaxRecord record, string value)
		{
			return decimal.TryParse(value, out var result) ? result : (decimal?)null;
		}
	}
}