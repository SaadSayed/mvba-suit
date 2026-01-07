using System;
using System.Collections.Generic;
using System.Linq;

namespace SuitSystem.Tests.Core.Extensions
{
	public static class IEnumerableExtensions
	{
		private static readonly Random _rand = new Random();

		/// <summary>
		/// http://stackoverflow.com/questions/3645644/whats-your-favorite-linq-to-objects-operator-which-is-not-built-in/3646859#3646859
		/// </summary>
		public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> source)
		{
			var items = source?.ToArray() ?? Array.Empty<T>();

			for (var i = 0; i < items.Length; i++)
			{
				var toReturn = _rand.Next(i, items.Length);
				yield return items[toReturn];
				items[toReturn] = items[i];
			}
		}
	}
}