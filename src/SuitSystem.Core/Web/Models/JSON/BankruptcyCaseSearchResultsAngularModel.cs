using System.Collections.Generic;

using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyCaseSearchResultsAngularModel : IHaveAlert
    {
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public List<BankruptcyCaseListingAngularModel> List { get; set; } = new List<BankruptcyCaseListingAngularModel>();
        public int TotalCount { get; set; }
        public string ReturnResultsMessage { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}