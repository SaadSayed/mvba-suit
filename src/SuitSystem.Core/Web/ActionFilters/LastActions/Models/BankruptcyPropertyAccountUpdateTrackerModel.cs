using System.Collections.Generic;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.ActionFilters.LastActions.Models
{
    public class BankruptcyPropertyAccountUpdateTrackerModel
    {
        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyPropertyAccountUpdateTrackerModel(PropertyAccountModel bankruptcyPropertyAccountSnapShot)
        {
            BankruptcyPropertyAccountSnapShot = bankruptcyPropertyAccountSnapShot;
            BankruptcyLastActions = new List<BankruptcyLastAction>();
        }

        public PropertyAccountModel BankruptcyPropertyAccountSnapShot { get; }
        public List<BankruptcyLastAction> BankruptcyLastActions { get; }
        public BankruptcyCaseEvent BankruptcyCaseEvent { get; set; }
    }
}