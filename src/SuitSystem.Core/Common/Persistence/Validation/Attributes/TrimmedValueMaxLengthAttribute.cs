using System;

namespace SuitSystem.Core.Common.Persistence.Validation.Attributes
{
	/// <summary>
	///     Indicates the max length of the value that can be set into the property once trimmed
	/// </summary>
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class TrimmedValueMaxLengthAttribute : Attribute
	{
		public TrimmedValueMaxLengthAttribute(int maxLength)
		{
			MaxLength = maxLength;
		}

		public int MaxLength { get; }
	}
}