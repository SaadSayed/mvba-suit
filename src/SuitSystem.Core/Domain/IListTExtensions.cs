using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Extensions;
// ReSharper disable MemberCanBePrivate.Global

namespace SuitSystem.Core.Domain
{
	public static class IListTExtensions
	{
		public static int LastIndex<T>(this IList<T> list)
		{
			return list.Count - 1;
		}

		private static void AfterListChanges<T>(this IList<T> list) where T : class
		{
			if (typeof(IDisplayOrder).IsAssignableFrom(typeof(T)))
			{
				if (list.Any())
				{
					list.Cast<IDisplayOrder>().ToList().NormalizeDisplayOrderNumbers();
				}
			}
		}

		//https://stackoverflow.com/questions/16382881/trying-to-convert-ilist-to-list-in-order-to-addrange
		public static IList<T> AddRange<T>([NotNull] this IList<T> list, [NotNull] IEnumerable<T> range)
			where T : class
		{
			foreach (var r in range)
			{
				list.Add(r);
			}

			return list;
		}

// ReSharper disable ParameterTypeCanBeEnumerable.Global
public static bool BeforeAddItem<T>(this IList<T> list, T item, Func<T,bool> setParent) where T : class, ICanHaveNaturalKeys
// ReSharper restore ParameterTypeCanBeEnumerable.Global
		{
			return list.BeforeAddItem(item, setParent, true);
		}

		private static bool BeforeAddItem<T>(
			[NotNull] this IEnumerable<T> list,
			[CanBeNull] T item,
			[NotNull] Func<T,bool> setParent,
			bool reorderAfterAddOrRemove) where T : class, ICanHaveNaturalKeys
		{
			if (item?.HasOnlyDefaultNaturalKeys() != false)
			{
				return false;
			}
			if (!setParent(item) || list.Any(item.Equals))
			{
				return false;
			}

			if (reorderAfterAddOrRemove)
			{
				if (typeof(IDisplayOrder).IsAssignableFrom(typeof(T)))
				{
					((IDisplayOrder)item).DisplayOrderNumber = ushort.MaxValue;
				}
			}

			return true;
		}

// ReSharper disable ParameterTypeCanBeEnumerable.Global
		public static bool BeforeRemoveItem<T>(this IList<T> list, T item, Action<T> setParentToNull) where T : class
// ReSharper restore ParameterTypeCanBeEnumerable.Global
		{
			var beforeRemoveItem = list.Any(item.Equals);
			if (beforeRemoveItem)
			{
				setParentToNull(item);
			}
			return beforeRemoveItem;
		}

		public static IPersistentList<T> SetupBeforeAndAfterActions<T>(
			this IList<T> value,
			Func<T,bool> setParent,
			Action<T> setParentToNull)
			where T : class, ICanHaveNaturalKeys
		{
			return value.SetupBeforeAndAfterActions(setParent, setParentToNull, true);
		}

		public static IPersistentList<T> SetupBeforeAndAfterActions<T>(
			this IList<T> value,
			Func<T,bool> setParent,
			Action<T> setParentToNull,
			bool reorderAfterAddOrRemove)
			where T : class, ICanHaveNaturalKeys
		{
			var list = new PersistentList<T>(value)
			           {
				           BeforeAdd = (l, x) => l.BeforeAddItem(x, setParent, reorderAfterAddOrRemove),
				           BeforeRemove = (l, x) => l.BeforeRemoveItem(x, setParentToNull)
			           };
			if (reorderAfterAddOrRemove)
			{
				if (typeof(IDisplayOrder).IsAssignableFrom(typeof(T)))
				{
					list.AfterAdd = AfterListChanges;
					list.AfterRemove = AfterListChanges;
				}
			}
			return list;
		}

		public static IPersistentList<T> SetupManyToManyBeforeAndAfterActions<T>(this IList<T> value) where T : class, ICanHaveNaturalKeys
		{
			return value.SetupBeforeAndAfterActions(x => true, x => { }, false);
		}

		public static IPersistentList<T> SetupManyToManyBeforeAndAfterActions<T>(this IList<T> value, Action cascadeIfLast) where T : class, ICanHaveNaturalKeys
		{
			return value.SetupBeforeAndAfterActions(x => true, x => cascadeIfLast(), false);
		}

		[NotNull]
		public static IEnumerable<Range<T>> ToRanges<T>([NotNull] this IList<T> items, [NotNull] Func<T, int> getRangeStartValue, int lastRangeEndValue)
		{
			if (!items.Any())
			{
				return new List<Range<T>>();
			}
			var ranges = items.Take(items.LastIndex())
				.Select((x, i) => new Range<T>
				  {
					  Start = getRangeStartValue(x),
					  End = getRangeStartValue(items[i + 1]) - 1,
					  Payload = x
				  })
				.ToList();
			var last = items.Last();
			ranges.Add(new Range<T>
			           {
				           Start = getRangeStartValue(last),
				           End = lastRangeEndValue,
				           Payload = last
			           });
			return ranges;
		}

		public static string ChooseSingularOrPlural<T>(IList<T> list, string ifSingular, string ifPlural)
		{
			return list.Count.ChooseSingularOrPlural(ifSingular, ifPlural);
		}
	}
}