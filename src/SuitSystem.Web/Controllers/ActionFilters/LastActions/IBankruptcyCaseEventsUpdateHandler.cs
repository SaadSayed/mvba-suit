using SuitSystem.Core;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions
{
    public interface IBankruptcyCaseEventsUpdateHandler
    {
        Alert AfterAction(int bankruptcyCaseId, BankruptcyCaseUpdateTrackerModel bankruptcyCaseUpdateTrackerModel, DomainEntityOperation operation);

        // ReSharper disable once UnusedParameter.Global
        BankruptcyCaseUpdateTrackerModel BeforeAction(int bankruptcyCaseId, DomainEntityOperation operation);
    }
}