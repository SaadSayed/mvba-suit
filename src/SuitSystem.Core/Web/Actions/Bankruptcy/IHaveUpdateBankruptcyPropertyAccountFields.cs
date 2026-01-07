using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{

    public interface IHaveUpdateBankruptcyPropertyAccountFields : IHavePopulateBankruptcyPropertyAccountFields
    {
        [CanBeNull]
        IList<TaxRecordAngularModel> TaxRecords { get; set; }
        [CanBeNull]
        IList<TaxRecordAngularModel> AddTaxRecords { get; set; }
        [NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
        string Id { get; set; }
    }
    public interface IHaveUpdateBankruptcyPropertyAccountFieldsReact : IHavePopulateBankruptcyPropertyAccountFields
    {
        [NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
        string Id { get; set; }
    }
}