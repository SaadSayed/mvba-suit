using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SuitSystem.Core.Common.Persistence.Domain
{
    public class Component : ICanHaveNaturalKeys
    {
        // 1. Static, process-wide cache for reflection results.
        private static readonly IDictionary<Type, IEnumerable<PropertyInfo>> _componentKeysCache = new Dictionary<Type, IEnumerable<PropertyInfo>>();

        // 2. A private static object for process-wide locking.
        private static readonly object _cacheLock = new object();

        IEnumerable<PropertyInfo> ICanHaveNaturalKeys.GetKeys()
        {
            return GetComponentKeys();
        }

        public virtual IEnumerable<PropertyInfo> GetComponentKeys()
        {
            return GetComponentKeys(GetType());
        }

        // ReSharper disable once MemberCanBeMadeStatic.Global
        protected IEnumerable<PropertyInfo> GetComponentKeys(Type type)
        {
            // 1. Check outside the lock for fast read access (the vast majority of calls)
            // ReSharper disable once InconsistentlySynchronizedField
            if (_componentKeysCache.TryGetValue(type, out var propertyInfos))
            {
                return propertyInfos;
            }

            // 2. Lock only if the value is not found.
            lock (_cacheLock)
            {
                // 3. Double-check locking: check again inside the lock
                if (_componentKeysCache.TryGetValue(type, out propertyInfos))
                {
                    return propertyInfos;
                }

                // 4. Perform the expensive reflection and store the result
                propertyInfos = AttributeExtensions.GetTypePropertiesWithAttribute<ComponentKeyAttribute>(type).ToList();

                _componentKeysCache.Add(type, propertyInfos);

                return propertyInfos;
            }
        }
    }

    public class Component<T> : Component, IEquatable<T>
        where T : Component<T>
    {
        private const int RandomPrimeNumber = 397;
        private int? _hashCode;

        public virtual bool Equals(T objectToCompareWith)
        {
            if (ReferenceEquals(this, objectToCompareWith))
            {
                return true;
            }

            if (objectToCompareWith is null)
            {
                return false;
            }

            return CompareComponentKeys(objectToCompareWith);
        }

        private int CalculateHashCodeBasedOnComponentKeys(int hashCode, int primeNumber)
        {
            return GetComponentKeys()
                .Select(property => property.GetValue(this, null))
                .Where(value => value != null) // *** do not replace != with is check here
                .Aggregate(hashCode, (current, value) => (current * primeNumber) ^ value.GetHashCode());
        }

        private bool CompareComponentKeys(Component<T> model)
        {
            return !(from property in GetComponentKeys(typeof(T))
                let x = property.GetValue(this, null)
                let y = property.GetValue(model, null)
                where (x != null || y != null) && (x == null || !x.Equals(y)) // *** do not replace == with is here
                select x).Any();
        }

        public override bool Equals(object other)
        {
            var objectToCompareWith = other as T;
            return Equals(objectToCompareWith);
        }

        public override int GetHashCode()
        {
            // use the _hashcode if it has already been calculated
            if (_hashCode.HasValue)
            {
                return _hashCode.Value;
            }

            _hashCode = GetComponentKeys().Any()
                ? CalculateHashCodeBasedOnComponentKeys(GetType().GetHashCode(), RandomPrimeNumber)
                : base.GetHashCode();

            return _hashCode.Value;
        }
    }
}