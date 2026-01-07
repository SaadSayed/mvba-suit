using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{
    public interface IHaveCreateSuitTractFields : IHavePopulateSuitTractFields
    {
        Case Case { get; }
    }
    public interface IHavePopulateSuitTractFields
    {
        string AccountNumber { get; }
        string DeedReference { get; }
        string AssessedName { get; }
        string LegalDescription { get; }
        AddressRequestModel SitusAddress { get; }
        decimal? MarketValue { get; }
        DropDownListRequestModelHavingSelectedValueWithKey PropertyType { get; }
        [CanBeNull]
        IList<SelectedValueWithIdAndSelected> TractDefendants { get; }
        MobileHomeLienRequestModel MobileHomeLien { get; }
        NonMvbaClientTractAngularModel NonMvbaClient { get; }
        string EnterprisePropertyAccountId { get; }
    }
}