using JetBrains.Annotations;

// ReSharper disable CheckNamespace

namespace System
// ReSharper restore CheckNamespace
{
	public static class ConversionExtensions
	{
		public static DateTime ToDateTime([CanBeNull] this object input)
		{
			if (input.DbNullToNull() is null)
			{
				throw new ArgumentNullException(nameof(input), "cannot create a DateTime from null");
			}
			return Convert.ToDateTime(input);
		}

		public static decimal ToDecimal([CanBeNull] this object input)
		{
			if (input.DbNullToNull() is null)
			{
				throw new ArgumentNullException(nameof(input), "cannot create a decimal from null");
			}
			return Convert.ToDecimal(input);
		}

		public static int ToInt32([CanBeNull] this object input)
		{
			if (input.DbNullToNull() is null)
			{
				throw new ArgumentNullException(nameof(input), "cannot create an int from null");
			}
			return Convert.ToInt32(input);
		}

        [CanBeNull]
        public static DateTime? ToNullableDateTime([CanBeNull] this object input)
		{
			if (input.DbNullToNull() is null)
			{
				return null;
			}
			return Convert.ToDateTime(input);
		}
	}
}