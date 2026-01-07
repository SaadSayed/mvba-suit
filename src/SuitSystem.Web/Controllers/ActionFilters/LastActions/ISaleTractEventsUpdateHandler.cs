using SuitSystem.Core;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions
{
    public interface ISaleTractEventsUpdateHandler
    {
        Alert AfterAction(int saleTractId, SaleTractUpdateTrackerModel saleTractUpdateTrackerModel, DomainEntityOperation operation);
        SaleTractUpdateTrackerModel BeforeAction(int saleTractId, int saleId, DomainEntityOperation operation);
    }
}