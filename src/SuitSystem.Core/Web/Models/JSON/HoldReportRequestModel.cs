using System.Collections.Generic;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class HoldReportRequestModel
    {
        public bool ExcludeAccountsNotSubjectToAttorneyFees { get; set; }
        public bool ExcludeNonDelinquentAccounts { get; set; }
        public List<KeyValue> Holds { get; set; } = new List<KeyValue>();
        public DropDownListModel Jurisdiction { get; set; } = new DropDownListModel();
        public bool NewSearch { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PropertyAccountCount { get; set; }
        public decimal? RangeFrom { get; set; }
        public decimal? RangeTo { get; set; }
        public List<KeyValue> TaxRecords { get; set; } = new List<KeyValue>();
        public MultiSelectModel Users { get; set; } = new MultiSelectModel();
        public DropDownListModel SortBy1 { get; set; } = new DropDownListModel();
        public KeyValue SortBy2 { get; set; } = new KeyValue();
        public KeyValue SortBy3 { get; set; } = new KeyValue();
        public SemanticRadioButtonListModel OrderBy { get; set; } = new SemanticRadioButtonListModel();
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class HoldReportResponseModel : IHaveAlert
    {
        public bool ExcludeAccountsNotSubjectToAttorneyFees { get; set; }
        public bool ExcludeNonDelinquentAccounts { get; set; }
        public List<KeyValue> Holds { get; set; } = new List<KeyValue>();
        public DropDownListModel Jurisdiction { get; set; } = new DropDownListModel();
        public bool NewSearch { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PropertyAccountCount { get; set; }
        public decimal? RangeFrom { get; set; }
        public decimal? RangeTo { get; set; }
        public List<KeyValue> TaxRecords { get; set; } = new List<KeyValue>();
        public MultiSelectModel Users { get; set; } = new MultiSelectModel();
        public DropDownListModel SortBy1 { get; set; } = new DropDownListModel();
        public KeyValue SortBy2 { get; set; } = new KeyValue();
        public KeyValue SortBy3 { get; set; } = new KeyValue();
        public SemanticRadioButtonListModel OrderBy { get; set; } = new SemanticRadioButtonListModel();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}