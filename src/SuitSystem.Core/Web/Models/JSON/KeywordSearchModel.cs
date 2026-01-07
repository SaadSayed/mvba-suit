using System.Collections.Generic;

using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class KeywordSearchModel : IHaveAlert
    {
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PageNumber { get; set; }
        public string Query { get; set; }
        public List<string> Cases { get; set; } = new List<string>();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}