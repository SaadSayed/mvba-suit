using SuitSystem.Core;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions
{
    public interface ITractPropertyAccountEventsUpdateHandler
    {
        Alert AfterAction(int id, TractPropertyAccountUpdateTrackerModel tractPropertyAccountUpdateTrackerModel, DomainEntityOperation operation);
        TractPropertyAccountUpdateTrackerModel BeforeAction(int tractPropertyAccountId, DomainEntityOperation operation);
    }
}