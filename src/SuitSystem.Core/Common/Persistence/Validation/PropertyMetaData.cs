using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

using JetBrains.Annotations;

using MvbaCore;
using MvbaCore.CodeQuery;
using MvbaCore.Interfaces;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Common.Persistence.Validation
{
	public class PropertyMetaData : IPropertyMetaData
	{
		private PropertyMetaData()
		{
			DependsOnProperty = new List<string>();
		}

		public Type ReturnType { get; private set; }
		public string Name { get; private set; }
		public bool IsRequired { get; private set; }
		public int? MinLength { get; private set; }
		public int? MaxLength { get; private set; }
		public int? MinValue { get; private set; }
		public int? MaxValue { get; private set; }
		public string ValidationType { get; private set; }
        [CanBeNull]
		public PropertyInfo PropertyInfo { get; private set; }
		public IList<string> DependsOnProperty { get; }

		public void Combine(IPropertyMetaData parentMetaData)
		{
			IsRequired |= parentMetaData.IsRequired;
		}

		[NotNull]
		public static PropertyMetaData From<T>(PropertyInfo propertyInfo)
		{
			var type = typeof(T);
			var returnType = propertyInfo.PropertyType;

			return From(propertyInfo.Name, returnType, type, propertyInfo);
		}

		[NotNull]
		public static PropertyMetaData From<T>(string propertyName)
		{
			var type = typeof(T);
			var propertyInfo = type.GetProperty(propertyName);
			// ReSharper disable once PossibleNullReferenceException
			var returnType = propertyInfo.PropertyType;

			return From(propertyName, returnType, type, propertyInfo);
		}

		[NotNull]
		public static PropertyMetaData From<TReturn>(Expression<Func<TReturn>> expression)
		{
			var type = ((MemberExpression)expression.Body).Expression.Type;
			var propertyName = Reflection.GetFinalPropertyName(expression);
			var propertyInfo = type.GetProperty(propertyName);
			var businessObject = ((MemberExpression)expression.Body).Expression.Type;

			return From(propertyName, type, businessObject, propertyInfo);
		}

		[NotNull]
		public static PropertyMetaData From<T, TReturn>(Expression<Func<T, TReturn>> property)
		{
			var type = property.Body.Type;
			var propertyName = Reflection.GetFinalPropertyName(property);
			var propertyInfo = typeof(T).GetProperty(propertyName);
			var businessObject = ((MemberExpression)property.Body).Expression.Type;

			return From(propertyName, type, businessObject, propertyInfo);
		}

		[NotNull]
		private static PropertyMetaData From(string propertyName, Type returnType, Type businessObject, PropertyInfo propertyInfo)
		{
			var propertyMetaData = new PropertyMetaData
			                       {
				                       Name = propertyName,
				                       ReturnType = returnType,
				                       PropertyInfo = propertyInfo
			                       };

			var property = businessObject.GetProperty(propertyName);
			foreach (var item in property.CustomAttributesOfType<RuleEnforcementDependsOnOtherPropertyAttribute>())
			{
				propertyMetaData.DependsOnProperty.Add(item.NameOfPropertyThatMustBeValidToEnforceThis);
			}

			var trimmedValueMaxLengthAttributes = property.CustomAttributesOfType<TrimmedValueMaxLengthAttribute>().ToList();
			if (trimmedValueMaxLengthAttributes.Any())
			{
				propertyMetaData.MaxLength = trimmedValueMaxLengthAttributes.First().MaxLength;
			}

			var trimmedValueMinLengthAttributes = property.CustomAttributesOfType<TrimmedValueMinLengthAttribute>().ToList();
			if (trimmedValueMinLengthAttributes.Any())
			{
				propertyMetaData.MinLength = trimmedValueMinLengthAttributes.First().MinLength;
			}

			var requiresNonNullValueForPersistenceAttributes = property.CustomAttributesOfType<RequiresNonNullValueForPersistenceAttribute>();
			propertyMetaData.IsRequired = requiresNonNullValueForPersistenceAttributes.Any();

			var requiresValueInRangeForPersistenceAttributes = property.CustomAttributesOfType<RequiresValueInRangeForPersistenceAttribute>().ToList();
			if (requiresValueInRangeForPersistenceAttributes.Any())
			{
				var attribute = requiresValueInRangeForPersistenceAttributes.First();
				propertyMetaData.MinValue = attribute.MinValue;
				propertyMetaData.MaxValue = attribute.MaxValue;
			}
			var validationTypeAttributes = property.CustomAttributesOfType<ValidationTypeAttribute>().ToList();
			if (validationTypeAttributes.Any())
			{
				propertyMetaData.ValidationType = validationTypeAttributes.First().ValidationType;
			}

			return propertyMetaData;
		}
	}
}