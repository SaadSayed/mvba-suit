using JetBrains.Annotations;

// ReSharper disable CheckNamespace

namespace System
// ReSharper restore CheckNamespace
{
	public static class ObjectExtensions
	{
		[CanBeNull]
		public static object DbNullToNull([CanBeNull] this object input)
		{
			return input == DBNull.Value ? null : input;
		}

		[NotNull]
		public static object NullToDBNull<T>([CanBeNull] this T? input) where T : struct
		{
			// ReSharper disable once MergeConditionalExpression
			return input ?? (object)DBNull.Value;
		}

		[NotNull]
		public static object NullToDBNull([CanBeNull] this object input)
		{
			return input ?? DBNull.Value;
		}
	}
}