using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{
    [UsedImplicitly]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SearchModel
    {
        [CanBeNull]
        public string Query { get; set; }
        public string MenuSearchQuery { get; set; }
        public IList<int> JurisdictionIds { get; set; } = new List<int>();
        public IList<int> FilingCountyIds { get; set; } = new List<int>();
        public DateTime? FilingDateFrom { get; set; }
        public DateTime? FilingDateTo { get; set; }
        public IList<string> SuitTypes { get; set; } = new List<string>();
        public IList<int> FilingCourtIds { get; set; } = new List<int>();
        public IList<string> CaseStatuses { get; set; } = new List<string>();
        public DateTime? JudgmentDateTo { get; set; }
        public DateTime? JudgmentDateFrom { get; set; }
        public IList<string> JudgmentTypes { get; set; } = new List<string>();
        public string SearchType { get; set; } = "text";
        public DateTime? CreateDateFrom { get; set; }
        public DateTime? CreateDateTo { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public bool ShouldBeDeleted { get; set; }
    }
}