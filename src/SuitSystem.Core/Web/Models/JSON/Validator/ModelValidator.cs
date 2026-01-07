using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore;
using MvbaCore.Interfaces;

using SuitSystem.Core.Common.Persistence.Validation.Validators;

namespace SuitSystem.Core.Web.Models.JSON.Validator
{
    [UsedImplicitly]
    public class ModelValidator : IModelValidator
    {
        private readonly IFormFieldValidator _formFieldValidator;
        private readonly IBusinessObjectPropertyMetaDataFactory _propertyMetaDataFactory;

        [System.Diagnostics.DebuggerStepThrough]
        public ModelValidator(
            IBusinessObjectPropertyMetaDataFactory propertyMetaDataFactory,
            IFormFieldValidator formFieldValidator)
        {
            _propertyMetaDataFactory = propertyMetaDataFactory;
            _formFieldValidator = formFieldValidator;
        }

        public Notification Validate<T>(T validatableModel)
            where T : IAmValidatable
        {
            var notification = new Notification();
            foreach (var metaData in _propertyMetaDataFactory.GetProperties<T>())
            {
                notification.Add(ValidateProperty(metaData, validatableModel, new Dictionary<string, bool>(), new Dictionary<string, bool>()));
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

            if (metaData.DependsOnProperty.Any(otherPropertyName => PrerequisiteIsNull(otherPropertyName, checkedForNull, validatableBusinessObject)))
            {
                return true;
            }

            var isNull = false;
            foreach (var validator in DomainValidatorFactory.GetFor(metaData).Where(x => x is NotNullPropertyValueValidator))
            {
                isNull = !validator.Validate(metaData, validatableBusinessObject).IsValid;
            }

            checkedForNull.Add(propertyName, isNull);
            return isNull;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private Notification ValidateProperty<T>(IPropertyMetaData metaData, T validatableBusinessObject, IDictionary<string, bool> results, IDictionary<string, bool> checkedForNull)
        {
            var notification = new Notification();

            // ReSharper disable once PossibleNullReferenceException
            var propertyFullName = GetPropertyFullName(metaData.PropertyInfo.DeclaringType.Name, metaData.Name);
            if (results.ContainsKey(propertyFullName))
            {
                return notification;
            }

            if (metaData.DependsOnProperty.Any(otherPropertyName => PrerequisiteIsNull(otherPropertyName, checkedForNull, validatableBusinessObject)))
            {
                return notification;
            }

            foreach (var validator in DomainValidatorFactory.GetFor(metaData))
            {
                notification.Add(_formFieldValidator.Validate(validator, metaData, validatableBusinessObject));
            }

            var isValid = notification.IsValid;
            results.Add(propertyFullName, isValid);
            return notification;
        }
    }
}