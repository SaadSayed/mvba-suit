using System.Collections.Generic;
using System.Linq;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class StringPropertySearchRequestModel : IHaveAlert
    {
        public DropDownListModel Jurisdiction { get; set; } = new DropDownListModel();
        public string SearchAccountNumber { get; set; }
        public string SearchGeoNumber { get; set; }
        public string SearchName { get; set; }
        public DropDownListModel TaxCalculationMonth { get; set; } = new DropDownListModel();
        public int? TaxCalculationYear { get; set; }
        public bool IncludeZeroDue { get; set; }
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PageNumber { get; set; }
        public int BankruptcyCaseId { get; set; }
        public int? CaseId { get; set; }
        public int? TractId { get; set; }
        public int? PropertyAccountCount { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    public class PropertySearchRequestAngularModel : StringPropertySearchRequestModel
    {
        public PropertySearchRequestAngularModel()
        {
            SuitTypes = IoCUtility.GetInstance<IMediator>().Send(new GetSuitTypesDropDownList.Request()).Result.Values.ToKeyValue(isSelected:x => x.Key == SuitType.Suit.Key).ToList();
            Jurisdictions = new List<KeyValue>();
            AddHold = new AddHoldModel();
            AddReturn = new MarkReturnedModel();
        }

        public bool AllowSelectMultiple { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public string[] EnterprisePropertyAccountIds { get; set; }
        public AddHoldModel AddHold { get; set; }
        public List<KeyValue> SuitTypes { get; set; }
        public List<KeyValue> Jurisdictions { get; set; }
        public MarkReturnedModel AddReturn { get; set; }
    }
}