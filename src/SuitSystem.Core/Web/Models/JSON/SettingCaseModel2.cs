using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SettingCaseModel2
    {
        public int Id { get; set; }
        public string CaseDescription { get; set; }
        public bool Selected { get; set; }
        public SemanticDropDownListModel JudgmentType { get; set; } = new SemanticDropDownListModel();
        public IList<string> NonMvbaClients { get; set; } = new List<string>();
        public string CitationByPostingOrPublication { get; set; }
        public IList<string> Answers { get; set; } = new List<string>();
        public string StatusWithDate { get; set; }
        public decimal CourtCosts { get; set; }
        public KeyValue SettingStatus { get; set; } = new KeyValue();
        public string SettingStatusDescription { get; set; }
        public string CaseId { get; set; }
        public bool IsDismissed { get; set; }
        public int DisplayOrderNumber { get; set; }
        public int SettingCaseId { get; set; }
        public string CaseControlNumber { get; set; }
    }
}