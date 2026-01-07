using System;
using System.Collections.Generic;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Extensions
{
	public static class TExtensions
	{
		public static TReturn ConvertIfNotNull<TItem, TReturn>([CanBeNull] this TItem item, [NotNull] Func<TItem, TReturn> getPropertyValue, TReturn defaultValue) where TItem : class
		{
			return item is null ? defaultValue : getPropertyValue(item);
		}

		public static T? ToNullableValue<T>(this T value) where T : struct
		{
			return Comparer<T>.Default.Compare(value, default(T)) == 0 ? (T?)null : value;
		}

		public static T[] ToSingleItemArray<T>(this T item)
		{
			return new[] { item };
		}
	}
}