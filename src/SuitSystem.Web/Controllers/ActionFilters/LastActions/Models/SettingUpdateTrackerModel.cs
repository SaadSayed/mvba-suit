using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Models
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SettingUpdateTrackerModel : IUIModel
    {
        public SettingUpdateTrackerModel(Setting setting, List<SettingCaseModel> settingCaseModels)
        {
            SettingCaseModels = settingCaseModels;
            Setting = setting;
            SettingEvents = new List<SettingEvent>();
            CaseEvents = new List<CaseEvent>();
        }

        public Setting Setting { get; set; }
        public List<SettingCaseModel> SettingCaseModels { get; set; }
        public List<SettingEvent> SettingEvents { get; set; }
        public List<CaseEvent> CaseEvents { get; set; }
    }
}