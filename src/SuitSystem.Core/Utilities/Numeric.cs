using System;

namespace SuitSystem.Core.Utilities
{
	public static class Numeric
	{
		public static int IntegerPercentage(int numerator, int denominator)
		{
			if (numerator == 0)
			{
				return 0;
			}

			if (denominator == 0)
			{
				return 100;
			}
			var changed = 100 * numerator / denominator;
			return Math.Max(changed, 1);
		}
	}
}