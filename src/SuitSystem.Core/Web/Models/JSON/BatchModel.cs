using System.Collections.Generic;
using System.Linq;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BatchModel : IHaveAlert, IHaveValidation
    {
        public BatchModel()
        {
            Batches = new List<BatchListItemModel>();
            PropertyAccountIds = new List<int>();
            BatchHistory = new List<BatchHistoryModel>();
            Alert = Alert.Success("");
            Validation = new ValidationModel();
            PropertyAccounts = new List<PropertyAccountSearchResultAngularModel>();
            AssignBatchesToUser = new AssignBatchesToUserModel();
            OtherBatchesToAdd = new List<KeyValue>();
            SelectedBatchToAdd = new KeyValue();
            MissingAccounts = new List<KeyValue>();
            AddHold = new AddHoldModel();
            SuitTypes = IoCUtility.GetInstance<IMediator>().Send(new GetSuitTypesDropDownList.Request()).Result.Values.ToKeyValue(isSelected:x => x.Key == SuitType.Suit.Key).ToList();
            TaxCalculationMonth = new DropDownListModel();
        }

        public AssignBatchesToUserModel AssignBatchesToUser { get; set; }
        public List<BatchListItemModel> Batches { get; set; }
        public string Id { get; set; }
        public List<int> PropertyAccountIds { get; set; }
        [RequiresNonNullValueForPersistence]
        public string Name { get; set; }
        public string Description { get; set; }
        public List<KeyValue> MissingAccounts { get; set; }
        public string DateCreated { get; set; }
        public string CreatedBy { get; set; }
        public List<BatchHistoryModel> BatchHistory { get; set; }
        public bool IsDefault { get; set; }
        public List<PropertyAccountSearchResultAngularModel> PropertyAccounts { get; set; }
        public string OwnedBy { get; set; }
        public List<KeyValue> SuitTypes { get; set; }
        public int PropertyAccountsCount { get; set; }
        public List<KeyValue> OtherBatchesToAdd { get; set; }
        public KeyValue SelectedBatchToAdd { get; set; }
        public bool HasSelectedBatchToAdd { get; set; }
        public bool HasPaging { get; set; }
        public AddHoldModel AddHold { get; set; }
        public string ControlNumber { get; set; }
        public DropDownListModel TaxCalculationMonth { get; set; }
        public int TaxCalculationYear { get; set; }
        public string ReturnResultsMessage { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }

    public class BatchAccountsModel : IHaveAlert
    {
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PageNumber { get; set; }
        public string Id { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public List<PropertyAccountSearchResultAngularModel> List { get; set; } = new List<PropertyAccountSearchResultAngularModel>();
        public string ReturnResultsMessage { get; set; }
        public int TotalCount { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
    }
}