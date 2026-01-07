using System;
using System.Collections.Concurrent;
using System.Linq;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Persistence.Domain
{
	public static class RavenDbCollectionName
	{
        private static readonly ConcurrentDictionary<Type, string> CachedCollectionNames = new ConcurrentDictionary<Type, string>();

        public static string GetFor(Type type)
        {
            return CachedCollectionNames.GetOrAdd(type, t =>
            {
                var descriptionAttribute = t.GetCustomAttributes(false)
                    .OfType<RavenDbCollectionNameAttribute>()
                    .FirstOrDefault();

                return descriptionAttribute?.ToString() ?? t.Name;
            });
        }

        public static string ToFullyQualifiedRavenDbId<T>(this int id) where T : RavenAggregateRoot
		{
			return ToFullyQualifiedRavenDbId(id, typeof(T));
		}

		public static string ToFullyQualifiedRavenDbId<T>(this string id)
		{
			return ToFullyQualifiedRavenDbId(id, typeof(T));
		}

		public static string ToFullyQualifiedRavenDbId(this int id, Type type)
		{
			return $"{GetFor(type)}/{id}";
		}

		private static string ToFullyQualifiedRavenDbId(this string id, Type type)
		{
			var prefix = GetFor(type);
			if (id.StartsWith(prefix))
			{
				return id;
			}
			return $"{prefix}/{id}";
		}
	}

	[AttributeUsage(AttributeTargets.Class)]
	[UsedImplicitly]
	public class RavenDbCollectionNameAttribute : Attribute
	{
		// ReSharper disable once MemberCanBePrivate.Global
		public string CollectionName { get; }

		public RavenDbCollectionNameAttribute(string collectionName)
		{
			CollectionName = collectionName;
		}

		public override string ToString()
		{
			return CollectionName;
		}
	}
}