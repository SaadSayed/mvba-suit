using SuitSystem.Core;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions
{
    public interface ICaseEventsUpdateHandler
    {
        Alert AfterAction(int caseId, CaseUpdateTrackerModel caseUpdateTrackerModel, DomainEntityOperation operation);
        CaseUpdateTrackerModel BeforeAction(int id, DomainEntityOperation operation, bool sendLastAction = true);
    }
}