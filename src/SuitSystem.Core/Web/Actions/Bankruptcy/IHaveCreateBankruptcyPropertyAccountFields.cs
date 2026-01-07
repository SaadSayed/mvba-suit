using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{

    public interface IHaveCreateBankruptcyPropertyAccountFields : IHavePopulateBankruptcyPropertyAccountFields
    {
        [CanBeNull, ValidationReplaceEmptyStringWithNull]
        string EnterprisePropertyAccountId { get; set; }
    }
}