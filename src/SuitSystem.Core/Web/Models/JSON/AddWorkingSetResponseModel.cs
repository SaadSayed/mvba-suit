using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class AddWorkingSetResponseModel
    {
        public string Name { get; set; }
        public string SelectedWorkingSetType { get; set; }
        public string SelectedSettingType { get; set; }
        public DateTime? SaleDate { get; set; }
        public DateTime? SettingDate { get; set; }
        public string SettingTime { get; set; }
        public int SelectedCounty { get; set; }
        public string SelectedCourtType { get; set; }
        public int SelectedCourtNumber { get; set; }
        public string SelectedSettingLocation { get; set; }
        public string OtherLocation { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}