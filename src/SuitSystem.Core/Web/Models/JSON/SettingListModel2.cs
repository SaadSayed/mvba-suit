using System.Collections.Generic;

using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SettingListModel2 : IHaveAlert
    {
        public List<SettingListItemModel> List { get; set; } = new List<SettingListItemModel>();
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PageNumber { get; set; }
        public int TotalCount { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}