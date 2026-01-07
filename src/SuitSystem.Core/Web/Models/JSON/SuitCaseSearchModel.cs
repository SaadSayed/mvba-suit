using System;
using System.Collections.Generic;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SuitCaseSearchModel : IHaveAlert
    {
        public MultiSelectModel ServiceTypes { get; set; } = new MultiSelectModel();

        public MultiSelectModel CaseStatus { get; set; } = new MultiSelectModel();

        public MultiSelectModel Counties { get; set; } = new MultiSelectModel();
        public MultiSelectModel Courts { get; set; } = new MultiSelectModel();
        public DateTime? CreateDateRangeFrom { get; set; }
        public DateTime? CreateDateRangeTo { get; set; }
        public DateTime? CitationDateRangeFrom { get; set; }
        public DateTime? CitationDateRangeTo { get; set; }
        public DateTime? FilingDateRangeFrom { get; set; }
        public DateTime? FilingDateRangeTo { get; set; }
        public IList<string> JudgmentCaseStatus { get; set; } = new List<string>();
        public DateTime? JudgmentDateRangeFrom { get; set; }
        public DateTime? JudgmentDateRangeTo { get; set; }
        public List<KeyValue> JudgmentTypes { get; set; } = new List<KeyValue>();
        public MultiSelectModel Jurisdictions { get; set; } = new MultiSelectModel();
        public IList<KeyValue> SuitTypes { get; set; } = new List<KeyValue>();
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PageNumber { get; set; }
        public string CaseList { get; set; }
        public string CitationList { get; set; }
        public string ReportType { get; set; }
        public bool ShouldBeDeleted { get; set; }
        public KeyValue SortBy1 { get; set; } = new KeyValue();
        public KeyValue SortBy2 { get; set; } = new KeyValue();
        public KeyValue SortBy3 { get; set; } = new KeyValue();
        public KeyValue SortBy4 { get; set; } = new KeyValue();
        public KeyValue SortBy5 { get; set; } = new KeyValue();
        public MultiSelectModel OutcomeTypes { get; set; } = new MultiSelectModel();
        public IList<int> Cases { get; set; } = new List<int>();
        public SemanticRadioButtonListModel OrderBy { get; set; } = new SemanticRadioButtonListModel();
        public bool IncludeAccountNumbers { get; set; }
        public SemanticDropDownListModel SortCitationListBy { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel SortCaseListBy { get; set; } = new SemanticDropDownListModel();
        public string NoCitationIssued { get; set; }
        public MultiSelectModel AssignedLegalAssistant { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}