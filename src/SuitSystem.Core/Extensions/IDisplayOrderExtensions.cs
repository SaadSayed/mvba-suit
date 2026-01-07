using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Extensions
{
	public static class IDisplayOrderExtensions
	{
		private static List<T> AddItemIfItDoesNotExist<T>(IEnumerable<T> items, T thisItem) where T : IDisplayOrder
		{
			var list = items.ToList();
			if (!list.Exists(x => x.DisplayOrderNumber == thisItem.DisplayOrderNumber))
			{
				list.Add(thisItem);
			}
			return list;
		}

		private static T GetPreviousOrNextFromOrderedList<T>(Func<IEnumerable<T>, IEnumerable<T>> sortItems, IEnumerable<T> items, T thisItem, T @default) where T: IDisplayOrder
		{
			var list = sortItems(items).ToList();
			var itemIndex = list.FindIndex(x => x.DisplayOrderNumber == thisItem.DisplayOrderNumber);
			if (itemIndex == -1 || /*itemIndex == 0 && */ list.Count == 1)
			{
				return @default;
			}
			list.Add(list[0]); // makes the list loop by having the last item point to the first
			return list[itemIndex + 1];
		}

		public static T Next<T>(this IEnumerable<T> items, T thisItem, T @default) where T : IDisplayOrder
		{
            return GetPreviousOrNextFromOrderedList(SortItems, AddItemIfItDoesNotExist(items, thisItem), thisItem, @default);
            IEnumerable<T> SortItems(IEnumerable<T> x) => x.OrderBy(y => y.DisplayOrderNumber);
        }

		public static void NormalizeDisplayOrderNumbers<T>([NotNull] this IList<T> items) where T : class, IDisplayOrder
		{
			if (!items.Any())
			{
				return;
			}
			var newItems = items.Where(x => x.DisplayOrderNumber == 0);
			var highest = items.Max(x => x.DisplayOrderNumber) + 1;
			newItems.ForEach(x => x.DisplayOrderNumber = highest++);

			var itemType = items.First().GetType();
			IEnumerable<T> orderedItems;
			if (typeof(ICanBeDismissed).IsAssignableFrom(itemType))
			{
				orderedItems = items
					.Select(x => new
					 {
						 Key = x.TryCastTo<ICanBeDismissed>().Inactive ? 9 : 0,
						 Item = x
					 })
					.OrderBy(x => x.Key)
					.ThenBy(x => x.Item.DisplayOrderNumber)
					.Select(x => x.Item)
					.ToList();
			}
			else if (typeof(ICanBeDeactivated).IsAssignableFrom(itemType))
			{
				orderedItems = items
					.Select(x => new
					 {
						 Key = x.TryCastTo<ICanBeDeactivated>().Inactive ? 9 : 0,
						 Item = x
					 })
					.OrderBy(x => x.Key)
					.ThenBy(x => x.Item.DisplayOrderNumber)
					.Select(x => x.Item)
					.ToList();
			}
            else if (typeof(ICanBeWithdrawn).IsAssignableFrom(itemType))
            {
                orderedItems = items
                    .Select(x => new
                    {
                        Key = x.TryCastTo<ICanBeWithdrawn>().Withdrawn ? 9 : 0,
                        Item = x
                    })
                    .OrderBy(x => x.Key)
                    .ThenBy(x => x.Item.DisplayOrderNumber)
                    .Select(x => x.Item)
                    .ToList();
            }
			else
			{
				orderedItems = items
					.OrderBy(x => x.DisplayOrderNumber)
					.ToList();
			}
			var displayOrderNumber = 1;
			foreach (var item in orderedItems)
			{
				item.DisplayOrderNumber = displayOrderNumber++;
			}
		}

		public static T Previous<T>(this IEnumerable<T> items, T thisItem, T @default) where T : IDisplayOrder
		{
            return GetPreviousOrNextFromOrderedList(SortItems, AddItemIfItDoesNotExist(items, thisItem), thisItem, @default);
            IEnumerable<T> SortItems(IEnumerable<T> x) => x.OrderByDescending(y => y.DisplayOrderNumber);
        }
	}
}