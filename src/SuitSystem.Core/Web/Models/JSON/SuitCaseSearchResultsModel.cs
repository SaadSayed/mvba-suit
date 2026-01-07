using System.Collections.Generic;

using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class SuitCaseSearchResultsModel : IHaveAlert
    {
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public List<SuitCaseListing> List { get; set; } = new List<SuitCaseListing>();
        public int TotalCount { get; set; }
        public string ReturnResultsMessage { get; set; }
        public bool RedirectToCauseList { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}