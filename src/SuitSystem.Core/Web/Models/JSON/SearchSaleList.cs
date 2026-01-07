using System.Collections.Generic;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SearchSaleList
    {
        public SearchSaleList(SearchList searchList)
        {
            Sales = new List<Sale>();
            County = searchList.County ?? new County();
            Year = searchList.Year;
            Month = searchList.Month;
        }

        public SearchSaleList()
        {
            Sales = new List<Sale>();
        }

        public County County { get; set; }
        public int? Month { get; set; }
        public IEnumerable<Sale> Sales { get; set; }
        public int? Year { get; set; }
    }
}