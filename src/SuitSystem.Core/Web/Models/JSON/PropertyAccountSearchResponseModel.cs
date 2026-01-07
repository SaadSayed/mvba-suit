using System.Collections.Generic;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Service.SubstantialAccountService.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class PropertyAccountSearchResponseModel : IPagerData<PropertyAccountSearchResultAngularModel>, IHaveAlert
    {
        public DropDownListModel FilterByHold { get; set; } = new DropDownListModel();
        public DropDownListModel FilterBySubjurisdiction { get; set; } = new DropDownListModel();
        public DropDownListModel FilterByPropertyType { get; set; } = new DropDownListModel();
        public string DataLoadDate { get; set; }
        public string ReturnResultsMessage { get; set; }
        public bool ShowFilters { get; set; }
        public AccountPagingData PagingData { get; set; }
        public SubstantialListRequestModel RequestModel { get; set; } = new SubstantialListRequestModel();
        public string DataLoadFile { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
        public List<PropertyAccountSearchResultAngularModel> List { get; set; } = new List<PropertyAccountSearchResultAngularModel>();
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int TotalCount { get; set; }
    }
}