using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    public interface IHaveCreateBankruptcyTractFieldsAngular : IHavePopulateBankruptcyTractFieldsAngular
    {
        [CanBeNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
        string EnterprisePropertyAccountId { get; }
    }
    public interface IHaveCreateBankruptcyTractFieldsReact : IHavePopulateBankruptcyTractFields
    {
        [CanBeNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
        string EnterprisePropertyAccountId { get; }
    }
}