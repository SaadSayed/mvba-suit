using MvbaCore;
using MvbaCore.Interfaces;

using SuitSystem.Core.Common.Persistence.Validation.Validators;

namespace SuitSystem.Core.Web.Models.JSON.Validator
{
    public interface IFormFieldValidator
    {
        Notification Validate<T>(IPropertyValueValidator validator, IPropertyMetaData metaData, T validatableBusinessObject);
    }
}