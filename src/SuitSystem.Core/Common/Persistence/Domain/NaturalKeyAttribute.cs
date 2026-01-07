using System;
using System.Collections.Generic;
using System.Reflection;

using MvbaCore.CodeQuery;

namespace SuitSystem.Core.Common.Persistence.Domain
{
	[AttributeUsage(AttributeTargets.Property)]
	public class NaturalKeyAttribute : Attribute
	{
	}

	public static class AttributeExtensions
	{
		public static IEnumerable<PropertyInfo> GetPropertiesWithAttribute<T, TAttributeType>(this T model) where TAttributeType : Attribute
		{
			return GetTypePropertiesWithAttribute<TAttributeType>(model.GetType());
		}

		public static IEnumerable<PropertyInfo> GetTypePropertiesWithAttribute<TAttributeType>(Type type) where TAttributeType : Attribute
		{
			return type
				.GetProperties()
				.WithAttributeOfType<TAttributeType>();
		}
	}
}