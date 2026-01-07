using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore;
using MvbaCore.Interfaces;

using Enumerable = System.Linq.Enumerable;

namespace SuitSystem.Core.Common.Persistence.Validation.Validators
{
	public interface IDomainValidator
	{
		Notification Validate<T>(T validatableBusinessObject) where T : IValidatableObject;
	}

	[UsedImplicitly]
	public class DomainValidator : IDomainValidator
	{
		private readonly IBusinessObjectPropertyMetaDataFactory _propertyMetaDataFactory;

		[System.Diagnostics.DebuggerStepThrough]
		public DomainValidator(
			IBusinessObjectPropertyMetaDataFactory propertyMetaDataFactory)
		{
			_propertyMetaDataFactory = propertyMetaDataFactory;
		}

		public Notification Validate<T>(T validatableBusinessObject) where T : IValidatableObject
		{
			var notification = new Notification();
			foreach (var metaData in _propertyMetaDataFactory.GetProperties<T>())
			{
				notification.Add(ValidateProperty(metaData, validatableBusinessObject));
			}

			return notification;
		}

		private static string GetPropertyFullName(string type, string businessObjectPropertyName)
		{
			return string.IsNullOrEmpty(type) ? businessObjectPropertyName : $"{type} {businessObjectPropertyName}";
		}

		private bool PrerequisiteIsNull<T>(string propertyName, IDictionary<string, bool> checkedForNull, T validatableBusinessObject)
		{
			if (checkedForNull.TryGetValue(propertyName, out var @checked))
			{
				return @checked;
			}

			var metaData = _propertyMetaDataFactory.GetFor<T>(propertyName);

			if (Enumerable.Any(metaData.DependsOnProperty, otherPropertyName => PrerequisiteIsNull(otherPropertyName, checkedForNull, validatableBusinessObject)))
			{
				return true;
			}

			var isNull = false;
			foreach (var validator in Enumerable.Where(DomainValidatorFactory.GetFor(metaData), x => x is NotNullPropertyValueValidator))
			{
				isNull = !validator.Validate(metaData, validatableBusinessObject).IsValid;
			}

			checkedForNull.Add(propertyName, isNull);
			return isNull;
		}

		private Notification ValidateProperty<T>(IPropertyMetaData metaData, T validatableBusinessObject)
		{
			var results = new Dictionary<string, bool>();
			var checkedForNull = new Dictionary<string, bool>();
			var notification = new Notification();
			ValidateProperty(metaData, notification, validatableBusinessObject, results, checkedForNull);
			return notification;
		}

// ReSharper disable once SuggestBaseTypeForParameter
		private bool ValidateProperty<T>(IPropertyMetaData metaData, Notification notification, T validatableBusinessObject, IDictionary<string, bool> results, IDictionary<string, bool> checkedForNull)
		{
// ReSharper disable once PossibleNullReferenceException
			var propertyFullName = GetPropertyFullName(metaData.PropertyInfo.DeclaringType.Name, metaData.Name);
			if (results.TryGetValue(propertyFullName, out var property))
			{
				return property;
			}

			if (Enumerable.Any(metaData.DependsOnProperty, otherPropertyName => PrerequisiteIsNull(otherPropertyName, checkedForNull, validatableBusinessObject)))
			{
				return true;
			}
			foreach (var validator in DomainValidatorFactory.GetFor(metaData))
			{
				notification.Add(validator.Validate(metaData, validatableBusinessObject));
			}
			var isValid = notification.IsValid;
			results.Add(propertyFullName, isValid);
			return isValid;
		}
	}
}