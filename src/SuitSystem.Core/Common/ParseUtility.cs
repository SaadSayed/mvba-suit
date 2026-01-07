using System;
using System.ComponentModel;
using System.Globalization;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common
{
	public static class ParseUtility
	{
		[Pure]
		public static int? Parse(string input)
		{
			return input.SafeParseInt32();
		}

		[Pure]
		public static decimal? ParseDecimal(string input, NumberStyles style)
		{
			return !decimal.TryParse(input, style, CultureInfo.CurrentCulture, out var value) ? (decimal?)null : value;
		}

		[Pure]
		public static decimal ParseDecimal(string input, NumberStyles style, decimal defaultValue)
		{
			return !decimal.TryParse(input, style, CultureInfo.CurrentCulture, out var value) ? defaultValue : value;
		}

		[Pure]
		public static ListSortDirection ParseSortDirection(string sortDirection)
		{
			if (string.IsNullOrEmpty(sortDirection))
			{
				return ListSortDirection.Ascending;
			}
			switch (sortDirection.ToLower())
			{
				case "desc":
				case "descending":
					return ListSortDirection.Descending;
				default:
					return ListSortDirection.Ascending;
			}
		}
	}
}