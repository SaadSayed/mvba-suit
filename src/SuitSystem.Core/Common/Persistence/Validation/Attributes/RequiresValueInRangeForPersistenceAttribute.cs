using System;

namespace SuitSystem.Core.Common.Persistence.Validation.Attributes
{
	/// <summary>
	///     Indicates the min and max value that can be set into the property
	/// </summary>
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class RequiresValueInRangeForPersistenceAttribute : Attribute
	{
		public RequiresValueInRangeForPersistenceAttribute(int minValue, int maxValue)
		{
			MinValue = minValue;
			MaxValue = maxValue;
		}

		public int MaxValue { get; }

		public int MinValue { get; }
	}
}