using System;
using System.Collections.Generic;

using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyCaseSearchQueryModel
    {
        public IList<string> ChapterTypes { get; set; } = new List<string>();
        public IList<string> BankruptcyStatusTypes { get; set; } = new List<string>();
        public IList<string> Claimants { get; set; } = new List<string>();
        public IList<string> Activities { get; set; } = new List<string>();
        public string ClaimantType { get; set; }
        public DateTime? FilingDateFrom { get; set; }
        public DateTime? FilingDateTo { get; set; }
        public DateTime? StatusDateFrom { get; set; }
        public DateTime? ActivityDateFrom { get; set; }
        public DateTime? ActivityDateTo { get; set; }
        public DateTime? StatusDateTo { get; set; }
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PageNumber { get; set; }
        public IList<string> AssetTypes { get; set; } = new List<string>();
        public bool HasPropertyAccounts { get; set; }
        public BankruptcySearchSortBy SortBy { get; set; }
        public IList<int> Courts { get; set; } = new List<int>();
    }
}