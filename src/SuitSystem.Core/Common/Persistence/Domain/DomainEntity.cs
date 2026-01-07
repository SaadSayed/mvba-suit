using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation;

namespace SuitSystem.Core.Common.Persistence.Domain
{

    public class BasicDomainEntity
	{
	}

	public class DomainEntity : BasicDomainEntity, IPersistent, IValidatableObject, ICanHaveNaturalKeys
	{
        private static readonly IDictionary<Type, IEnumerable<PropertyInfo>> _naturalKeysCache = new Dictionary<Type, IEnumerable<PropertyInfo>>();
        private static readonly object _cacheLock = new object();

        IEnumerable<PropertyInfo> ICanHaveNaturalKeys.GetKeys()
		{
			return GetNaturalKeys();
		}

		public virtual int Id { get; set; }

        public virtual IEnumerable<PropertyInfo> GetNaturalKeys()
        {
            var type = GetType();

            // Use TryGetValue first for lock-free read access (99% of calls)
            // ReSharper disable once InconsistentlySynchronizedField
            if (_naturalKeysCache.TryGetValue(type, out var propertyInfos))
            {
                return propertyInfos;
            }

            // If not found, use a process-wide static lock only for the write operation.
            // Locking on a private static readonly field is the correct pattern.
            lock (_cacheLock)
            {
                // Double-check locking: check again inside the lock, as another thread might
                // have inserted the value while this thread was waiting for the lock.
                if (_naturalKeysCache.TryGetValue(type, out propertyInfos))
                {
                    return propertyInfos;
                }

                // Perform the expensive reflection and store the result
                propertyInfos = this.GetPropertiesWithAttribute<DomainEntity, NaturalKeyAttribute>().ToArray();
                _naturalKeysCache.Add(type, propertyInfos);

                return propertyInfos;
            }
        }
    }

	public class DomainEntity<T> : DomainEntity, IEquatable<T>
		where T : DomainEntity<T>
	{
		private const int RandomPrimeNumber = 397;
		private int? _hashCode;

		public virtual bool Equals(T objectToCompareWith)
		{
			if (objectToCompareWith is null)
			{
				return false;
			}

			if (ReferenceEquals(this, objectToCompareWith))
			{
				return true;
			}

			// this is applicable for nHibernate only to handle nHibernate proxy objects
			if (!GetType().IsAssignableFrom(objectToCompareWith.GetObjectType()))
			{
				return false;
			}

			return !IsTransient() && !objectToCompareWith.IsTransient()
				? objectToCompareWith.Id.Equals(Id)
				: CompareNaturalKeys(objectToCompareWith);
		}

		private int CalculateHashCodeBasedOnNaturalKeys(int hashCode, int primeNumber)
		{
			return GetNaturalKeys()
				.Select(property => property.GetValue(this, null))
				.Where(value => value != null) // *** do not replace != with is check here
				.Aggregate(hashCode, (current, value) => current * primeNumber ^ value.GetHashCode());
		}

		private bool CompareNaturalKeys(DomainEntity<T> model)
		{
			var enumerable = from property in GetNaturalKeys()
				let x = property.GetValue(this, null)
				let y = property.GetValue(model, null)
				where y == null != (x == null) || x != null && !x.Equals(y) // *** do not replace == with is here
				select x;
			var matches = enumerable.ToList();
			return !matches.Any();
		}

		public override bool Equals(object other)
		{
			var objectToCompareWith = other as T;
			return Equals(objectToCompareWith);
		}

		// returns the real type to handle nHibernate proxy objects

		public override int GetHashCode()
		{
			// use the _hashcode if it has already been calculated
			if (_hashCode.HasValue)
			{
				return _hashCode.Value;
			}

			// if the object is transient then calculate hashcode based on natural keys if it exists 
			// or just get the hashcode of the base object
			if (IsTransient())
			{
				_hashCode = GetNaturalKeys().Any()
					? CalculateHashCodeBasedOnNaturalKeys(GetType().GetHashCode(), RandomPrimeNumber)
					: base.GetHashCode();

				return _hashCode.Value;
			}
			// Objects are not transient, so calculate hashcode based on the Id
			_hashCode = GetType().GetHashCode() * RandomPrimeNumber ^ Id.GetHashCode();
			return _hashCode.Value;
		}

		public virtual Type GetObjectType()
		{
			return GetType();
		}

		private bool IsTransient()
		{
			return Id == 0;
		}

		public static bool operator ==([CanBeNull] DomainEntity<T> a, [CanBeNull] DomainEntity<T> b)
		{
			// This method source: http://msdn.microsoft.com/en-us/library/ms173147(VS.80).aspx

			// If both are null, or both are same instance, return true.
			if (ReferenceEquals(a, b))
			{
				return true;
			}

			// If one is null, but not both, return false.
			if (a is null || b is null)
			{
				return false;
			}

			// Return true if the fields match:
			return a.Equals((T)b);
		}

		public static bool operator !=(DomainEntity<T> a, DomainEntity<T> b)
		{
			// This method source: http://msdn.microsoft.com/en-us/library/ms173147(VS.80).aspx			
			return !(a == b);
		}
	}
}