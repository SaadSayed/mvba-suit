using System.Collections.Generic;
using System.Reflection;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Persistence.Validation
{
	public interface IValidatableObject
	{
		[NotNull]
		IEnumerable<PropertyInfo> GetNaturalKeys();
	}
}