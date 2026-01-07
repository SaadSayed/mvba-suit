using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Xpertdoc.Extensions
{
	public static class GrammarExtensions
	{
        [NotNull]
        public static string ChoosePossessive<T>([CanBeNull] this IEnumerable<T> items, string singularPossessive, string pluralPossessive)
		{
			var localItems = items is null ? new List<T>() : items.Take(2).ToList();
			if (!localItems.Any())
			{
				return singularPossessive + "/" + pluralPossessive;
			}
			return localItems.Count > 1 ? pluralPossessive : singularPossessive;
		}

        [NotNull]
        public static string ChooseSingularOrPlural<T>([CanBeNull] this IEnumerable<T> items, string singularValue, string pluralValue)
		{
			var localItems = items is null ? new List<T>() : items.Take(2).ToList();
			if (!localItems.Any())
			{
				return singularValue + "/" + pluralValue;
			}
			return localItems.Count > 1 ? pluralValue : singularValue;
		}
	}
}