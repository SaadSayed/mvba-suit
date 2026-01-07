using System;
using System.Collections.Generic;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyCaseSearchModel : IHaveAlert
    {
        public MultiSelectModel ChapterTypes { get; set; } = new MultiSelectModel();
        public MultiSelectModel BankruptcyStatusTypes { get; set; } = new MultiSelectModel();
        public MultiSelectModel ActivityTypes { get; set; } = new MultiSelectModel();
        public MultiSelectModel Claimants { get; set; } = new MultiSelectModel();
        public SemanticRadioButtonListModel ClaimantType { get; set; } = new SemanticRadioButtonListModel();
        public DateTime? FilingDateFrom { get; set; }
        public DateTime? FilingDateTo { get; set; }
        public DateTime? StatusDateFrom { get; set; }
        public DateTime? StatusDateTo { get; set; }
        public DateTime? ActivityDateFrom { get; set; }
        public DateTime? ActivityDateTo { get; set; }
        public bool ExcludeCasesWithNoAccounts { get; set; }
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PageNumber { get; set; }
        public List<KeyValue> AssetTypes { get; set; } = new List<KeyValue>();
        public SemanticRadioButtonListModel SortBy { get; set; } = new SemanticRadioButtonListModel();
        public string CaseAlert { get; set; }
        public MultiSelectModel Courts { get; set; } = new MultiSelectModel();

        public Alert Alert { get; set; } = Alert.Success("");
    }
}