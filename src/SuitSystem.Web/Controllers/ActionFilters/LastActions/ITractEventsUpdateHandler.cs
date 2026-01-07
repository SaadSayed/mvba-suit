using SuitSystem.Core;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions
{
    public interface ITractEventsUpdateHandler
    {
        Alert AfterAction(int tractId, TractUpdateTrackerModel tractUpdateTrackerModel, DomainEntityOperation operation);
        TractUpdateTrackerModel BeforeAction(int tractId, DomainEntityOperation operation);
    }
}