using System;

namespace SuitSystem.Core.Common.Persistence.Validation.Attributes
{
	/// <summary>
	///     Indicates the value that can be set into the property must be non-null in order for
	///     the object to be persistable
	/// </summary>
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class RequiresNonNullValueForPersistenceAttribute : Attribute
	{
	}
}