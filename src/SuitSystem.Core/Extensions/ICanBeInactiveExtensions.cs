using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Extensions
{
	public static class ICanBeInactiveExtensions
	{
		public static IEnumerable<T> WhereActiveOrInUse<T>(this IEnumerable<T> items, params T[] inUseItems) where T : class, ICanBeInactive
		{
			var idsOfItemsInUse = inUseItems is null ? new HashSet<int>() : inUseItems.Where(x => !(x is null)).Select(x => x.Id).ToHashSet();
			return items.Where(x => !x.Inactive || idsOfItemsInUse.Contains(x.Id));
		}
	}
}