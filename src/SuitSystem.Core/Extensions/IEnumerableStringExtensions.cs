using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Common.Extensions;

namespace SuitSystem.Core.Extensions
{
	public static class IEnumerableStringExtensions
	{
		public static string ToYearRange(this IEnumerable<string> years)
		{
			return years.Where(x=>x.Length > 0).Select(int.Parse).ToList().GroupNumbersAsText();
		}
	}
}