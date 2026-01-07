using System.Collections.Generic;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.ActionFilters.LastActions.Models
{
    public class BankruptcyTractUpdateTrackerModel
    {
        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyTractUpdateTrackerModel(
            BankruptcyTractModel bankruptcyTractSnapShot)
        {
            BankruptcyTractSnapShot = bankruptcyTractSnapShot;
            BankruptcyLastActions = new List<BankruptcyLastAction>();
        }

        public BankruptcyTractModel BankruptcyTractSnapShot { get; }
        public List<BankruptcyLastAction> BankruptcyLastActions { get; set; }
        public BankruptcyCaseEvent BankruptcyCaseEvent { get; set; }
    }
}