using JetBrains.Annotations;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    public interface IHaveUpdateBankruptcyTractFields : IHavePopulateBankruptcyTractFields
    {
        [NotNull]
        BankruptcyTract Tract { get; set; }
    }
}