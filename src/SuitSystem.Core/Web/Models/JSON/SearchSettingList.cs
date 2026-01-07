using System.Collections.Generic;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SearchSettingList
    {
        public SearchSettingList(SearchList searchList)
        {
            Judgments = new List<Setting>();
            County = searchList.County ?? new County();
            Year = searchList.Year;
            Month = searchList.Month;
        }

        public SearchSettingList()
        {
            Judgments = new List<Setting>();
        }

        public County County { get; set; }
        public int? Month { get; set; }
        public IEnumerable<Setting> Judgments { get; set; }
        public int? Year { get; set; }
    }
}