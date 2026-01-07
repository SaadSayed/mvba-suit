using FastReflection;

using JetBrains.Annotations;

using MvbaCore;
using MvbaCore.Interfaces;

using MvbaMapper;

using SuitSystem.Core.Common.Persistence.Validation.Validators;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON.Validator
{
    [UsedImplicitly]
    public class FormFieldValidator : IFormFieldValidator
    {
        public Notification Validate<T>(IPropertyValueValidator validator, IPropertyMetaData metaData, T validatableBusinessObject)
        {
            if (metaData.ReturnType == typeof(RadioButtonListModel))
            {
                var fastProperty = new FastProperty<T>(metaData.PropertyInfo);
                var value = (RadioButtonListModel)fastProperty.Get(validatableBusinessObject);
                string propertyName = null;

                if (value.SelectedId > 0)
                {
                    propertyName = GetRadioButtonSelectedIdPropertyName();
                }

                if (!(value.SelectedKey is null))
                {
                    propertyName = GetRadioButtonSelectedKeyPropertyName();
                }

                if (propertyName is null)
                {
                    propertyName = metaData.MaxValue > 0 || metaData.MinLength > 0 ? GetRadioButtonSelectedIdPropertyName() : GetRadioButtonSelectedKeyPropertyName();
                }

                var propertyInfo = typeof(RadioButtonListModel).GetProperty(propertyName);
                var childPropertyMetaData = metaData.MapTo<ChildPropertyMetaData>();
                childPropertyMetaData.PropertyInfo = propertyInfo;
                return validator.Validate(childPropertyMetaData, value);
            }

            if (metaData.ReturnType == typeof(SemanticRadioButtonListModel))
            {
                var fastProperty = new FastProperty<T>(metaData.PropertyInfo);
                var value = (SemanticRadioButtonListModel)fastProperty.Get(validatableBusinessObject);

                var propertyName = GetRadioButtonSelectedKeyPropertyName();
                var propertyInfo = typeof(SemanticRadioButtonListModel).GetProperty(propertyName);
                var childPropertyMetaData = metaData.MapTo<ChildPropertyMetaData>();
                childPropertyMetaData.PropertyInfo = propertyInfo;
                return validator.Validate(childPropertyMetaData, value);
            }

            if (metaData.ReturnType == typeof(DropDownListModel))
            {
                var fastProperty = new FastProperty<T>(metaData.PropertyInfo);
                var value = (DropDownListModel)fastProperty.Get(validatableBusinessObject);
                string propertyName = null;

                if (value.SelectedValue?.Id > 0)
                {
                    propertyName = GetDropDownSelectedIdPropertyName();
                }

                if (!(value.SelectedValue?.Key is null))
                {
                    propertyName = GetDropDownSelectedKeyPropertyName();
                }

                if (propertyName is null)
                {
                    propertyName = metaData.MaxValue > 0 || metaData.MinLength > 0 ? GetDropDownSelectedIdPropertyName() : GetDropDownSelectedKeyPropertyName();
                }

                var propertyInfo = typeof(KeyValue).GetProperty(propertyName);
                var childPropertyMetaData = metaData.MapTo<ChildPropertyMetaData>();
                childPropertyMetaData.PropertyInfo = propertyInfo;
                // ReSharper disable once AssignNullToNotNullAttribute
                return validator.Validate(childPropertyMetaData, value.SelectedValue);
            }

            if (metaData.ReturnType == typeof(SemanticDropDownListModel))
            {
                var fastProperty = new FastProperty<T>(metaData.PropertyInfo);
                var value = (SemanticDropDownListModel)fastProperty.Get(validatableBusinessObject);

                var propertyName = GetDropDownSelectedKeyPropertyName();
                var propertyInfo = typeof(DropDownListItemModel).GetProperty(propertyName);
                var childPropertyMetaData = metaData.MapTo<ChildPropertyMetaData>();
                childPropertyMetaData.PropertyInfo = propertyInfo;
                // ReSharper disable once AssignNullToNotNullAttribute
                return validator.Validate(childPropertyMetaData, value.SelectedValue);
            }

            if (metaData.ReturnType == typeof(MultiSelectModel))
            {
                var fastProperty = new FastProperty<T>(metaData.PropertyInfo);
                var value = (MultiSelectModel)fastProperty.Get(validatableBusinessObject);

                if (metaData.IsRequired && value.SelectedValues.Count == 0)
                {
                    return Notification.WarningFor("{0} is required.", metaData.Name);
                }

                return Notification.Empty;
            }

            return validator.Validate(metaData, validatableBusinessObject);
        }

        private static string GetRadioButtonSelectedKeyPropertyName()
        {
            return nameof(RadioButtonListModel.SelectedKey);
        }

        private static string GetRadioButtonSelectedIdPropertyName()
        {
            return nameof(RadioButtonListModel.SelectedId);
        }

        private static string GetDropDownSelectedKeyPropertyName()
        {
            return nameof(KeyValue.Key);
        }

        private static string GetDropDownSelectedIdPropertyName()
        {
            return nameof(KeyValue.Id);
        }
    }
}