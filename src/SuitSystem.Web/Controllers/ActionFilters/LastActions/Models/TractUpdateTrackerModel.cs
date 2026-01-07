using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Models
{
    public class TractUpdateTrackerModel : IUIModel
    {
        public TractUpdateTrackerModel(TractModel tractSnapShot)
        {
            TractSnapShot = tractSnapShot;
            SuitLastActions = new List<SuitLastAction>();
        }

        public TractModel TractSnapShot { get; }
        public List<SuitLastAction> SuitLastActions { get; set; }
        public CaseEvent CaseEvent { get; set; }
    }
}