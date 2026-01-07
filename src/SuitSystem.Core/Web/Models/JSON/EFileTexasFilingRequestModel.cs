using System.Collections.Generic;

using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EFileTexasFilingRequestModel
    {
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PageNumber { get; set; }
        public string SearchTerm { get; set; }
        public string SortBy { get; set; }
        public bool OrderByDescending { get; set; } = true;
        public EFileTexasFilterModel Filter { get; set; } = new EFileTexasFilterModel();
        public int FilingCount { get; set; }
        public IList<int> SelectedFilings { get; set; } = new List<int>();
    }
}