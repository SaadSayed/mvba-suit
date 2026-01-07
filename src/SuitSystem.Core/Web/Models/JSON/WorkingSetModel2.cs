using System;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class WorkingSetModel2
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string OtherLocation { get; set; }
        public DateTime? SaleDate { get; set; }
        public DateTime? SettingDate { get; set; }
        public string SettingLocationType { get; set; }
        public string SettingTime { get; set; }
        public string SettingType { get; set; }
        public string WorkingSetType { get; set; }
        public int County { get; set; }
        public int CourtNumber { get; set; }
        public string CourtType { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public int ReferenceId { get; set; }
    }
}