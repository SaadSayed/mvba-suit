using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SelectedSuitsModel
    {
        public int Id { get; set; }
        // ReSharper disable once CollectionNeverUpdated.Global
        public List<int> CaseIds { get; set; } = new List<int>();
    }
}