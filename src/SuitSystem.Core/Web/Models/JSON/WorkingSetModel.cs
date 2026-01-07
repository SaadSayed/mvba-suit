using System;
using System.Collections.Generic;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class WorkingSetModel : IHaveMessage, IHaveAlert
    {
        public bool Active { get; set; }
        public IList<SuitCaseModel> Cases { get; set; } = new List<SuitCaseModel>();
        public int County { get; set; }
        public int Court { get; set; }
        public string CourtType { get; set; }
        public string DisplayName { get; set; }
        public bool HasError { get; set; }
        public int Id { get; set; }
        public string IsActive { get; set; }
        public string Name { get; set; }
        public string OtherLocation { get; set; }
        public DateTime? SaleDate { get; set; }
        public DateTime? SettingDate { get; set; }
        public string SettingLocationType { get; set; }
        public string SettingTime { get; set; }
        public string SettingType { get; set; }

        public IList<int> WorkingSetCaseIds { get; set; } = new List<int>();
        public IList<int> DisplayOrderIds { get; set; } = new List<int>();
        public string WorkingSetType { get; set; }
        public bool IsCaseInWorkingSet { get; set; }
        public MyWorkingSetModel[] MyWorkingSets { get; set; } = Array.Empty<MyWorkingSetModel>();
        public int? CaseId { get; set; }
        public int DisplayOrderNumber { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }
}