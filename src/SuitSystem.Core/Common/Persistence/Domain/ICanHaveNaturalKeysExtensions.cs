using System;
using System.Collections;
using System.Linq;

namespace SuitSystem.Core.Common.Persistence.Domain
{
	public static class ICanHaveNaturalKeysExtensions
	{
		public static bool HasOnlyDefaultNaturalKeys(this ICanHaveNaturalKeys item)
		{
			var keys = item.GetKeys().ToList();
			if (!keys.Any())
			{
				return false;
			}

			foreach (var key in keys)
			{
				var value = key.GetValue(item, null);
				if (key.PropertyType.IsValueType)
				{
					var instance = Activator.CreateInstance(key.PropertyType);
					if (!value.Equals(instance))
					{
						return false;
					}
				}
				else if (!(value is null))
				{
					if (value is ICollection collection)
					{
						if (collection.Count > 0)
						{
							return false;
						}
						continue;
					}

					if (value is ICanHaveNaturalKeys keyedEntity)
					{
						if (!keyedEntity.HasOnlyDefaultNaturalKeys())
						{
							return false;
						}
						continue;
					}

					return false;
				}
			}
			return true;
		}
	}
}