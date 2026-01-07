using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions
{
    public interface ISaleTractListEventsUpdateHandler
    {
        Alert AfterAction(IEnumerable<int> tractIds, SaleTractUpdateTrackerModel saleTractUpdateTrackerModel, DomainEntityOperation operation);
        SaleTractUpdateTrackerModel BeforeAction(int saleId, IEnumerable<int> tractIds, DomainEntityOperation operation);
    }
}