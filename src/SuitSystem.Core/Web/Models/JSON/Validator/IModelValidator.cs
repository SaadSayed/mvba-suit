using MvbaCore;

namespace SuitSystem.Core.Web.Models.JSON.Validator
{
    public interface IModelValidator
    {
        Notification Validate<T>(T validatableModel)
            where T : IAmValidatable;
    }
}