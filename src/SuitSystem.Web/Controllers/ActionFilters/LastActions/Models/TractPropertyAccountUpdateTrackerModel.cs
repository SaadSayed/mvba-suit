using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Models
{
    public class TractPropertyAccountUpdateTrackerModel : IUIModel
    {
        public TractPropertyAccountUpdateTrackerModel(PropertyAccountModel tractPropertyAccountSnapShot)
        {
            TractPropertyAccountSnapShot = tractPropertyAccountSnapShot;
            SuitLastActions = new List<SuitLastAction>();
        }

        public PropertyAccountModel TractPropertyAccountSnapShot { get; }
        public CaseEvent CaseEvent { get; set; }
        public List<SuitLastAction> SuitLastActions { get; }
    }
}