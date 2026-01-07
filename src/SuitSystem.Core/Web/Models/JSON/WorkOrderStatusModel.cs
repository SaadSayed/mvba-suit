using System.Collections.Generic;

using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class WorkOrderStatusModel : IHaveAlert
    {
        public List<WorkOrderStatusListItemModel> List { get; set; } = new List<WorkOrderStatusListItemModel>();
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PageNumber { get; set; }
        public int TotalCount { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}