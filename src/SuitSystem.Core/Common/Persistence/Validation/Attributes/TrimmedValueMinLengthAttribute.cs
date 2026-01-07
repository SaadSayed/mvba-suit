using System;

namespace SuitSystem.Core.Common.Persistence.Validation.Attributes
{
	/// <summary>
	///     Indicates the min length of the value that can be set into the property once trimmed
	/// </summary>
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class TrimmedValueMinLengthAttribute : Attribute
	{
		public TrimmedValueMinLengthAttribute(int minLength)
		{
			MinLength = minLength;
		}

		public int MinLength { get; }
	}
}