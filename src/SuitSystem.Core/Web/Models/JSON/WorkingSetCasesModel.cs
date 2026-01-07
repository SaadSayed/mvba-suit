using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class WorkingSetCasesModel : IHaveAlert
    {
        public int WorkingSetId { get; set; }
        public List<string> CaseIds { get; set; } = new List<string>();
        // ReSharper disable once CollectionNeverQueried.Global
        public List<int> ErrorCaseIds { get; set; } = new List<int>();
        // ReSharper disable once CollectionNeverQueried.Global
        public List<CaseWorkingSet> CaseWorkingSets { get; set; } = new List<CaseWorkingSet>();
        public WorkingSetListModel WorkingSetList { get; set; } = new WorkingSetListModel();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}