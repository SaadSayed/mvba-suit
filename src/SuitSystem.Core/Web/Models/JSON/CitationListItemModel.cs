using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CitationListItemModel : SelectableListItem
    {
        public DateTime? CitationDate { get; set; }
        public string ServiceType { get; set; }
        public string ServiceAddress { get; set; }
        public string Outcome { get; set; }
        public DateTime? OutcomeDate { get; set; }
        public string Comments { get; set; }
    }
}