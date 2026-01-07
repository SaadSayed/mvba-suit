using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class SaleListItemModel : SelectableListItem
    {
        public string County { get; set; }
        public DateTime SaleDate { get; set; }
    }
}