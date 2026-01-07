using System.Collections.Generic;

using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EFileTexasDocumentFilingPage : IHaveAlert
    {
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int TotalCount { get; set; }
        public IReadOnlyList<EFileTexasDocumentFilingModel> List { get; set; } = new List<EFileTexasDocumentFilingModel>();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}