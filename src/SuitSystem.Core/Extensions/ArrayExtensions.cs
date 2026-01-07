using System;

using JetBrains.Annotations;

namespace SuitSystem.Core.Extensions
{
	public static class ArrayExtensions
	{
		public static int IndexOf<T>([NotNull] this T[] items, T value)
		{
			return Array.IndexOf(items, value);
		}
	}
}