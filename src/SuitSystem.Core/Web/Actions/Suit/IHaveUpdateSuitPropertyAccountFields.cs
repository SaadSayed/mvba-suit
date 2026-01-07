using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{

    public interface IHaveUpdateSuitPropertyAccountFields : IHavePopulateSuitPropertyAccountFields
    {
        [NotNull, ValidationType(typeof(TractPropertyAccount))]
        string Id { get; }
        [CanBeNull]
        IList<TaxRecordAngularModel> TaxRecords { get; }
        [CanBeNull]
        IList<TaxRecordAngularModel> AddTaxRecords { get; }
    }
}