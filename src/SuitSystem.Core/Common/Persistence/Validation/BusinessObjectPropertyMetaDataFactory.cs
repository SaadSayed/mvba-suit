using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

using JetBrains.Annotations;

using MvbaCore;
using MvbaCore.Interfaces;

// ReSharper disable MemberCanBePrivate.Global

namespace SuitSystem.Core.Common.Persistence.Validation
{
    public class BusinessObjectPropertyMetaDataFactory : IBusinessObjectPropertyMetaDataFactory
	{
        [NotNull]
		private static readonly Dictionary<string, PropertyMetaData> MetaData = new Dictionary<string, PropertyMetaData>();

		[NotNull]
		public IEnumerable<IPropertyMetaData> GetProperties<T>()
		{
			var properties = typeof(T).GetProperties();
			return properties
				.Where(propertyInfo => propertyInfo.CanRead && propertyInfo.CanWrite)
				.Select(GetFor<T>).ToList();
		}

		[NotNull]
		public IPropertyMetaData GetFor<TReturn>(Expression<Func<TReturn>> property)
		{
			var key = GetKey(property);
			var propertyMetaData = GetPropertyMetaData(key, () => PropertyMetaData.From(property));
			return propertyMetaData;
		}

		[NotNull]
		public IPropertyMetaData GetFor<T>(string propertyName)
		{
			var key = GetKey<T>(propertyName);
			var propertyMetaData = GetPropertyMetaData(key, () => PropertyMetaData.From<T>(propertyName));
			return propertyMetaData;
		}

		[NotNull]
		public IPropertyMetaData GetFor<T, TReturn>(Expression<Func<T, TReturn>> property)
		{
			var key = GetKey(property);
			var propertyMetaData = GetPropertyMetaData(key, () => PropertyMetaData.From(property));
			return propertyMetaData;
		}

		[NotNull]
		// ReSharper disable once MemberCanBeMadeStatic.Global
		public IPropertyMetaData GetFor<T>(PropertyInfo propertyInfo)
		{
			var key = GetKey<T>(propertyInfo.Name);
			var propertyMetaData = GetPropertyMetaData(key, () => PropertyMetaData.From<T>(propertyInfo));
			return propertyMetaData;
		}

		private static string GetKey<TReturn>(Expression<Func<TReturn>> property)
		{
			var propertyName = Reflection.GetPropertyName(property);
			var businessObject = ((MemberExpression)property.Body).Expression.Type;
			return businessObject.FullName + "." + propertyName;
		}

		private static string GetKey<T>(string propertyName)
		{
			var type = typeof(T);
			return type.FullName + "." + propertyName;
		}

		private static string GetKey<T, TReturn>(Expression<Func<T, TReturn>> property)
		{
			var propertyName = Reflection.GetPropertyName(property);
			var businessObject = ((MemberExpression)property.Body).Expression.Type;
			return businessObject.FullName + "." + propertyName;
		}

		private static PropertyMetaData GetPropertyMetaData(string key, Func<PropertyMetaData> buildMetaData)
		{
            lock (MetaData)
            {
                if (!MetaData.TryGetValue(key, out var propertyMetaData) || propertyMetaData?.PropertyInfo is null)
				{
					if (!MetaData.TryGetValue(key, out propertyMetaData) ||
						propertyMetaData is null)
					{
						propertyMetaData = buildMetaData();
						MetaData.Add(key, propertyMetaData);
					}
					else if (propertyMetaData.PropertyInfo is null)
					{
						propertyMetaData = buildMetaData();
						MetaData[key] = propertyMetaData;
					}
                }
                return propertyMetaData;
            }
		}
	}
}