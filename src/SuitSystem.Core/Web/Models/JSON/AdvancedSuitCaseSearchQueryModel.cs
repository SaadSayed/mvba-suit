using System;
using System.Collections.Generic;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class AdvancedSuitCaseSearchQueryModel
    {
        public List<string> CaseStatus { get; set; } = new List<string>();

        public bool IsCitationSearch { get; set; }
        public List<int> Counties { get; set; } = new List<int>();
        public List<int> Courts { get; set; } = new List<int>();
        public DateTime? CreateDateFrom { get; set; }
        public DateTime? CreateDateTo { get; set; }
        public DateTime? CitationDateFrom { get; set; }
        public DateTime? CitationDateTo { get; set; }
        public DateTime? FilingDateFrom { get; set; }
        public DateTime? FilingDateTo { get; set; }
        public DateTime? JudgmentDateFrom { get; set; }
        public DateTime? JudgmentDateTo { get; set; }
        public List<string> JudgmentTypes { get; set; } = new List<string>();
        public List<string> Jurisdictions { get; set; } = new List<string>();
        public int PageNumber { get; set; }
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public List<string> SuitTypes { get; set; } = new List<string>();
        public bool IsCaseListReport { get; set; }
        public bool ShouldBeDeleted { get; set; }
        public List<string> Outcomes { get; set; } = new List<string>();
        public List<string> SortBy { get; set; } = new List<string>();
        public string OrderBy { get; set; }
        public bool IncludeAccounts { get; set; }
        public IncludeExcludeOnly NoCitationIssued { get; set; } = IncludeExcludeOnly.Include;
        public IList<string> ServiceTypes { get; set; } = new List<string>();
        public List<string> LegalAssistant { get; set; } = new List<string>();
    }
}