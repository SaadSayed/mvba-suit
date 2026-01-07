using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Interfaces;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;

using Enumerable = System.Linq.Enumerable;

namespace SuitSystem.Core.Persistence.NHibernate
{
	public interface IDomainEntityValidator
	{
		Notification Validate<T>(T domainEntity) where T : DomainEntity<T>;
	}

	[UsedImplicitly]
	public class DomainEntityValidator : IDomainEntityValidator
	{
		private readonly IBusinessObjectPropertyMetaDataFactory _propertyMetaDataFactory;
		private readonly IUniqueKeyValidator _uniqueKeyValidator;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public DomainEntityValidator(
			IBusinessObjectPropertyMetaDataFactory propertyMetaDataFactory, 
			IUniqueKeyValidator uniqueKeyValidator,
			IMediator mediator)
		{
			_propertyMetaDataFactory = propertyMetaDataFactory;
			_uniqueKeyValidator = uniqueKeyValidator;
			_mediator = mediator;
		}

		public Notification Validate<T>(T validatableBusinessObject) where T : DomainEntity<T>
		{
			var notification = new Notification();
			foreach (var metaData in _propertyMetaDataFactory.GetProperties<T>())
			{
				notification.Add(ValidateProperty(metaData, validatableBusinessObject));
			}

			if (notification.IsValid)
			{
				_mediator.Publish(new ValidateDomainEntityRequest(validatableBusinessObject, notification)).Wait();
			}

			if (notification.IsValid)
			{
				notification.Add(_uniqueKeyValidator.VerifyIsUnique(validatableBusinessObject));
			}

			return notification;
		}

		private static string GetPropertyFullName(string type, string businessObjectPropertyName)
		{
			return IEnumerableTExtensions.IsNullOrEmpty(type) ? businessObjectPropertyName : $"{type} {businessObjectPropertyName}";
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
			string propertyFullName;
			try
			{
//// ReSharper disable PossibleNullReferenceException
				propertyFullName = GetPropertyFullName(metaData.PropertyInfo.DeclaringType.Name, metaData.Name);
//// ReSharper restore PossibleNullReferenceException
			}
			catch (Exception e)
			{
				// see Case 7764
				var description = "type is " + typeof(T).FullName + "\n";
				description += "metaData is " + (metaData is null ? "null" : "NOT null") + "\n";
				if (!(metaData is null))
				{
					description += "metaData.Name is " + (metaData.Name ?? "null") + "\n";
					description += "metaData.PropertyInfo is " + (metaData.PropertyInfo is null ? "null" : "NOT null") + "\n";
					if (!(metaData.PropertyInfo is null))
					{
//// ReSharper disable PossibleNullReferenceException
						description += "metaData.PropertyInfo.DeclaringType is " + metaData.PropertyInfo.DeclaringType.Name + "\n";
//// ReSharper restore PossibleNullReferenceException
					}
				}

				var exception = new ArgumentNullException(description, e);
				exception.LogToElmah();
				throw; // should only be reachable by web app
			}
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