using System.Collections.Generic;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Service.SubstantialAccountService.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class PropertyOwnerSearchResponseModel : IPagerData<PropertyOwnerSearchModel>, IHaveAlert
    {
        public DropDownListModel FilterByHold { get; set; } = new DropDownListModel();
        public DropDownListModel FilterBySubjurisdiction { get; set; } = new DropDownListModel();
        public DropDownListModel FilterByPropertyType { get; set; } = new DropDownListModel();
        public bool ShowFilters { get; set; }
        public string ReturnResultsMessage { get; set; }
        public OwnerPagingData PagingData { get; set; }
        public string DataLoadDate { get; set; }
        public string DataLoadFile { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
        public List<PropertyOwnerSearchModel> List { get; set; } = new List<PropertyOwnerSearchModel>();
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int TotalCount { get; set; }
    }
}