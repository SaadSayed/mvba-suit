using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions
{
    public interface ISettingEventsUpdateHandler
    {
        Alert AfterAction(IEnumerable<int> settingCaseIds, SettingUpdateTrackerModel settingUpdateTrackerModel, DomainEntityOperation operation);
        SettingUpdateTrackerModel BeforeAction(IEnumerable<int> settingCaseIds, int settingId, DomainEntityOperation operation);
    }
}