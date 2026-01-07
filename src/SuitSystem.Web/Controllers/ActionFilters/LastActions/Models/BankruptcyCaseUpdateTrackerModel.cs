using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Models
{
    public class BankruptcyCaseUpdateTrackerModel : IUIModel
    {
        public BankruptcyCaseUpdateTrackerModel(
            BankruptcyCaseEditAngularModel bankruptcyCaseSnapShot,
            List<BankruptcyLastAction> bankruptcyLastActions = null)
        {
            BankruptcyCaseSnapShot = bankruptcyCaseSnapShot;
            BankruptcyLastActions = bankruptcyLastActions ?? new List<BankruptcyLastAction>();
        }

        public BankruptcyCaseEditAngularModel BankruptcyCaseSnapShot { get; }
        public List<BankruptcyLastAction> BankruptcyLastActions { get; }
    }
}