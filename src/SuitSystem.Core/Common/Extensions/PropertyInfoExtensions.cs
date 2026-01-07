using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Extensions
{
    [UsedImplicitly]
    public static class PropertyInfoExtensions
    {
        private static readonly ConcurrentDictionary<(PropertyInfo, bool), IList<Attribute>> AttributeCache = new ConcurrentDictionary<(PropertyInfo, bool), IList<Attribute>>();
        [NotNull]
        public static IList<Attribute> GetAllCustomAttributesIncludingFromInterfaces([NotNull] this PropertyInfo property, bool inherit = true)
        {
            // Use a cache to avoid redundant reflection
            return AttributeCache.GetOrAdd((property, inherit), key =>
            {
                var (prop, inheritFlag) = key;
                var attributes = new HashSet<Attribute>(prop.GetCustomAttributes(true).Cast<Attribute>());
                if (!inheritFlag)
                {
                    return attributes.ToList();
                }
                var containingType = prop.DeclaringType;
                if (containingType is null)
                {
                    return attributes.ToList();
                }
                foreach (var interfaceType in containingType.GetInterfaces())
                {
                    var interfaceProperty = interfaceType.GetProperty(prop.Name, prop.PropertyType);
                    if (interfaceProperty is null)
                    {
                        continue;
                    }
                    foreach (var attr in interfaceProperty.GetCustomAttributes(true).Cast<Attribute>())
                    {
                        attributes.Add(attr);
                    }
                }
                return attributes.ToList();
            });
        }

    }
}
