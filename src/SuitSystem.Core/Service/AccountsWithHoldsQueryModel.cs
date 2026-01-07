using System;
using System.Collections.Generic;

using Newtonsoft.Json;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Service
{
    [Serializable]
    public class AccountsWithHoldsQueryModel
    {
        // alphabetical
        // alphabetical

        public List<string> ExcludedHoldKeys { get; set; } = new List<string>();
        [JsonIgnore]
        public Jurisdiction Jurisdiction { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public decimal? AmountDueRangeFrom { get; set; }
        public decimal? AmountDueRangeTo { get; set; }
        public List<string> Jurisdictions { get; set; } = new List<string>();
        public List<string> IncludedHoldKeys { get; set; } = new List<string>();
        public List<string> Users { get; set; }
        public List<string> SortBy { get; set; } = new List<string>();
        public string OrderBy { get; set; }
    }
}