using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SettingListItemModel : SelectableListItem
    {
        public string County { get; set; }
        public string SettingType { get; set; }
        public DateTime SettingDate { get; set; }
        public string SettingTime { get; set; }
        public string Court { get; set; }
    }
}