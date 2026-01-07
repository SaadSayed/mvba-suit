using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SettingIndexModel : IHaveAlert
    {
        public SettingFilterModel Filter { get; set; } = new SettingFilterModel();
        public string SortBy { get; set; }
        public bool OrderByDescending { get; set; }
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PageNumber { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}