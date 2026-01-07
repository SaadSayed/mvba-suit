using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Models
{
    public class CaseUpdateTrackerModel : IUIModel
    {
        public CaseUpdateTrackerModel(SuitCaseModel caseSnapShot, List<SuitLastAction> suitLastActions = null)
        {
            CaseSnapShot = caseSnapShot;
            SuitLastActions = suitLastActions ?? new List<SuitLastAction>();
        }

        public SuitCaseModel CaseSnapShot { get; }
        public List<SuitLastAction> SuitLastActions { get; }
    }
}