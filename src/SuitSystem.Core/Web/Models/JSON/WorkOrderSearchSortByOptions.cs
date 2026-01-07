using MvbaCore;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class WorkOrderSearchSortByOptions : NamedConstant<WorkOrderSearchSortByOptions>
    {
        public static readonly WorkOrderSearchSortByOptions Id = new WorkOrderSearchSortByOptions(nameof(WorkOrderListItemModel.Id));
        public static readonly WorkOrderSearchSortByOptions JurisdictionCode = new WorkOrderSearchSortByOptions(nameof(WorkOrderListItemModel.JurisdictionCode));
        public static readonly WorkOrderSearchSortByOptions JurisdictionName = new WorkOrderSearchSortByOptions(nameof(WorkOrderListItemModel.JurisdictionName));
        public static readonly WorkOrderSearchSortByOptions LetterTemplate = new WorkOrderSearchSortByOptions(nameof(WorkOrderListItemModel.LetterTemplate));
        public static readonly WorkOrderSearchSortByOptions Status = new WorkOrderSearchSortByOptions(nameof(WorkOrderListItemModel.Status));
        public static readonly WorkOrderSearchSortByOptions Requester = new WorkOrderSearchSortByOptions(nameof(WorkOrderListItemModel.Requester));
        [DefaultKey]
        public static readonly WorkOrderSearchSortByOptions LetterDate = new WorkOrderSearchSortByOptions(nameof(WorkOrderListItemModel.LetterDate));

        private WorkOrderSearchSortByOptions(string key)
        {
            Add(key, this);
        }
    }
}