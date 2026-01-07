using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Xpertdoc.Extensions.Domain
{
	public static class TractExtensions
	{
		public static IList<int> GetSortedDisplayOrderNumbers(this IEnumerable<Tract> tracts)
		{
			return tracts
				.Select(tract => tract.DisplayOrderNumber)
				.OrderBy(x => x)
				.ToList();
		}
	}
}