using System.Collections.Generic;
using System.Reflection;

namespace SuitSystem.Core.Common.Persistence.Domain
{
	public interface ICanHaveNaturalKeys
	{
		IEnumerable<PropertyInfo> GetKeys();
	}
}